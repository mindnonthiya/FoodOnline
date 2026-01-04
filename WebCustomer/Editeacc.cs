using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WebCustomer
{
    public partial class Editeacc : Form
    {
        private string connectionString = "server=mjonly; user id=user1; password=mypass1; database=FoodOnline";
        private int customerID; // เก็บค่า Customer_ID

        // ✅ Constructor ไม่มีพารามิเตอร์
        public Editeacc()
        {
            InitializeComponent();
        }

        // ✅ ฟังก์ชันโหลดข้อมูลลูกค้า
        public void LoadCustomerData(int customerID, string name, string tel, string province, string district, string subDistrict, string poss, string addressDetail)
        {
            this.customerID = customerID;

            // ตรวจสอบว่าคอนโทรลมีอยู่จริงก่อนเซ็ตค่า
            if (textName != null) textName.Text = name;
            if (textTel != null) textTel.Text = tel;
            if (txtProvince != null) txtProvince.Text = province;
            if (txtDistrict != null) txtDistrict.Text = district;
            if (txtSubDistrict != null) txtSubDistrict.Text = subDistrict;
            if (textPoss != null) textPoss.Text = poss;
            if (txtAddressDetail != null) txtAddressDetail.Text = addressDetail;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newName = textName.Text.Trim();
            string newTel = textTel.Text.Trim();
            string newProvince = txtProvince.Text.Trim();
            string newDistrict = txtDistrict.Text.Trim();
            string newSubDistrict = txtSubDistrict.Text.Trim();
            string newPoss = textPoss.Text.Trim();
            string newAddressDetail = txtAddressDetail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newTel))
            {
                MessageBox.Show("กรุณากรอกชื่อและเบอร์โทรศัพท์", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullAddress = $"{newProvince}, {newDistrict}, {newSubDistrict}, {newPoss}, {newAddressDetail}";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string updateQuery = @"
                    UPDATE Customer 
                    SET Customer_Name = @Name, 
                        Customer_Tel = @Tel, 
                        Customer_Address = @Address 
                    WHERE Customer_ID = @CustomerID";

                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", newName);
                    cmd.Parameters.AddWithValue("@Tel", newTel);
                    cmd.Parameters.AddWithValue("@Address", fullAddress);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("บันทึกข้อมูลเรียบร้อย!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close(); // ปิดฟอร์ม
                    }
                    else
                    {
                        MessageBox.Show("ไม่สามารถบันทึกข้อมูลได้", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // ตรวจสอบว่ามี Customer_ID หรือไม่
            if (customerID <= 0)
            {
                MessageBox.Show("ไม่พบข้อมูลลูกค้า กรุณาเลือกลูกค้าก่อน!", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ดึงค่าที่แก้ไขจาก TextBox
            string newName = textName.Text.Trim();
            string newTel = textTel.Text.Trim();
            string newProvince = txtProvince.Text.Trim();
            string newDistrict = txtDistrict.Text.Trim();
            string newSubDistrict = txtSubDistrict.Text.Trim();
            string newPoss = textPoss.Text.Trim();
            string newAddressDetail = txtAddressDetail.Text.Trim();

            // ตรวจสอบว่าชื่อและเบอร์โทรไม่ว่าง
            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newTel))
            {
                MessageBox.Show("กรุณากรอกชื่อและเบอร์โทรศัพท์", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // สร้างที่อยู่ใหม่จาก TextBox
            string fullAddress = $"{newProvince}, {newDistrict}, {newSubDistrict}, {newPoss}, {newAddressDetail}";

            // อัปเดตข้อมูลในฐานข้อมูล
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string updateQuery = @"
            UPDATE Customer 
            SET Customer_Name = @Name, 
                Customer_Tel = @Tel, 
                Customer_Address = @Address 
            WHERE Customer_ID = @CustomerID";

                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", newName);
                    cmd.Parameters.AddWithValue("@Tel", newTel);
                    cmd.Parameters.AddWithValue("@Address", fullAddress);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("อัปเดตข้อมูลเรียบร้อย!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("ไม่สามารถอัปเดตข้อมูลได้", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
