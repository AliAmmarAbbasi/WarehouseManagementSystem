using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public partial class OrderForm : Form
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-8DM0G8C9\\VE_SERVER;Initial Catalog=WarehouseDB;Integrated Security=True");

        int selectedOrderID = 0;

        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;

            LoadProducts();
            LoadOrders();

            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Shipped");
            cmbStatus.Items.Add("Delivered");
        }


        private void LoadProducts()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT ProductID, Name FROM Products", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbProductName.DataSource = dt;
            cmbProductName.DisplayMember = "Name";
            cmbProductName.ValueMember = "ProductID";
        }


        private void LoadOrders()
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT 
                    o.OrderID,
                    p.Name AS ProductName,
                    o.Quantity,
                    o.Status
                FROM Orders o
                INNER JOIN Products p ON o.ProductID = p.ProductID
            ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrders.DataSource = dt;
        }


        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbProductName.SelectedValue == null || txtQuantity.Text == "")
            {
                MessageBox.Show("Fill all fields!");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Orders (ProductID, Quantity, Status)
                VALUES (@pid, @qty, 'Pending')
            ", con);

            cmd.Parameters.AddWithValue("@pid", cmbProductName.SelectedValue);
            cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(txtQuantity.Text));

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Order Created!");

            LoadOrders();
        }


        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

                selectedOrderID = Convert.ToInt32(row.Cells["colOrderID"].Value);

                txtQuantity.Text = row.Cells["colQuantity"].Value.ToString();
                cmbStatus.Text = row.Cells["colStatus"].Value.ToString();
                cmbProductName.Text = row.Cells["colProductName"].Value.ToString();
            }
        }


        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Select order first!");
                return;
            }

            string currentStatus = dgvOrders.CurrentRow.Cells["colStatus"].Value.ToString();

            if (currentStatus != "Shipped")
            {
                MessageBox.Show("Only Shipped orders can be marked as Delivered!");
                return;
            }

            if (cmbStatus.Text != "Delivered")
            {
                MessageBox.Show("You can only set status to Delivered!");
                return;
            }

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["colOrderID"].Value);

            con.Open();

            SqlCommand cmd = new SqlCommand(@"
        UPDATE Orders 
        SET Status = 'Delivered'
        WHERE OrderID = @id
    ", con);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Order Delivered!");

            LoadOrders();
        }

        private void btnAssignShipment_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Select order first!");
                return;
            }

            string currentStatus = dgvOrders.CurrentRow.Cells["colStatus"].Value.ToString();

            if (currentStatus != "Pending")
            {
                MessageBox.Show("Only Pending orders can be shipped!");
                return;
            }

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["colOrderID"].Value);

            con.Open();

            SqlCommand cmd = new SqlCommand(@"
        UPDATE Orders 
        SET Status = 'Shipped'
        WHERE OrderID = @id
    ", con);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Shipment Assigned!");

            LoadOrders();
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }
    }
}