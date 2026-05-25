using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targil_8_2
{
    internal class DBConnection
    {
        private string strCon = @"Data Source=LAPTOP-05JR1RO6\SQLEXPRESS;Initial Catalog=New;Integrated Security=True;TrustServerCertificate=True";

        private SqlConnection con;
        private SqlCommand cmd;
        private SqlDataAdapter adapter;
        private DataSet ds;
        private DataTable table;

        public DBConnection()
        {
            con = new SqlConnection(strCon);
            ds = new DataSet();
        }
        public DataTable ItemsTable()
        {
            string query = "SELECT * FROM TBItems";

            adapter = new SqlDataAdapter(query, con);

            ds = new DataSet();

            adapter.Fill(ds, "TBItems");

            table = ds.Tables["TBItems"];

            return table;
        }
        public DataTable FilterByAbovePrice(int price)
        {
            cmd = new SqlCommand("P_Item_By_Above_Price", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@price", price);

            adapter = new SqlDataAdapter(cmd);

            DataSet filterDs = new DataSet();

            adapter.Fill(filterDs, "TBItems");

            return filterDs.Tables["TBItems"];
        }
        public DataTable InsertItem(Item item)
        {
            try
            {
                DataTable itemsTable = ItemsTable();

                DataRow row = itemsTable.NewRow();

                row["Name"] = item.Name;
                row["Description"] = item.Description;
                row["Price"] = item.Price;

                itemsTable.Rows.Add(row);

                UpdateDB(itemsTable);

                return ItemsTable();
            }
            catch
            {
                return null;
            }
        }
        public DataTable DeleteItem(int code)
        {
            DataTable itemsTable = ItemsTable();

            foreach (DataRow row in itemsTable.Rows)
            {
                if ((int)row["Code"] == code)
                {
                    row.Delete();

                    UpdateDB(itemsTable);

                    return ItemsTable();
                }
            }

            return null;
        }
        public void UpdateDB(DataTable table)
        {
            string query = "SELECT * FROM TBItems";

            adapter = new SqlDataAdapter(query, con);

            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            adapter.Update(table);
        }
    }
}
    

