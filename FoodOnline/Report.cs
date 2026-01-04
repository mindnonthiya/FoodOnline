using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FoodOnline
{
    public partial class Report: Form
    {
        private int currentRowIndex = 0; // เก็บตำแหน่งแถวที่กำลังพิมพ์
        private string connectionString = "Server=localhost;Database=FoodOnline;User Id=user1;Password=mypass1;";
        private PrintDocument printDocument1 = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
        private DataTable menuData = new DataTable();
        private DataTable employeeData = new DataTable(); // ตารางข้อมูลพนักงาน
        private bool isPrintingMenu = false; // ตัวแปรบ่งชี้ว่าเลือกพิมพ์เมนูหรือพนักงาน
        private DataTable purchaseOrderData = new DataTable();
        private DataTable requestPurchaseData = new DataTable();
        private DataTable ingData = new DataTable();
        private DataTable cookingData = new DataTable();
        private DataTable expensesData = new DataTable();
        private DataTable foodOrderData = new DataTable(); 
        private DataTable poDetailData = new DataTable();
        private DataTable customerData = new DataTable();
        private DataTable deliveryData = new DataTable();

        private enum PrintType { Menu, Employee, PurchaseOrder, RequestPurchase, Ingredients, Cooking, Expenses, FoodOrders, Customer, Delivery }
        private PrintType currentPrintType;
        private List<dynamic> purchaseOrderGroupedData = new List<dynamic>();  // ประกาศตัวแปร




        public Report()
        {
            InitializeComponent();
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
        }


        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            int startX = 50;
            int startY = 50;
            int offsetY = 20;
            int pageHeight = e.MarginBounds.Height;
            int imageWidth = 100, imageHeight = 100;
            int textStartX = startX + imageWidth + 10;

            Font fontTitle = new Font("Tahoma", 14, FontStyle.Bold);
            Font fontData = new Font("Tahoma", 10);
            Brush brush = Brushes.Black;

            int rowIndex = currentRowIndex;

            // 🥘 พิมพ์เมนูอาหาร
            if (currentPrintType == PrintType.Menu)
            {
                e.Graphics.DrawString("เมนูอาหาร", fontTitle, Brushes.Black, startX, startY);
                startY += 40;

                while (rowIndex < menuData.Rows.Count)
                {
                    DataRow row = menuData.Rows[rowIndex];

                    if (startY + imageHeight > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    Image foodImage = null;
                    if (row["Food_img"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])row["Food_img"];
                        if (imgBytes.Length > 0)
                        {
                            using (MemoryStream ms = new MemoryStream(imgBytes))
                            {
                                foodImage = Image.FromStream(ms);
                            }
                        }
                    }

                    if (foodImage != null)
                    {
                        e.Graphics.DrawImage(foodImage, startX, startY, imageWidth, imageHeight);
                    }

                    e.Graphics.DrawString("ชื่อเมนู: " + row["Food_Name"].ToString(), fontData, Brushes.Black, textStartX, startY);
                    e.Graphics.DrawString("ประเภท: " + row["Food_Type"].ToString(), fontData, Brushes.Black, textStartX, startY + offsetY);
                    e.Graphics.DrawString("ราคา: " + row["Food_Price"].ToString() + " บาท", fontData, Brushes.Black, textStartX, startY + (offsetY * 2));
                    e.Graphics.DrawString("รายละเอียด: " + row["Food_Description"].ToString(), fontData, Brushes.Gray, textStartX, startY + (offsetY * 3));

                    startY += imageHeight + 20;
                    rowIndex++;
                }

                
            }

            // 📝 พิมพ์รายงานคำสั่งซื้อ
            else if (currentPrintType == PrintType.FoodOrders)
            {
                e.Graphics.DrawString("รายงานคำสั่งซื้อ (Food Orders)", fontTitle, Brushes.Black, startX, startY);
                startY += 40;

                while (rowIndex < foodOrderData.Rows.Count)
                {
                    DataRow row = foodOrderData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสคำสั่งซื้อ: " + row["Order_ID"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("ชื่อลูกค้า: " + row["Customer_Name"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("รหัสอาหาร: " + row["Food_ID_FK"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("วิธีการชำระเงิน: " + row["MethodPay_Name"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("ยอดรวม: " + row["Total_Price"].ToString() + " บาท", fontData, Brushes.Black, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, Brushes.Black, startX, startY);
                    startY += 40;

                    rowIndex++;
                }

                
            }
            // 👨‍💼 พิมพ์รายชื่อพนักงาน
            else if (currentPrintType == PrintType.Employee)
            {
                e.Graphics.DrawString("รายชื่อพนักงาน", fontTitle, Brushes.Black, startX, startY);
                startY += 40;

                while (rowIndex < employeeData.Rows.Count)
                {
                    DataRow row = employeeData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสพนักงาน: " + row["Employee_ID"].ToString(), fontData, Brushes.Black, startX, startY);
                    e.Graphics.DrawString("ชื่อ: " + row["Employee_Name"].ToString(), fontData, Brushes.Black, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("ที่อยู่: " + row["Employee_Address"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("เพศ: " + row["Employee_Gender"].ToString(), fontData, Brushes.Black, startX, startY);
                    e.Graphics.DrawString("ตำแหน่ง: " + row["Employee_Positon"].ToString(), fontData, Brushes.Black, startX + 200, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, Brushes.Black, startX, startY);
                    startY += 40;

                    rowIndex++;
                }

               
            }
            // 📜 พิมพ์ใบสั่งซื้อ
            else if (currentPrintType == PrintType.PurchaseOrder)
            {
                e.Graphics.DrawString("ใบสั่งซื้อ (Purchase Order)", fontTitle, Brushes.Black, startX, startY);
                startY += 40;

                while (rowIndex < purchaseOrderData.Rows.Count)
                {
                    DataRow row = purchaseOrderData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสใบสั่งซื้อ: " + row["PO_ID"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("ยอดรวม: " + row["PO_Total"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, Brushes.Black, startX, startY);
                    startY += 40;

                    rowIndex++;
                }

                
            }
            // 📄 พิมพ์ใบขอซื้อ
            else if (currentPrintType == PrintType.RequestPurchase)
            {
                e.Graphics.DrawString("ใบขอซื้อ (Request Purchase)", fontTitle, Brushes.Black, startX, startY);
                startY += 40;

                while (rowIndex < requestPurchaseData.Rows.Count)
                {
                    DataRow row = requestPurchaseData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสใบขอซื้อ: " + row["PR_ID"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("ยอดรวม: " + row["PR_Total"].ToString(), fontData, Brushes.Black, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, Brushes.Black, startX, startY);
                    startY += 40;

                    rowIndex++;
                }

                
            }
            else if (currentPrintType == PrintType.Ingredients)
            {
                e.Graphics.DrawString("รายการวัตถุดิบ (Ingredients)", fontTitle, brush, startX, startY);
                startY += 40;

                while (rowIndex < ingData.Rows.Count)
                {
                    DataRow row = ingData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสวัตถุดิบ: " + row["Ing_ID"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("ชื่อวัตถุดิบ: " + row["Ing_Name"], fontData, brush, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("ประเภท: " + row["Ing_Type"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("ระดับต่ำสุด: " + row["Ing_Grade"], fontData, brush, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("จำนวนคงเหลือ: " + row["Ing_Amount"], fontData, brush, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, brush, startX, startY);
                    startY += 40;

                    rowIndex++;
                }
                
            }
            else if (currentPrintType == PrintType.Cooking)
            {
                e.Graphics.DrawString("ข้อมูลการทำอาหาร (Cooking)", fontTitle, brush, startX, startY);
                startY += 40;

                while (rowIndex < cookingData.Rows.Count)
                {
                    DataRow row = cookingData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสออเดอร์: " + row["OrderD_ID"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("รหัสพนักงาน: " + row["Employee_ID_FK"], fontData, brush, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("รายการทำอาหาร: " + row["Cook_List"], fontData, brush, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("หมายเหตุ: " + row["Cook_Note"], fontData, brush, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("สถานะ: " + row["Cook_Status"], fontData, brush, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, brush, startX, startY);
                    startY += 40;

                    rowIndex++;
                }
            }
            else if (currentPrintType == PrintType.Expenses)
            {
                e.Graphics.DrawString("รายงานค่าใช้จ่าย (Expenses)", fontTitle, brush, startX, startY);
                startY += 40;

                while (rowIndex < expensesData.Rows.Count)
                {
                    DataRow row = expensesData.Rows[rowIndex];

                    if (startY + 100 > pageHeight)
                    {
                        e.HasMorePages = true;
                        currentRowIndex = rowIndex;
                        return;
                    }

                    e.Graphics.DrawString("รหัสค่าใช้จ่าย: " + row["Expenses_ID"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("รหัสใบสั่งซื้อ: " + row["PO_ID_FK"], fontData, brush, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("รหัสอ้างอิง: " + row["Reference_ID"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("วันที่: " + row["Expenses_Date"], fontData, brush, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("เวลา: " + row["Expenses_Time"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("ประเภท: " + row["Expenses_Type"], fontData, brush, startX + 200, startY);
                    startY += 20;
                    e.Graphics.DrawString("ยอดรวม: " + row["Expenses_Total"] + " บาท", fontData, brush, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("หมายเหตุ: " + row["Expenses_Note"], fontData, brush, startX, startY);
                    startY += 20;
                    e.Graphics.DrawString("วิธีชำระเงิน: " + row["Expenses_Method"], fontData, brush, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, brush, startX, startY);
                    startY += 40;

                    rowIndex++;
                }
            }
            else if (currentPrintType == PrintType.Customer && customerData != null)
            {
                e.Graphics.DrawString("ข้อมูลลูกค้า (Customer)", fontTitle, brush, startX, startY);
                startY += 40;

                while (rowIndex < customerData.Rows.Count)
                {
                    DataRow row = customerData.Rows[rowIndex];

                    if (startY + 100 > pageHeight) { e.HasMorePages = true; currentRowIndex = rowIndex; return; }

                    e.Graphics.DrawString("รหัสลูกค้า: " + row["Customer_ID"], fontData, brush, startX, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("ชื่อลูกค้า: " + row["Customer_Name"], fontData, brush, startX, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("ที่อยู่: " + row["Customer_Address"], fontData, brush, startX, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("โทรศัพท์: " + row["Customer_Tel"], fontData, brush, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, brush, startX, startY);
                    startY += 40;

                    rowIndex++;
                }
            }
            else if (currentPrintType == PrintType.Delivery && deliveryData != null)
            {
                e.Graphics.DrawString("ข้อมูลการจัดส่ง (Delivery)", fontTitle, brush, startX, startY);
                startY += 40;

                while (rowIndex < deliveryData.Rows.Count)
                {
                    DataRow row = deliveryData.Rows[rowIndex];

                    if (startY + 100 > pageHeight) { e.HasMorePages = true; currentRowIndex = rowIndex; return; }

                    e.Graphics.DrawString("รหัสการจัดส่ง: " + row["Delivery_ID"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("วันที่: " + row["Delivery_Date"], fontData, brush, startX + 200, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("เวลา: " + row["Delivery_Time"], fontData, brush, startX, startY);
                    e.Graphics.DrawString("สถานะ: " + row["Delivery_Status"], fontData, brush, startX + 200, startY);
                    startY += offsetY;
                    e.Graphics.DrawString("ที่อยู่: " + row["Delivery_Add"], fontData, brush, startX, startY);
                    startY += 40;
                    e.Graphics.DrawString("------------------------------------------------------", fontData, brush, startX, startY);
                    startY += 40;

                    rowIndex++;
                }
            }
            e.HasMorePages = false;
            currentRowIndex = 0;
        }


                private void Report_Load(object sender, EventArgs e)
        {
            LoadMenuData();
            LoadEmployeeData();
            LoadPurchaseOrderWithIngredients();
            LoadRequestPurchaseWithIngredients();
            LoadIngredientsData();
        }

        private void LoadPurchaseOrderWithIngredients()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT 
            po.PO_ID,
            po.PO_Date,
            po.PO_Total,
            po.PO_Status,
            po.PO_Recieve,
            ing.Ing_Name,
            ing.Ing_Type
        FROM 
            PurchaseOrder po
        JOIN 
            PO_detail pod ON po.PO_ID = pod.PO_ID_FK
        JOIN 
            Ingredients ing ON pod.Ing_ID = ing.Ing_ID
        ORDER BY 
            po.PO_ID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                purchaseOrderData.Clear();
                adapter.Fill(purchaseOrderData);
            }
            // ไม่ต้องทำการจัดกลุ่ม (grouping) ข้อมูลอีกต่อไป
        }

        private void LoadRequestPurchaseWithIngredients()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT 
            pr.PR_ID,
            pr.PR_Date,
            pr.PR_Total,
            pr.PR_Status,
            ing.Ing_Name,
            ing.Ing_Type
        FROM 
            RequestPurchase pr
        JOIN 
            PR_detail prd ON pr.PR_ID = prd.PR_ID_FK
        JOIN 
            Ingredients ing ON prd.Ing_ID = ing.Ing_ID
        ORDER BY 
            pr.PR_ID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                requestPurchaseData.Clear();
                adapter.Fill(requestPurchaseData);
            }
            // ไม่ต้องทำการจัดกลุ่ม (grouping) ข้อมูลอีกต่อไป
        }

        private void LoadDeliveryData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT 
            Delivery_ID,
            Delivery_Date,
            Delivery_Time,
            Delivery_Status,
            Delivery_Add
        FROM 
            Delivery
        ORDER BY 
            Delivery_ID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                deliveryData.Clear();
                adapter.Fill(deliveryData);
            }
        }


        private void LoadIngredientsData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Ing_ID, Ing_Name, Ing_Type, Ing_Amount, Ing_Grade FROM Ingredients";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                ingData.Clear();
                adapter.Fill(ingData);
            }
        }
        private void LoadMenuData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Food_ID, Food_Name, Food_Description, Food_Price, Food_Type, Food_img FROM Menu";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                menuData.Clear();
                adapter.Fill(menuData);
            }
        }



        private void btnPrintMenu_Click(object sender, EventArgs e)
        {
            isPrintingMenu = true; // ตั้งค่าให้พิมพ์เมนู
            if (menuData.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีข้อมูลในเมนู", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            currentPrintType = PrintType.Menu;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog(); // แสดงตัวอย่างก่อนพิมพ์
        }

        private void btnPrintEmployee_Click(object sender, EventArgs e)
        {
            isPrintingMenu = false; // ตั้งค่าให้พิมพ์พนักงาน
            if (employeeData.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีข้อมูลพนักงาน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPrintType = PrintType.Employee;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog(); // แสดงตัวอย่างก่อนพิมพ์
        }
        

        // ฟังก์ชันโหลดข้อมูลพนักงาน
        private void LoadEmployeeData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Employee_ID, Employee_Name, Employee_Address, Employee_Gender, Employee_Birth, Employee_Positon, Employee_Password FROM Employee";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                employeeData.Clear();
                adapter.Fill(employeeData);
            }
        }
        private void LoadCookingData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT OrderD_ID, Employee_ID_FK, Cook_List, Cook_Note, Cook_Status FROM Cooking";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                cookingData.Clear();
                adapter.Fill(cookingData);
            }
        }

        private void LoadExpensesData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Expenses_ID, PO_ID_FK, Reference_ID, Expenses_Date, Expenses_Time, " +
                               "Expenses_Type, Expenses_Total, Expenses_Note, Expenses_Method FROM Expenses";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                expensesData.Clear();
                adapter.Fill(expensesData);
            }
        }

        private void LoadFoodOrderData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT fo.Order_ID, fo.Customer_ID_FK, c.Customer_Name, fo.Food_ID_FK, fo.Payment_ID_FK, 
                   mp.MethodPay_Name, fo.Order_Name, fo.Order_Date, fo.Order_Time, fo.Total_Price
            FROM FoodOrders fo
            JOIN Customer c ON fo.Customer_ID_FK = c.Customer_ID
            JOIN MethodPay mp ON fo.Payment_ID_FK = mp.MethodPay_ID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                foodOrderData.Clear();
                adapter.Fill(foodOrderData);
            }
        }

        private void LoadCustomerData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT 
            Customer_ID,
            Customer_Name,
            Customer_Address,
            Customer_Tel
        FROM 
            Customer
        ORDER BY 
            Customer_ID";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                customerData.Clear();
                adapter.Fill(customerData);
            }
        }


        private void btnPO_Click(object sender, EventArgs e)
        {
            currentPrintType = PrintType.PurchaseOrder;
            ShowPrintPreview();
        }

        private void btnPR_Click(object sender, EventArgs e)
        {
            currentPrintType = PrintType.RequestPurchase;
            ShowPrintPreview();
        }

        private void ShowPrintPreview()
        {
            if ((currentPrintType == PrintType.Menu && menuData.Rows.Count == 0) ||
                (currentPrintType == PrintType.Employee && employeeData.Rows.Count == 0) ||
                (currentPrintType == PrintType.PurchaseOrder && purchaseOrderData.Rows.Count == 0) ||
                (currentPrintType == PrintType.RequestPurchase && requestPurchaseData.Rows.Count == 0))
            {
                MessageBox.Show("ไม่มีข้อมูลที่ต้องการพิมพ์", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnIng_Click(object sender, EventArgs e)
        {
            LoadIngredientsData();

            if (ingData.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีข้อมูลวัตถุดิบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPrintType = PrintType.Ingredients;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnCooking_Click(object sender, EventArgs e)
        {
            LoadCookingData();

            if (cookingData.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีข้อมูลการทำอาหาร", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPrintType = PrintType.Cooking;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            LoadExpensesData();

            if (expensesData.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีข้อมูลค่าใช้จ่าย", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPrintType = PrintType.Expenses;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            LoadFoodOrderData();

            if (foodOrderData.Rows.Count == 0)
            {
                MessageBox.Show("ไม่มีข้อมูลคำสั่งซื้อ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPrintType = PrintType.FoodOrders;
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            currentPrintType = PrintType.Customer; // เปลี่ยนประเภทการพิมพ์เป็น Customer
            LoadCustomerData(); // โหลดข้อมูลลูกค้า
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog(); // แสดงตัวอย่างก่อนพิมพ์
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            currentPrintType = PrintType.Delivery; // เปลี่ยนประเภทการพิมพ์เป็น Delivery
            LoadDeliveryData(); // โหลดข้อมูลการจัดส่ง
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog(); // แสดงตัวอย่างก่อนพิมพ์
        }
    }
}
