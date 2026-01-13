using System;
using System.Collections.Generic;
using System.Data; // <<< ต้องมี
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project__Rice_Market
{
    internal class ricedatabase
    {
        // Connection string สำหรับเชื่อมต่อฐานข้อมูล
        private readonly string connectionString = "server=127.0.0.1;database=rice_shop_db;uid=root;pwd=;";
        private MySqlConnection connection;

        public ricedatabase()
        {
            try
            {
                connection = new MySqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถสร้างการเชื่อมต่อฐานข้อมูลได้: " + ex.Message);
            }
        }
        // เมธอดสำหรับเปิดการเชื่อมต่อ
        public bool OpenConnection()
        {
            try
            {
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                    return true;
                }
                return false;
            }
            catch (MySqlException ex)
            {
                // จัดการข้อผิดพลาดในการเชื่อมต่อ
                switch (ex.Number)
                {
                    case 0:
                        MessageBox.Show("ไม่สามารถเชื่อมต่อกับเซิร์ฟเวอร์ได้ กรุณาติดต่อผู้ดูแลระบบ");
                        break;
                    case 1045:
                        MessageBox.Show("ชื่อผู้ใช้/รหัสผ่านไม่ถูกต้อง กรุณาลองอีกครั้ง");
                        break;
                    default:
                        MessageBox.Show(ex.Message);
                        break;
                }
                return false;
            }

        }

        // เมธอดสำหรับปิดการเชื่อมต่อ
        public bool CloseConnection()
        {
            try
            {
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                    return true;
                }
                return false;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        // เมธอดสำหรับรับค่า Connection Object
        public MySqlConnection GetConnection()
        {
            return connection;
        }

        // 1. สำหรับปุ่ม "สำหรับคุณ" (สินค้าใกล้เคียงที่ผู้ใช้เคยสั่งซื้อ)
        public DataTable GetForYouProducts(int userId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT 
                    p.*, COUNT(od.product_id) AS order_count 
                FROM 
                    products p
                JOIN 
                    order_details od ON p.product_id = od.product_id
                JOIN 
                    orders o ON od.order_id = o.order_id
                WHERE 
                    o.user_id = @userId 
                    AND p.is_deleted = 0
                GROUP BY 
                    p.product_id
                ORDER BY 
                    order_count DESC
                LIMIT 10;";

            if (this.OpenConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@userId", userId);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
                this.CloseConnection();
            }
            return dt;
        }

        // 2. สำหรับปุ่ม "แนะนำ" (สินค้าที่เพิ่มเข้ามาใหม่ไม่เกิน 1 เดือน)
        public DataTable GetNewProducts(int days)
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    * 
                FROM 
                    products 
                WHERE 
                    date_added >= DATE_SUB(CURDATE(), INTERVAL @days DAY) 
                    AND is_deleted = 0
                ORDER BY 
                    date_added DESC
                LIMIT 10;";

            if (this.OpenConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@days", days);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
                this.CloseConnection();
            }
            return dt;
        }

        // 3. สำหรับปุ่ม "กำลังมาแรง" (สินค้าที่มีคนสั่งเยอะที่สุด)
        public DataTable GetTrendingProducts()
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT 
                    p.*, SUM(od.quantity) AS total_sold
                FROM 
                    products p
                JOIN 
                    order_details od ON p.product_id = od.product_id
                WHERE
                    p.is_deleted = 0
                GROUP BY 
                    p.product_id
                ORDER BY 
                    total_sold DESC
                LIMIT 10;";

            if (this.OpenConnection())
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
                this.CloseConnection();
            }
            return dt;
        }

        // 4. สำหรับส่วนแสดงประวัติการสั่งซื้อ (Order History)
        public DataTable LoadOrderHistory(int userId)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT 
                    o.order_id, 
                    o.order_date, 
                    o.status,
                    SUM(od.price_at_order * od.quantity) AS total_amount
                FROM 
                    orders o
                JOIN 
                    order_details od ON o.order_id = od.order_id
                WHERE 
                    o.user_id = @userId 
                GROUP BY 
                    o.order_id, o.order_date, o.status
                ORDER BY 
                    o.order_date DESC
                LIMIT 5;";

            if (this.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    // เพิ่ม MessageBox เผื่อมี Error อื่นจะได้รู้
                    MessageBox.Show("Error LoadOrderHistory: " + ex.Message);
                }
                finally
                {
                    this.CloseConnection();
                }
            }
            return dt;
        }


        // 5. เมธอดสำหรับดึงสินค้าตามเงื่อนไข ComboBox 
        public DataTable GetFilteredProducts(string localType, string importOrigin)
        {
            DataTable dt = new DataTable();
            // ⭐️ เริ่มต้นดึงสินค้ากลุ่มข้าวทั้งหมด (ID 1-14)
            string sql = @"
        SELECT p.*, c.category_name 
        FROM products p
        JOIN product_categories c ON p.category_id = c.category_id
        WHERE p.category_id BETWEEN 1 AND 14";

            // กรณีที่ 1: เลือกเฉพาะข้าวในประเทศ
            if (!string.IsNullOrEmpty(localType) && string.IsNullOrEmpty(importOrigin))
            {
                sql += " AND c.category_name = @local";
            }
            // กรณีที่ 2: เลือกเฉพาะข้าวนำเข้า
            else if (string.IsNullOrEmpty(localType) && !string.IsNullOrEmpty(importOrigin))
            {
                sql += " AND c.category_name = @import";
            }
            // กรณีที่ 3: (ถ้าเผลอเลือกทั้งคู่) ให้หาตัวที่ตรงกับอันใดอันหนึ่ง
            else if (!string.IsNullOrEmpty(localType) && !string.IsNullOrEmpty(importOrigin))
            {
                sql += " AND (c.category_name = @local OR c.category_name = @import)";
            }

            if (this.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, this.GetConnection());
                    if (!string.IsNullOrEmpty(localType)) cmd.Parameters.AddWithValue("@local", localType.Trim());
                    if (!string.IsNullOrEmpty(importOrigin)) cmd.Parameters.AddWithValue("@import", importOrigin.Trim());

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                finally { this.CloseConnection(); }
            }
            return dt;
        }
        public DataTable GetAdminProducts(string searchTerm, int categoryId)
        {
            DataTable dt = new DataTable();
            if (OpenConnection())
            {
                try
                {
                    // --- สร้างคำสั่ง SQL และเงื่อนไขแบบใหม่ที่แข็งแรงกว่าเดิม ---

                    // 1. สร้าง SQL พื้นฐาน
                    string sql = "SELECT p.product_id, p.product_name, c.category_name, p.brand, p.price, p.stock_quantity " +
                                 "FROM products p " +
                                 "LEFT JOIN product_categories c ON p.category_id = c.category_id";

                    // 2. สร้างรายการเงื่อนไข (WHERE clause)
                    var conditions = new List<string>();
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = GetConnection();

                    // เงื่อนไขพื้นฐาน: ต้องเป็นสินค้าที่ไม่ถูกลบเสมอ
                    conditions.Add("p.is_deleted = 0");

                    // เงื่อนไขการค้นหา
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        conditions.Add("p.product_name LIKE @searchTerm"); // <<< ค้นหาจากชื่อสินค้า
                        cmd.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");
                    }

                    // เงื่อนไขกรองตามหมวดหมู่
                    if (categoryId > 0)
                    {
                        conditions.Add("p.category_id = @categoryId");
                        cmd.Parameters.AddWithValue("@categoryId", categoryId);
                    }

                    // 3. รวมเงื่อนไขทั้งหมดเข้าด้วยกัน
                    if (conditions.Any())
                    {
                        sql += " WHERE " + string.Join(" AND ", conditions);
                    }

                    // 4. เพิ่มการเรียงลำดับ
                    sql += " ORDER BY p.product_id ASC";

                    cmd.CommandText = sql;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการดึงข้อมูลสินค้า: " + ex.Message);
                }
                finally
                {
                    CloseConnection();
                }
            }
            return dt;
        }

        public bool DeleteProductById(int productId)
        {
            // *** แนะนำ: ใช้วิธี Soft Delete เพื่อความปลอดภัยของข้อมูล ***
            // คือการอัปเดตสถานะ แทนที่จะลบข้อมูลออกจากฐานข้อมูลจริงๆ
            // ให้คุณเพิ่มคอลัมน์ is_deleted (TINYINT, default 0) ในตาราง products ก่อน

            string sql = "UPDATE products SET is_deleted = 1 WHERE product_id = @productId";

            // หากคุณต้องการลบข้อมูลออกจากตารางจริงๆ (Hard Delete) ให้ใช้คำสั่งนี้แทน (ไม่แนะนำ)
            // string sql = "DELETE FROM products WHERE product_id = @productId";

            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, GetConnection());
                    cmd.Parameters.AddWithValue("@productId", productId);

                    // ExecuteNonQuery() จะคืนค่าจำนวนแถวที่ได้รับผลกระทบ
                    // ถ้าลบสำเร็จ ควรจะได้ค่ามากกว่า 0
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                    return false;
                }
                finally
                {
                    CloseConnection();
                }
            }
            return false;
        }
        // ใน ricedatabase.cs
        // ⭐️ เมธอดสำหรับเพิ่มหรืออัปเดตสินค้าในตะกร้า ⭐️
        public bool AddToCart(int userId, int productId, int quantity)
        {
            // SQL ใช้ "ON DUPLICATE KEY UPDATE" เพื่อจัดการกรณีที่สินค้ามีอยู่แล้วในตะกร้า
            // ถ้ามีอยู่แล้ว จะเพิ่มจำนวน quantity เข้าไป
            // ถ้ายังไม่มี จะเพิ่มรายการใหม่
            string sql = "INSERT INTO cart_items (user_id, product_id, quantity) VALUES (@userId, @productId, @quantity) " +
                         "ON DUPLICATE KEY UPDATE quantity = quantity + @quantity, updated_at = CURRENT_TIMESTAMP";

            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@productId", productId);
                    cmd.Parameters.AddWithValue("@quantity", quantity); // ใช้ quantity นี้ทั้งตอน insert และ update

                    cmd.ExecuteNonQuery(); // รันคำสั่ง SQL
                    return true; // สำเร็จ
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding to cart: " + ex.Message, "Database Error");
                    return false; // ไม่สำเร็จ
                }
                finally
                {
                    CloseConnection();
                }
            }
            return false; // ไม่สามารถเปิดการเชื่อมต่อได้
        }
        // ใน ricedatabase.cs (เพิ่มต่อจากเมธอด AddToCart หรือ LoadOrderHistory)
        // ⭐️ เมธอดสำหรับโหลดรายการสินค้าในตะกร้าของผู้ใช้ ⭐️
        public DataTable LoadCartItemsFromDb(int userId, string searchTerm = null)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT ci.cart_item_id, ci.product_id, ci.quantity, " +
                         "p.product_name, p.price, p.image_path, p.stock_quantity " + // เพิ่ม p.stock_quantity ด้วย
                         "FROM cart_items ci " +
                         "JOIN products p ON ci.product_id = p.product_id " +
                         "WHERE ci.user_id = @userId";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                sql += " AND p.product_name LIKE @searchTerm";
            }

            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        cmd.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                    }

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading cart items from database: " + ex.Message, "Database Error");
                }
                finally
                {
                    CloseConnection();
                }
            }
            return dt;
        }

        // ⭐️ เมธอดสำหรับอัปเดตจำนวนสินค้าในตะกร้า ⭐️
        public bool UpdateCartItemQuantity(int cartItemId, int newQuantity)
        {
            string sql = "UPDATE cart_items SET quantity = @newQuantity, updated_at = CURRENT_TIMESTAMP WHERE cart_item_id = @cartItemId";
            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@newQuantity", newQuantity);
                    cmd.Parameters.AddWithValue("@cartItemId", cartItemId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating cart item quantity: " + ex.Message, "Database Error");
                    return false;
                }
                finally
                {
                    CloseConnection();
                }
            }
            return false;
        }

        // ⭐️ เมธอดสำหรับลบสินค้าออกจากตะกร้า ⭐️
        public bool RemoveCartItem(int cartItemId)
        {
            string sql = "DELETE FROM cart_items WHERE cart_item_id = @cartItemId";
            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@cartItemId", cartItemId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error removing cart item: " + ex.Message, "Database Error");
                    return false;
                }
                finally
                {
                    CloseConnection();
                }
            }
            return false;
        }

        public DataTable GetSelectedCartItemsWithStock(int userId, List<int> cartItemIds)
        {
            DataTable dt = new DataTable();
            if (cartItemIds == null || cartItemIds.Count == 0) return dt;

            // สร้าง string สำหรับ IN clause (เช่น "1,2,3")
            string inClause = string.Join(",", cartItemIds);

            string sql = $"SELECT ci.cart_item_id, ci.product_id, ci.quantity, " +
                         $"p.product_name, p.price, p.stock_quantity " +
                         $"FROM cart_items ci " +
                         $"JOIN products p ON ci.product_id = p.product_id " +
                         $"WHERE ci.user_id = @userId AND ci.cart_item_id IN ({inClause})";

            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    // ไม่ต้อง AddWithValue สำหรับ inClause เพราะเราสร้าง string มาแล้ว

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error getting selected cart items with stock: " + ex.Message, "Database Error");
                }
                finally
                {
                    CloseConnection();
                }
            }
            return dt;
        }

        // ⭐️ เมธอดหลักสำหรับประมวลผลการสั่งซื้อ (ใช้ Transaction) ⭐️
        public bool ProcessCheckout(int userId, List<CheckoutItem> itemsToOrder, out string errorMessage)
        {
            errorMessage = string.Empty;
            MySqlTransaction transaction = null;

            if (!OpenConnection())
            {
                errorMessage = "ไม่สามารถเชื่อมต่อฐานข้อมูลได้";
                return false;
            }

            try
            {
                transaction = connection.BeginTransaction();

                // 1. ตรวจสอบสต็อกและคำนวณยอดรวม (Pre-check)
                decimal totalAmount = 0;
                foreach (var item in itemsToOrder)
                {
                    // ดึงสต็อกล่าสุดและราคาล่าสุดจากฐานข้อมูลเพื่อความถูกต้อง
                    string checkStockSql = "SELECT price, stock_quantity FROM products WHERE product_id = @productId AND is_deleted = 0";
                    MySqlCommand checkCmd = new MySqlCommand(checkStockSql, connection, transaction);
                    checkCmd.Parameters.AddWithValue("@productId", item.ProductId);

                    using (MySqlDataReader reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item.PriceAtOrder = reader.GetDecimal("price");
                            item.AvailableStock = reader.GetInt32("stock_quantity");

                            if (item.Quantity > item.AvailableStock)
                            {
                                errorMessage = $"สินค้า '{item.ProductName}' มีในสต็อกไม่เพียงพอ (เหลือ {item.AvailableStock} ชิ้น แต่ต้องการ {item.Quantity} ชิ้น)";
                                reader.Close(); // ปิด reader ก่อน throw
                                throw new Exception(errorMessage);
                            }
                            totalAmount += item.PriceAtOrder * item.Quantity;
                        }
                        else
                        {
                            errorMessage = $"สินค้า '{item.ProductName}' ไม่พบในระบบ หรือถูกลบไปแล้ว";
                            reader.Close(); // ปิด reader ก่อน throw
                            throw new Exception(errorMessage);
                        }
                        reader.Close(); // ต้องปิด reader หลังใช้งาน
                    }
                }

                if (itemsToOrder.Count == 0 || totalAmount <= 0)
                {
                    errorMessage = "ไม่มีสินค้าที่เลือกสำหรับการสั่งซื้อ หรือยอดรวมเป็นศูนย์";
                    throw new Exception(errorMessage);
                }

                // 2. สร้าง Order ใหม่
                string insertOrderSql = "INSERT INTO orders (user_id, order_date, total_amount, payment_method, shipping_address, status) " +
                                        "VALUES (@userId, @orderDate, @totalAmount, @paymentMethod, @shippingAddress, @status); " +
                                        "SELECT LAST_INSERT_ID();"; // ดึง Order ID ที่เพิ่งสร้าง

                MySqlCommand insertOrderCmd = new MySqlCommand(insertOrderSql, connection, transaction);
                insertOrderCmd.Parameters.AddWithValue("@userId", userId);
                insertOrderCmd.Parameters.AddWithValue("@orderDate", DateTime.Now);
                insertOrderCmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                insertOrderCmd.Parameters.AddWithValue("@paymentMethod", "Cash on Delivery"); // หรือค่าจาก UI
                insertOrderCmd.Parameters.AddWithValue("@shippingAddress", "Default Address"); // หรือค่าจาก UI
                insertOrderCmd.Parameters.AddWithValue("@status", "Pending");

                int orderId = Convert.ToInt32(insertOrderCmd.ExecuteScalar());

                // 3. เพิ่มรายละเอียดการสั่งซื้อและหักสต็อก
                foreach (var item in itemsToOrder)
                {
                    // เพิ่มใน order_details
                    string insertDetailSql = "INSERT INTO order_details (order_id, product_id, quantity, price_at_order) " +
                                             "VALUES (@orderId, @productId, @quantity, @priceAtOrder)";
                    MySqlCommand insertDetailCmd = new MySqlCommand(insertDetailSql, connection, transaction);
                    insertDetailCmd.Parameters.AddWithValue("@orderId", orderId);
                    insertDetailCmd.Parameters.AddWithValue("@productId", item.ProductId);
                    insertDetailCmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    insertDetailCmd.Parameters.AddWithValue("@priceAtOrder", item.PriceAtOrder);
                    insertDetailCmd.ExecuteNonQuery();

                    // หักสต็อกสินค้า
                    string updateStockSql = "UPDATE products SET stock_quantity = stock_quantity - @quantity " +
                                            "WHERE product_id = @productId";
                    MySqlCommand updateStockCmd = new MySqlCommand(updateStockSql, connection, transaction);
                    updateStockCmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    updateStockCmd.Parameters.AddWithValue("@productId", item.ProductId);
                    updateStockCmd.ExecuteNonQuery();

                    // ลบสินค้าออกจากตะกร้า
                    string deleteCartItemSql = "DELETE FROM cart_items WHERE cart_item_id = @cartItemId";
                    MySqlCommand deleteCartItemCmd = new MySqlCommand(deleteCartItemSql, connection, transaction);
                    deleteCartItemCmd.Parameters.AddWithValue("@cartItemId", item.CartItemId);
                    deleteCartItemCmd.ExecuteNonQuery();
                }

                transaction.Commit(); // Commit transaction หากทุกอย่างสำเร็จ
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                try
                {
                    transaction?.Rollback(); // Rollback หากมีข้อผิดพลาด
                }
                catch (Exception rbEx)
                {
                    errorMessage += $"\nError during rollback: {rbEx.Message}";
                }
                return false;
            }
            finally
            {
                CloseConnection();
            }
        }

        // ใน ricedatabase.cs

        // เมธอดสำหรับคำนวณราคารวมทั้งหมดในตะกร้า (เพื่อใช้ส่งไปหน้า Checkout)
        public decimal GetCartTotal(int userId)
        {
            decimal total = 0;
            string sql = @"
        SELECT SUM(p.price * c.quantity) 
        FROM cart_items c 
        JOIN products p ON c.product_id = p.product_id 
        WHERE c.user_id = @userId";

            if (OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToDecimal(result);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error calculating total: " + ex.Message);
                }
                finally
                {
                    CloseConnection();
                }
            }
            return total;
        }
        public DataTable GetProductsByMainGroup(string mainGroup, string subType = null)
        {
            DataTable dt = new DataTable();
            // ดึงสินค้าโดยกรองจาก main_group ในตาราง categories
            string sql = @"
        SELECT p.*, c.category_name 
        FROM products p
        JOIN product_categories c ON p.category_id = c.category_id
        WHERE c.main_group = @mainGroup";

            // ถ้ามีการเลือกประเภทย่อย (เช่น ข้าวเจ้า, ข้าวเหนียว) ให้กรองเพิ่ม
            if (!string.IsNullOrEmpty(subType))
            {
                sql += " AND c.category_name = @sub";
            }

            if (this.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, this.GetConnection());
                    cmd.Parameters.AddWithValue("@mainGroup", mainGroup);
                    if (!string.IsNullOrEmpty(subType)) cmd.Parameters.AddWithValue("@sub", subType);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
                finally { this.CloseConnection(); }
            }
            return dt;
        }
        public DataTable GetPromotionByCode(string promoCode)
        {
            DataTable dt = new DataTable();
            // ดึงข้อมูลโปรโมชั่นที่ยังเปิดใช้งานอยู่และยังไม่หมดอายุ
            string sql = @"SELECT * FROM promotions 
                   WHERE promo_code = @code 
                   AND is_active = 1 
                   AND CURDATE() BETWEEN start_date AND end_date";

            if (this.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, this.GetConnection());
                    cmd.Parameters.AddWithValue("@code", promoCode);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                finally { this.CloseConnection(); }
            }
            return dt;
        }
        public DataTable GetProductsByMainGroup(string mainGroupName)
        {
            DataTable dt = new DataTable();
            // ⭐️ SQL: ดึงสินค้าทั้งหมดที่ 'กลุ่มหลัก' ตรงกับที่ระบุ
            string sql = @"
        SELECT p.*, c.category_name 
        FROM products p
        JOIN product_categories c ON p.category_id = c.category_id
        WHERE c.main_group = @groupName AND p.is_deleted = 0";

            if (this.OpenConnection())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, this.GetConnection());
                    cmd.Parameters.AddWithValue("@groupName", mainGroupName);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
                finally { this.CloseConnection(); }
            }
            return dt;
        }
    }
}