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
    public partial class PR: Form
    {
        public PR()
        {
            InitializeComponent();
        }

        private void requestPurchaseBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.requestPurchaseBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.foodOnlineDataSet);

        }

        private void PR_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'foodOnlineDataSet.RequestPurchase' table. You can move, or remove it, as needed.
            this.requestPurchaseTableAdapter.Fill(this.foodOnlineDataSet.RequestPurchase);

        }
    }
}
