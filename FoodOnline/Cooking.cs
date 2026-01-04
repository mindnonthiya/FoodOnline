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
    public partial class Cooking : Form
    {
        public Cooking()
        {
            InitializeComponent();
        }

        private void cookingBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.cookingBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.foodOnlineDataSet);

        }

        private void Cooking_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'foodOnlineDataSet.Cooking' table. You can move, or remove it, as needed.
            this.cookingTableAdapter.Fill(this.foodOnlineDataSet.Cooking);

        }
    }
}
