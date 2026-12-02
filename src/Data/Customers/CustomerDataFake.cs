using System.Data;

namespace Purupuru.ThreeLayer.Data.Customers
{
    /// <summary>
    /// In-memory stand-in with the same shape as the SQL module.
    /// Lets the screens run without a database: on a laptop in a meeting, in a UI smoke test,
    /// or on day one of a new developer. The screens cannot tell the difference, which is the point.
    /// </summary>
    public sealed class CustomerDataFake : ICustomerData
    {
        private readonly DataTable _rows = BuildRows();

        public DataTable Search(string text)
        {
            text = (text ?? "").Trim().Replace("'", "''");
            var filter = text.Length == 0
                ? ""
                : "Name LIKE '%" + text + "%' OR Code LIKE '" + text + "%'";

            using (var view = new DataView(_rows, filter, "Name", DataViewRowState.CurrentRows))
            {
                return view.ToTable();
            }
        }

        private static DataTable BuildRows()
        {
            var table = new DataTable("Customers");
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Code", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Email", typeof(string));

            // Dummy data. Names and addresses are invented; ".example" is a reserved domain.
            table.Rows.Add(1, "C0001", "Blue Harbor Trading", "orders@blueharbor.example");
            table.Rows.Add(2, "C0002", "Maple Street Bakery", "hello@maplestreet.example");
            table.Rows.Add(3, "C0003", "Orion Tools Ltd", "sales@oriontools.example");
            table.Rows.Add(4, "C0004", "Riverside Dental Clinic", "front@riversidedental.example");
            table.Rows.Add(5, "C0005", "Summit Outdoor Supply", "info@summitoutdoor.example");
            table.Rows.Add(6, "C0006", "Pinecrest Books", "shop@pinecrestbooks.example");
            table.Rows.Add(7, "C0007", "Harlow & Finch Accountants", "office@harlowfinch.example");
            table.Rows.Add(8, "C0008", "Cedar Valley Farm Co-op", "coop@cedarvalley.example");
            return table;
        }
    }
}
