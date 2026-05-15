using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductForm p = new ProductForm();
            p.Show();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            SupplierForm s = new SupplierForm();
            s.Show();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryForm i = new InventoryForm();
            i.Show();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OrderForm o = new OrderForm();
            o.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm r = new ReportForm();
            r.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm l = new LoginForm();
            l.Show();
            this.Hide();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
