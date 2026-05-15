using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public partial class SupplierForm : Form
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-8DM0G8C9\\VE_SERVER;Initial Catalog=WarehouseDB;Integrated Security=True");
        public SupplierForm()
        {
            InitializeComponent();
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {

        }
        private void LoadSupplierData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Suppliers", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSupplier.AutoGenerateColumns = false;
            dgvSupplier.DataSource = dt;
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("AddSupplier", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", txtSupplierName.Text);
            cmd.Parameters.AddWithValue("@Contact", txtContactNumber.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Supplier Added!");

            LoadSupplierData();
            ClearFields();
        }
     

        private void btnEditSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a supplier first!");
                return;
            }

            int id = Convert.ToInt32(dgvSupplier.SelectedRows[0].Cells["colSupplierID"].Value);

            con.Open();

            SqlCommand cmd = new SqlCommand("UpdateSupplier", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SupplierID", id);
            cmd.Parameters.AddWithValue("@Name", txtSupplierName.Text);
            cmd.Parameters.AddWithValue("@Contact", txtContactNumber.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Supplier Updated!");

            LoadSupplierData();
            ClearFields();
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a supplier first!");
                return;
            }

            int id = Convert.ToInt32(dgvSupplier.SelectedRows[0].Cells["colSupplierID"].Value);

            con.Open();

            SqlCommand cmd = new SqlCommand("DeleteSupplier", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SupplierID", id);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Supplier Deleted!");

            LoadSupplierData();
            ClearFields();
        }

        private void btnViewSuppliers_Click(object sender, EventArgs e)
        {
            LoadSupplierData();
        }
        private void ClearFields()
        {
            txtSupplierName.Clear();
            txtContactNumber.Clear();
        }
    }
}
