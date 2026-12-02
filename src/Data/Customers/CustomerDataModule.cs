using System.Data;

namespace Purupuru.ThreeLayer.Data.Customers
{
    /// <summary>
    /// SQL Server implementation. Every piece of SQL about customers is in this file.
    /// If a column changes, this is the one file you open.
    /// </summary>
    public sealed class CustomerDataModule : DataModuleBase, ICustomerData
    {
        public CustomerDataModule(string connectionString)
            : base(connectionString)
        {
        }

        public DataTable Search(string text)
        {
            const string sql = @"
SELECT  Id, Code, Name, Email
FROM    dbo.Customers
WHERE   @text = ''
    OR  Name LIKE '%' + @text + '%'
    OR  Code LIKE @text + '%'
ORDER BY Name;";

            return Query(sql, P("@text", (text ?? "").Trim()));
        }
    }
}
