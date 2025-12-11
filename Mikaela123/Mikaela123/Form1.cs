using Mikaela123.Model;
using Mikaela123.Repository;
using System;
using System.Windows.Forms;


namespace Mikaela123
{
    public partial class Form1 : Form
    {
        private OrderRepository repo = new OrderRepository();
        private int selectedId = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadOrders()
        {
            dataGridOrders.DataSource = repo.GetAllOrders();




        }



        private void Form1_Load(object sender, EventArgs e)
        {
            LoadOrders();


        }
        private void ClearFields()
        {
            txtName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            cmbFood.SelectedIndex = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validation (optional but recommended)
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(cmbFood.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            OrderModel order = new OrderModel()
            {
                Name = txtName.Text,
                Food = cmbFood.Text,
                Quantity = int.Parse(txtQuantity.Text),
                Price = decimal.Parse(txtPrice.Text)
            };

            repo.AddOrder(order);
            MessageBox.Show("Order Added Successfully!");

            ClearFields();
            LoadOrders();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a record first!");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete this order?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                repo.DeleteOrder(selectedId);
                MessageBox.Show("Order Deleted Successfully!");

                ClearFields();
                LoadOrders();
                selectedId = 0;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a record first!");
                return;
            }

            // Optional: basic validation
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(cmbFood.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            OrderModel order = new OrderModel()
            {
                Id = selectedId,
                Name = txtName.Text,
                Food = cmbFood.Text,
                Quantity = int.Parse(txtQuantity.Text),
                Price = decimal.Parse(txtPrice.Text)
            };

            repo.UpdateOrder(order);
            MessageBox.Show("Order Updated Successfully!");

            ClearFields();
            LoadOrders();
            selectedId = 0;
        }

        private void dataGridOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(dataGridOrders.Rows[e.RowIndex].Cells["Id"].Value);
                txtName.Text = dataGridOrders.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                cmbFood.Text = dataGridOrders.Rows[e.RowIndex].Cells["Food"].Value.ToString();
                txtQuantity.Text = dataGridOrders.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                txtPrice.Text = dataGridOrders.Rows[e.RowIndex].Cells["Price"].Value.ToString();
            }
        }
    }
}

