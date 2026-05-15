using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public partial class ReportForm : Form
    {
        SqlConnection con = new SqlConnection(
            "Data Source=LAPTOP-8DM0G8C9\\VE_SERVER;Initial Catalog=WarehouseDB;Integrated Security=True"
        );

        public ReportForm()
        {
            InitializeComponent();
        }

        
        private void ClearGrid()
        {
            dgvReports.DataSource = null;
            dgvReports.Columns.Clear();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            ClearGrid();
        }


        private void btnStockReport_Click(object sender, EventArgs e)
        {
            try
            {
                ClearGrid();

                string query = @"
        SELECT 
            p.ProductID,
            p.Name,
            p.Price,
            i.StockQty,
            p.CreatedDate
        FROM Products p
        INNER JOIN Inventory i ON p.ProductID = i.ProductID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnSupplierReport_Click(object sender, EventArgs e)
        {
            try
            {
                ClearGrid();

                string query = @"
                SELECT 
                    SupplierID,
                    Name,
                    Contact,
                    CreatedDate
                FROM Suppliers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void btnOrderReport_Click(object sender, EventArgs e)
        {
            try
            {
                ClearGrid();

                string query = @"
                SELECT 
                    o.OrderID,
                    p.Name AS ProductName,
                    o.Quantity,
                    o.Status,
                    o.OrderDate
                FROM Orders o
                INNER JOIN Products p ON o.ProductID = p.ProductID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}