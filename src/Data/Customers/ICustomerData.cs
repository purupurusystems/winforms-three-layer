using System.Data;

namespace Purupuru.ThreeLayer.Data.Customers
{
    /// <summary>
    /// What a screen is allowed to ask about customers.
    /// Notice what is NOT here: SqlConnection, SqlDataReader, connection strings, SQL text.
    /// </summary>
    public interface ICustomerData
    {
        /// <summary>
        /// Customers whose name contains <paramref name="text"/> or whose code starts with it.
        /// Empty text returns everyone. Columns: Id, Code, Name, Email.
        /// </summary>
        DataTable Search(string text);
    }
}
