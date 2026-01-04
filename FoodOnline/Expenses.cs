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
    public partial class Expenses: Form
    {
        public Expenses()
        {
            InitializeComponent();
        }

        private void expensesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.expensesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.foodOnlineDataSet);

        }

        private void Expenses_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'foodOnlineDataSet.Expenses' table. You can move, or remove it, as needed.
            this.expensesTableAdapter.Fill(this.foodOnlineDataSet.Expenses);

        }
    }
}
