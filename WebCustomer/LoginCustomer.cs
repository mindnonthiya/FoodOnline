using WebCustomer.FoodOnlineDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace WebCustomer
{
    public partial class LoginCustomer : Form
    {

        private FoodOnlineDataSet foodOnlineDataSet;
        private FoodOnlineDataSetTableAdapters.CustomerTableAdapter customerTableAdapter;

        public LoginCustomer()
        {
            InitializeComponent();
            LoadDataSource();
            txtPassword.PasswordChar = '●';
        }

        private void LoadDataSource()
        {
            try
            {
                // ตรวจสอบว่า DataSet และ TableAdapter ถูกสร้างขึ้นแล้วหรือยัง
                if (foodOnlineDataSet == null)
                    foodOnlineDataSet = new FoodOnlineDataSet();

                if (customerTableAdapter == null)
                    customerTableAdapter = new FoodOnlineDataSetTableAdapters.CustomerTableAdapter();

                // โหลดข้อมูลจาก Employees Table
                this.customerTableAdapter.Fill(this.foodOnlineDataSet.Customer);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data: " + ex.Message, "Data Source Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("กรุณากรอก Username และ Password", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ค้นหา Username และ Password ใน DataSet
            DataRow[] foundUsers = foodOnlineDataSet.Customer.Select($"Customer_Name = '{username}' AND Customer_Tel = '{password}'");

            if (foundUsers.Length > 0)
            {

                // ดึง Customer_ID จาก DataRow และกำหนดค่าให้ LoggedInUser
                int customerID = Convert.ToInt32(foundUsers[0]["Customer_ID"]);
                LoggedInUser.CustomerID = customerID;
                LoggedInUser.CustomerName = username;

                MessageBox.Show($"Login Successful !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ซ่อน LoginForm และเปิด MenuForm
                this.Hide();
                MenuForm mainForm = new MenuForm();
                mainForm.ShowDialog();
                this.Show(); // กลับมาแสดง LoginForm เมื่อปิด MenuForm
            }
            else
            {
                MessageBox.Show("Username หรือ Password ไม่ถูกต้อง", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginCustomer_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // ปิดโปรแกรม
        }

        private void btnCreateAcc_Click(object sender, EventArgs e)
        {
            Createacc mainForm = new Createacc(); // ส่ง Username ไป MainForm
            mainForm.ShowDialog();
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน
                SendKeys.Send("{TAB}"); // ไปยัง Control ถัดไป
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick(); // กดปุ่มบันทึก
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่า txtUsername ไม่ว่าง
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("กรุณากรอก Username ก่อนแก้ไขข้อมูล", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ดึงข้อมูลลูกค้าจากฐานข้อมูล
            using (SqlConnection conn = new SqlConnection("server=mjonly; user id=user1; password=mypass1; database=FoodOnline"))
            {
                conn.Open();
                string query = "SELECT Customer_ID, Customer_Name, Customer_Tel, Customer_Address FROM Customer WHERE Customer_Name = @Username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // พบข้อมูล
                        {
                            int customerID = Convert.ToInt32(reader["Customer_ID"]);
                            string name = reader["Customer_Name"].ToString();
                            string tel = reader["Customer_Tel"].ToString();

                            string fullAddress = reader["Customer_Address"].ToString();
                            string[] addressParts = fullAddress.Split(',');

                            string province = addressParts.Length > 0 ? addressParts[0].Trim() : "";
                            string district = addressParts.Length > 1 ? addressParts[1].Trim() : "";
                            string subDistrict = addressParts.Length > 2 ? addressParts[2].Trim() : "";
                            string poss = addressParts.Length > 3 ? addressParts[3].Trim() : "";
                            string addressDetail = addressParts.Length > 4 ? addressParts[4].Trim() : "";

                            // ค้นหาว่าฟอร์ม Editeacc เปิดอยู่หรือไม่
                            Editeacc editForm = Application.OpenForms["Editeacc"] as Editeacc;

                            if (editForm == null)
                            {
                                // ถ้ายังไม่มี ให้สร้างใหม่แล้วแสดง
                                editForm = new Editeacc();
                                editForm.Show();
                            }

                            // โหลดข้อมูลเข้าสู่ฟอร์ม Editeacc
                            editForm.LoadCustomerData(customerID, name, tel, province, district, subDistrict, poss, addressDetail);
                            editForm.BringToFront(); // นำฟอร์มมาอยู่ด้านหน้า
                        }
                        else
                        {
                            MessageBox.Show("ไม่พบข้อมูลลูกค้า", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }
    }
}
