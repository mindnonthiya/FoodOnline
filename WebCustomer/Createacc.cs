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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace WebCustomer
{
    public partial class Createacc: Form
    {
        public Createacc()
        {
            InitializeComponent();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่ากรอกข้อมูลครบหรือไม่
            if (string.IsNullOrWhiteSpace(txtProvince.Text) ||
                string.IsNullOrWhiteSpace(txtDistrict.Text) ||
                string.IsNullOrWhiteSpace(txtSubDistrict.Text) ||
                string.IsNullOrWhiteSpace(textName.Text) ||
                string.IsNullOrWhiteSpace(textTel.Text) ||
                string.IsNullOrWhiteSpace(textPoss.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // รวมค่าที่อยู่เป็น String เดียว
            string address = $"จังหวัด: {txtProvince.Text}, อำเภอ: {txtDistrict.Text}, ตำบล: {txtSubDistrict.Text}, {textPoss.Text}";

            // เชื่อมต่อฐานข้อมูล
            string connectionString = "Server=mjonly;Database=FoodOnline;User Id=user1;Password=mypass1;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Customer (Customer_Name, Customer_Tel, Customer_Address)
                        OUTPUT INSERTED.Customer_ID 
                        VALUES (@name, @tel, @address)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", textName.Text);
                        cmd.Parameters.AddWithValue("@tel", textTel.Text);
                        cmd.Parameters.AddWithValue("@address", address);

                        // ดึง Customer_ID ที่เพิ่มใหม่
                        int newCustomerId = Convert.ToInt32(cmd.ExecuteScalar());



                        // บันทึก Customer_ID และชื่อผู้ใช้ในระบบล็อกอิน
                        LoggedInUser.CustomerID = newCustomerId;
                        LoggedInUser.CustomerName = textName.Text;

                        MessageBox.Show($"สมัครสมาชิกสำเร็จ! ยินดีต้อนรับ {textName.Text}", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // เปิดหน้าเมนู และให้ลูกค้าเริ่มสั่งอาหารได้เลย
                        MenuForm menuForm = new MenuForm();
                        menuForm.Show();
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            // อนุญาตให้ป้อนเฉพาะตัวเลขและปุ่ม Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textPoss_KeyPress(object sender, KeyPressEventArgs e)
        {
            // อนุญาตให้ป้อนเฉพาะตัวเลขและปุ่ม Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน "ติ๊ด" 
                textTel.Focus(); // โฟกัสไปที่ TextBox ถัดไป
            }
        }

        private void textTel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน "ติ๊ด" 
                txtProvince.Focus(); // โฟกัสไปที่ TextBox ถัดไป
            }
        }

        private void txtProvince_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน "ติ๊ด" 
                txtDistrict.Focus(); // โฟกัสไปที่ TextBox ถัดไป
            }
        }

        private void txtDistrict_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน "ติ๊ด" 
                txtSubDistrict.Focus(); // โฟกัสไปที่ TextBox ถัดไป
            }
        }

        private void txtSubDistrict_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน "ติ๊ด" 
                textPoss.Focus(); // โฟกัสไปที่ TextBox ถัดไป
            }
        }

        private void textPoss_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // ป้องกันเสียงเตือน "ติ๊ด" 
                txtAddressDetail.Focus(); // โฟกัสไปที่ TextBox ถัดไป
            }
        }

        private void txtAddressDetail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSignUp.PerformClick(); // กดปุ่มบันทึก
            }
        }
    }
}
