using FoodOnline.FoodOnlineDataSetTableAdapters;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FoodOnline
{
    

    public partial class Login : Form
    {
        private FoodOnlineDataSet foodOnlineDataSet;
        private FoodOnlineDataSetTableAdapters.EmployeeTableAdapter employeeTableAdapter;

        public Login()
        {
            InitializeComponent();
            LoadDataSource();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void LoadDataSource()
        {
            try
            {
                // ตรวจสอบว่า DataSet และ TableAdapter ถูกสร้างขึ้นแล้วหรือยัง
                if (foodOnlineDataSet == null)
                    foodOnlineDataSet = new FoodOnlineDataSet();

                if (employeeTableAdapter == null)
                    employeeTableAdapter = new FoodOnlineDataSetTableAdapters.EmployeeTableAdapter();

                // โหลดข้อมูลจาก Employees Table
                this.employeeTableAdapter.Fill(this.foodOnlineDataSet.Employee);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data: " + ex.Message, "Data Source Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("กรุณากรอก Username และ Password", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ค้นหา Username และ Password ใน DataSet
            DataRow[] foundUsers = foodOnlineDataSet.Employee.Select($"Employee_Name = '{username}' AND Employee_Password = '{password}'");

            if (foundUsers.Length > 0)
            {
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // ซ่อน LoginForm และเปิด MainForm
                this.Hide();
                MainEmployee mainForm = new MainEmployee(username); // ส่ง Username ไป MainForm
                mainForm.ShowDialog();
                this.Show(); // กลับมาแสดง LoginForm เมื่อปิด MainForm
            }
            else
            {
                MessageBox.Show("Username หรือ Password ไม่ถูกต้อง", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // ปิดโปรแกรม
        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendKeys.Send("{TAB}"); // เลื่อนไปช่องถัดไป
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
    }
    
}

