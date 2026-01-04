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
    public partial class PO: Form
    {
        public PO()
        {
            InitializeComponent();
        }

        private void purchaseOrderBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.purchaseOrderBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.foodOnlineDataSet);

        }

        private void PO_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'foodOnlineDataSet.PurchaseOrder' table. You can move, or remove it, as needed.
            this.purchaseOrderTableAdapter.Fill(this.foodOnlineDataSet.PurchaseOrder);

        }
    }
}
