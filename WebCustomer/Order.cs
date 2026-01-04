using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WebCustomer
{
    public partial class Order : Form
    {
        private Dictionary<string, int> cartItems;
        private decimal totalPrice = 0;

        public Order(Dictionary<string, int> cart)
        {
            InitializeComponent();
            cartItems = new Dictionary<string, int>(cart); // เก็บข้อมูลสินค้า
            LoadCartItems(); // แสดงข้อมูลสินค้าใน ListView
            LoadPaymentMethods();
        }

        private void LoadCartItems()
        {
            listView1.Font = new Font("Century Gothic", 14, FontStyle.Regular);
            listView1.View = View.Details;
            listView1.Columns.Clear();
            listView1.Items.Clear();

            listView1.Columns.Add("รายการอาหาร", 300);
            listView1.Columns.Add("จำนวน", 100, HorizontalAlignment.Center);
            listView1.Columns.Add("ราคา", 150, HorizontalAlignment.Right);

            totalPrice = 0; // รีเซ็ตราคารวม

            using (SqlConnection conn = new SqlConnection("server=mjonly; user id=user1; password=mypass1; database=FoodOnline"))
            {
                conn.Open();

                foreach (var item in cartItems)
                {
                    string foodName = item.Key;
                    int quantity = item.Value;
                    decimal pricePerItem = GetFoodPrice(foodName, conn); // ดึงราคาจากฐานข้อมูล
                    decimal totalItemPrice = pricePerItem * quantity;

                    ListViewItem listItem = new ListViewItem(foodName);
                    listItem.SubItems.Add(quantity.ToString());
                    listItem.SubItems.Add($"{totalItemPrice:0.00} บาท");

                    listView1.Items.Add(listItem);

                    totalPrice += totalItemPrice;
                }
            }

            lblTotalPrice.Text = $"ราคารวม: {totalPrice:0.00} บาท";
        }


        private decimal GetFoodPrice(string foodName, SqlConnection conn)
        {
            string query = "SELECT Food_Price FROM Menu WHERE Food_Name = @FoodName";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FoodName", foodName);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (cmbPaymentMethod.SelectedItem == null)
            {
                MessageBox.Show("กรุณาเลือกวิธีชำระเงินก่อน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection("server=mjonly; user id=user1; password=mypass1; database=FoodOnline"))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    int customerID = GetCustomerID();
                    if (customerID == -1) throw new Exception("ไม่พบข้อมูลลูกค้า");

                    string paymentMethod = cmbPaymentMethod.Text;
                    int paymentID = GetPaymentID(paymentMethod, conn, transaction);
                    if (paymentID == -1) throw new Exception("เกิดข้อผิดพลาดในการเลือกวิธีชำระเงิน");

                    foreach (var item in cartItems)
                    {
                        int foodID = GetFoodID(item.Key, conn, transaction);

                        string query = "INSERT INTO TempOrder (Customer_ID, Food_ID, Payment_ID, Order_Name, Order_Date, Order_Time, Total_Price, Food_List) " +
                                       "VALUES (@CustomerID, @FoodID, @PaymentID, @OrderName, @OrderDate, @OrderTime, @TotalPrice, @FoodList);";

                        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CustomerID", customerID);
                            cmd.Parameters.AddWithValue("@FoodID", foodID);
                            cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                            cmd.Parameters.AddWithValue("@OrderName", item.Key);
                            cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@OrderTime", DateTime.Now.ToString("HH:mm:ss"));
                            cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);
                            cmd.Parameters.AddWithValue("@FoodList", textList.Text); // ⭐ เพิ่มค่าจาก textList.Text ลงใน Food_List

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("ออเดอร์ถูกส่งไปให้พนักงานแล้ว!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        

        private void InsertFoodOrder(SqlConnection conn, SqlTransaction transaction, int orderID, int foodID, int quantity, decimal totalItemPrice)
        {
            string query = "INSERT INTO FoodOrders (Order_ID, Food_ID, Quantity, Total_Price) " +
                           "VALUES (@OrderID, @FoodID, @Quantity, @TotalPrice)";

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@FoodID", foodID);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@TotalPrice", totalItemPrice);

                cmd.ExecuteNonQuery();
            }
        }


        private int GetCustomerID()
        {
            if (string.IsNullOrEmpty(LoggedInUser.CustomerName))
            {
                MessageBox.Show("เกิดข้อผิดพลาด: ไม่พบข้อมูลผู้ใช้งานที่ล็อกอิน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }

            string currentUsername = LoggedInUser.CustomerName; // ใช้ค่าจากผู้ใช้ที่ล็อกอินจริง

            using (SqlConnection conn = new SqlConnection("server=mjonly; user id=user1; password=mypass1; database=FoodOnline"))
            {
                conn.Open();
                string query = "SELECT Customer_ID FROM Customer WHERE Customer_Name = @Username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", currentUsername);
                    object result = cmd.ExecuteScalar();

                    // ✅ แสดงผล Debug เพื่อตรวจสอบค่าที่ดึงมา
                    MessageBox.Show($"User: {currentUsername}\nCustomerID: {result}", "Debug");

                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }


        private int GetFoodID(string foodName, SqlConnection conn, SqlTransaction transaction)
        {
            string query = "SELECT Food_ID FROM Menu WHERE Food_Name = @FoodName";
            using (SqlCommand cmd = new SqlCommand(query, conn, transaction)) // ✅ เพิ่ม transaction
            {
                cmd.Parameters.AddWithValue("@FoodName", foodName);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }



        private decimal GetFoodPrice(string foodName, SqlConnection conn, SqlTransaction transaction)
        {
            string query = "SELECT Food_Price FROM Menu WHERE Food_Name = @FoodName";
            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@FoodName", foodName);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        private int GetPaymentID(string paymentMethod, SqlConnection conn, SqlTransaction transaction)
        {
            string query = "SELECT MethodPay_ID FROM MethodPay WHERE MethodPay_Name = @MethodPayName";
            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@MethodPayName", paymentMethod);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }




        private void LoadPaymentMethods()
        {
            using (SqlConnection conn = new SqlConnection("server=mjonly; user id=user1; password=mypass1; database=FoodOnline"))
            {
                string query = "SELECT MethodPay_ID, MethodPay_Name FROM MethodPay";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbPaymentMethod.DataSource = dt;
                cmbPaymentMethod.DisplayMember = "MethodPay_Name"; // แสดงชื่อวิธีชำระเงิน
                cmbPaymentMethod.ValueMember = "MethodPay_ID"; // ค่าที่จะใช้ตอนบันทึก
            }
        }

        public void AcceptOrder(int tempOrderId, int employeeId)
        {
            using (SqlConnection conn = new SqlConnection("server=mjonly; user id=user1; password=mypass1; database=FoodOnline"))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 🔹 ค้นหาข้อมูลจาก TempOrders
                    string querySelect = "SELECT * FROM TempOrders WHERE Order_ID = @OrderID";
                    SqlCommand cmdSelect = new SqlCommand(querySelect, conn, transaction);
                    cmdSelect.Parameters.AddWithValue("@OrderID", tempOrderId);
                    SqlDataReader reader = cmdSelect.ExecuteReader();

                    if (!reader.Read())
                    {
                        throw new Exception("ไม่พบออเดอร์นี้");
                    }

                    int customerID = Convert.ToInt32(reader["Customer_ID_FK"]);
                    int foodID = Convert.ToInt32(reader["Food_ID_FK"]);
                    int paymentID = Convert.ToInt32(reader["Payment_ID_FK"]);
                    string orderName = reader["Order_Name"].ToString();
                    DateTime orderDate = Convert.ToDateTime(reader["Order_Date"]);
                    TimeSpan orderTime = (TimeSpan)reader["Order_Time"];
                    decimal totalPrice = Convert.ToDecimal(reader["Total_Price"]);

                    reader.Close();

                    // 🔹 ย้ายข้อมูลจาก TempOrders ไป FoodOrders
                    string queryInsert = "INSERT INTO FoodOrders (Customer_ID_FK, Food_ID_FK, Payment_ID_FK, Order_Name, Order_Date, Order_Time, Total_Price) " +
                                         "VALUES (@CustomerID, @FoodID, @PaymentID, @OrderName, @OrderDate, @OrderTime, @TotalPrice);" +
                                         "SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdInsert = new SqlCommand(queryInsert, conn, transaction);
                    cmdInsert.Parameters.AddWithValue("@CustomerID", customerID);
                    cmdInsert.Parameters.AddWithValue("@FoodID", foodID);
                    cmdInsert.Parameters.AddWithValue("@PaymentID", paymentID);
                    cmdInsert.Parameters.AddWithValue("@OrderName", orderName);
                    cmdInsert.Parameters.AddWithValue("@OrderDate", orderDate);
                    cmdInsert.Parameters.AddWithValue("@OrderTime", orderTime);
                    cmdInsert.Parameters.AddWithValue("@TotalPrice", totalPrice);

                    object newOrderId = cmdInsert.ExecuteScalar();

                    if (newOrderId == null)
                    {
                        throw new Exception("เกิดข้อผิดพลาดในการบันทึก FoodOrders");
                    }

                    int orderId = Convert.ToInt32(newOrderId);

                    // 🔹 เพิ่มข้อมูลใน OrderD
                    string queryInsertOrderD = "INSERT INTO OrderD (Order_ID_FK, Employee_ID_FK, Cook_List, Cook_Status) " +
                                               "VALUES (@OrderID, @EmployeeID, 'ยังไม่กำหนด', 'รอทำ')";

                    SqlCommand cmdInsertOrderD = new SqlCommand(queryInsertOrderD, conn, transaction);
                    cmdInsertOrderD.Parameters.AddWithValue("@OrderID", orderId);
                    cmdInsertOrderD.Parameters.AddWithValue("@EmployeeID", employeeId);

                    cmdInsertOrderD.ExecuteNonQuery();

                    // 🔹 ลบจาก TempOrders
                    string queryDelete = "DELETE FROM TempOrders WHERE Order_ID = @OrderID";
                    SqlCommand cmdDelete = new SqlCommand(queryDelete, conn, transaction);
                    cmdDelete.Parameters.AddWithValue("@OrderID", tempOrderId);
                    cmdDelete.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("รับออเดอร์สำเร็จ!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    }
}
