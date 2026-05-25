using System.Collections.Generic;
using System.Data;

namespace Targil_8_2
{
    public partial class Form1 : Form
    {
        private store store;
        private DataTable currentTable;
        public Form1()
        {
            InitializeComponent();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtFilterPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            store = new store();

            currentTable = store.ItemsTable();

            dataGridView1.DataSource = currentTable;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            int price = int.Parse(txtFilterPrice.Text);

            currentTable = store.FilterByAbovePrice(price);

            dataGridView1.DataSource = currentTable;
        }

        private void btnCancelFilter_Click(object sender, EventArgs e)
        {
            currentTable = store.ItemsTable();

            dataGridView1.DataSource = currentTable;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string description = txtDescription.Text;
            int price = int.Parse(txtPrice.Text);

            Item item = new Item(name, description, price);

            currentTable = store.InsertItem(item);

            if (currentTable != null)
            {
                dataGridView1.DataSource = currentTable;
            }
            else
            {
                MessageBox.Show("Item was not inserted");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int code;

            if (!int.TryParse(txtDeleteCode.Text, out code))
            {
                MessageBox.Show("Please enter a numeric code");
                return;
            }

            currentTable = store.DeleteItem(code);

            if (currentTable != null)
            {
                dataGridView1.DataSource = currentTable;
            }
            else
            {
                MessageBox.Show("Item was not found");
            }
        }

        private void btnUpdateDB_Click(object sender, EventArgs e)
        {
            store.Update(currentTable);

            currentTable = store.ItemsTable();

            dataGridView1.DataSource = currentTable;

            MessageBox.Show("Data base was updated");
        }

        private void txtDeleteCode_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
    







