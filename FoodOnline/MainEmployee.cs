using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FoodOnline
{
    public partial class MainEmployee : Form
    {
        public MainEmployee(string username)
        {
            InitializeComponent();
        }

        private void btCustomer_Click(object sender, EventArgs e)
        {
            Customer orderForm = new Customer();
            orderForm.ShowDialog();
        }

        private void btEmployee_Click(object sender, EventArgs e)
        {
            Employee orderForm = new Employee();
            orderForm.ShowDialog();
        }


        private void btPO_Click_1(object sender, EventArgs e)
        {
            PO orderForm = new PO();
            orderForm.ShowDialog();
        }

        private void btPR_Click(object sender, EventArgs e)
        {
            PR orderForm = new PR();
            orderForm.ShowDialog();
        }

        private void btDelivery_Click(object sender, EventArgs e)
        {
            Delivery orderForm = new Delivery();
            orderForm.ShowDialog();
        }

        private void btCooking_Click(object sender, EventArgs e)
        {
            Cooking orderForm = new Cooking();
            orderForm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Menu orderForm = new Menu();
            orderForm.ShowDialog();
        }

        private void MainEmployee_Load(object sender, EventArgs e)
        {

        }

        private void btnReport_Click(object sender, EventArgs e)
        {

            Report orderForm = new Report();
            orderForm.ShowDialog();
        }

        private void btnIng_Click(object sender, EventArgs e)
        {
            Ingredients orderForm = new Ingredients();
            orderForm.ShowDialog();
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            Expenses orderForm = new Expenses();
            orderForm.ShowDialog();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            Payment orderForm = new Payment();
            orderForm.ShowDialog();
        }
    }
}
