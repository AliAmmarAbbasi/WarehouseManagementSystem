using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public partial class InventoryForm : Form
    {
        SqlConnection con = new SqlConnection(
            "Data Source=LAPTOP-8DM0G8C9\\VE_SERVER;Initial Catalog=WarehouseDB;Integrated Security=True"
        );

        int selectedProductID = 0;

        public InventoryForm()
        {
            InitializeComponent();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.MultiSelect = false;

            dgvInventory.CellClick += dgvInventory_CellClick; 

            LoadInventory();
        }

        
        private void LoadInventory()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    i.InventoryID,
                    i.ProductID,
                    p.Name AS ProductName,
                    i.StockQty,
                    i.Location
                FROM Inventory i
                INNER JOIN Products p 
                ON i.ProductID = p.ProductID
            ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvInventory.DataSource = null;
            dgvInventory.DataSource = dt;
        }

       
        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

                selectedProductID = Convert.ToInt32(row.Cells[1].Value); 

                txtProductName.Text = row.Cells[2].Value.ToString();
                txtStockQty.Text = row.Cells[3].Value.ToString();
                txtLocation.Text = row.Cells[4].Value.ToString();
            }
        }

        
        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show("Please select a product first!");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                UPDATE Inventory 
                SET StockQty = @qty 
                WHERE ProductID = @id
            ", con);

            cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(txtStockQty.Text));
            cmd.Parameters.AddWithValue("@id", selectedProductID);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Stock Updated (Product table auto updated by trigger)");

            LoadInventory();
        }

      
        private void btnManageLocation_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show("Please select a product first!");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                UPDATE Inventory 
                SET Location = @loc 
                WHERE ProductID = @id
            ", con);

            cmd.Parameters.AddWithValue("@loc", txtLocation.Text);
            cmd.Parameters.AddWithValue("@id", selectedProductID);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Location Updated!");

            LoadInventory();
        }

        
        private void btnTrackStock_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    i.InventoryID,
                    i.ProductID,
                    p.Name AS ProductName,
                    i.StockQty,
                    i.Location
                FROM Inventory i
                INNER JOIN Products p 
                ON i.ProductID = p.ProductID
                WHERE i.StockQty < 10
            ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvInventory.DataSource = dt;
        }

        
        private void btnViewInventory_Click(object sender, EventArgs e)
        {
            LoadInventory();
        }
    }
}