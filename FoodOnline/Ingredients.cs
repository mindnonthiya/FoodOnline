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
    public partial class Ingredients: Form
    {
        public Ingredients()
        {
            InitializeComponent();
        }

        private void ingredientsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ingredientsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.foodOnlineDataSet);

        }

        private void Ingredients_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'foodOnlineDataSet.Ingredients' table. You can move, or remove it, as needed.
            this.ingredientsTableAdapter.Fill(this.foodOnlineDataSet.Ingredients);

        }
    }
}
