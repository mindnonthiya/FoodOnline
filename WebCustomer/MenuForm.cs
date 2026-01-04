using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WebCustomer
{
    public partial class MenuForm : Form
    {
        private Dictionary<string, int> cart = new Dictionary<string, int>();
        private string connectionString = "server=mjonly; user id=user1; password=mypass1; database=FoodOnline";

        public MenuForm()
        {
            InitializeComponent();
            LoadMenuItems();
            CreateOrderButton();
        }

        private void LoadMenuItems()
        {
            flowLayoutPanel1.Controls.Clear();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Food_Name, Food_Price, Food_img FROM Menu";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    AddMenuItem(row["Food_Name"].ToString(), Convert.ToDecimal(row["Food_Price"]), row["Food_img"] as byte[]);
                }
            }
        }

        private void AddMenuItem(string name, decimal price, byte[] imageData)
        {
            Panel panel = new Panel
            {
                Size = new Size(200, 320),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            PictureBox pictureBox = new PictureBox
            {
                Size = new Size(180, 120),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            if (imageData != null)
            {
                using (var ms = new System.IO.MemoryStream(imageData))
                {
                    pictureBox.Image = Image.FromStream(ms);
                }
            }

            Label lblName = new Label
            {
                Text = name,
                Location = new Point(10, 140),
                Size = new Size(180, 40),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblPrice = new Label
            {
                Text = $"ราคา: {price:0.00} บาท",
                Size = new Size(180, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(10, 180)
            };

            TableLayoutPanel quantityPanel = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Size = new Size(180, 40),
                Location = new Point(10, 220),
                BackColor = Color.Transparent
            };
            quantityPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            quantityPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            quantityPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            Button btnMinus = new Button { Text = "-", Dock = DockStyle.Fill, Font = new Font("Arial", 10, FontStyle.Bold) };
            Label lblQuantity = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            Button btnPlus = new Button { Text = "+", Dock = DockStyle.Fill, Font = new Font("Arial", 10, FontStyle.Bold) };

            btnMinus.Click += (s, e) => UpdateQuantity(name, lblQuantity, -1);
            btnPlus.Click += (s, e) => UpdateQuantity(name, lblQuantity, 1);

            quantityPanel.Controls.Add(btnMinus, 0, 0);
            quantityPanel.Controls.Add(lblQuantity, 1, 0);
            quantityPanel.Controls.Add(btnPlus, 2, 0);

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblPrice);
            panel.Controls.Add(quantityPanel);
            flowLayoutPanel1.Controls.Add(panel);
        }

        private void UpdateQuantity(string name, Label lblQuantity, int change)
        {
            if (cart.ContainsKey(name))
                cart[name] += change;
            else if (change > 0)
                cart[name] = 1;

            if (cart[name] <= 0)
                cart.Remove(name);

            lblQuantity.Text = cart.ContainsKey(name) ? cart[name].ToString() : "0";
        }

        private void CreateOrderButton()
        {
            Button btnOrder = new Button
            {
                Text = "สั่งอาหาร",
                Size = new Size(120, 40),
                Location = new Point(this.Width - 140, this.Height - 80)
            };
            btnOrder.Click += (s, e) => ShowCart();
            this.Controls.Add(btnOrder);
        }

        private void ShowCart()
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("ยังไม่มีสินค้าในตะกร้า", "ตะกร้าว่าง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ส่ง cart ไปที่ฟอร์ม Order
            Order orderForm = new Order(cart);
            orderForm.ShowDialog();
        }

        
    }
}
