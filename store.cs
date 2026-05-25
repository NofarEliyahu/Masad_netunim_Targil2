using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Targil_8_2
{
    internal class store
    {
        private DBConnection db;

        public store()
        {
            db = new DBConnection();
        }

        public DataTable ItemsTable()
        {
            return db.ItemsTable();
        }

        public DataTable FilterByAbovePrice(int price)
        {
            return db.FilterByAbovePrice(price);
        }

        public DataTable InsertItem(Item item)
        {
            return db.InsertItem(item);
        }

        public DataTable DeleteItem(int code)
        {
            return db.DeleteItem(code);
        }

        public void Update(DataTable table)
        {
            db.UpdateDB(table);
        }
    }
}
    

