using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FoodOnline
{
    public partial class Menu : Form
    {
        string selectedImagePath = "";
        string connectionString = "Server=mjonly;Database=FoodOniline;Integrated Security=True";

        public Menu()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;
                food_imgPictureBox.Image = Image.FromFile(selectedImagePath);
                food_imgPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void menuBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.menuBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.foodOnlineDataSet);

        }

        private void Menu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'foodOnlineDataSet.Menu' table. You can move, or remove it, as needed.
            this.menuTableAdapter.Fill(this.foodOnlineDataSet.Menu);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImagePath) || !File.Exists(selectedImagePath))
            {
                MessageBox.Show("กรุณาเลือกไฟล์รูปภาพที่ถูกต้อง");
                return;
            }

            byte[] imageData = File.ReadAllBytes(selectedImagePath);

            int foodID = 2008; // <<-- เปลี่ยนเป็น ID ที่ต้องการอัปเดต

            using (SqlConnection conn = new SqlConnection("Server=mjonly;Database=FoodOnline;Integrated Security=True;"))
            {
                string query = "UPDATE Menu SET Food_img = @Image WHERE Food_ID = @ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@Image", SqlDbType.VarBinary).Value = imageData;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = foodID;

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("อัปเดตรูปสำเร็จ!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("ไม่พบเมนูที่ต้องการอัปเดตรูป");
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection("Server=mjonly;Database=FoodOnline;Integrated Security=True;"))
            {
                string query = "SELECT * FROM Menu"; // หรือเลือกเฉพาะ column ที่ต้องการ
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                menuDataGridView.DataSource = dt; // <<< ชื่อ GridView ของคุณ
            }
        }
    }
}
    

