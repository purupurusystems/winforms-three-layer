using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

namespace Purupuru.ThreeLayer.Data
{
    /// <summary>
    /// Base class for data modules. A data module is the only place where SQL lives.
    ///
    /// Why a Component?
    ///   A form can own it (components.Add(module)) and dispose it together with the form,
    ///   the same way a Delphi TDataModule is owned by the form that created it.
    ///   It can also be dropped on the designer tray if you prefer that style.
    ///
    /// Connection policy:
    ///   No connection is kept open. Every call opens, runs, closes.
    ///   ADO.NET connection pooling makes this cheap, and it removes a whole class of
    ///   "who forgot to close it" bugs from the screens.
    /// </summary>
    public abstract class DataModuleBase : Component
    {
        private readonly string _connectionString;

        protected DataModuleBase(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("A connection string is required.", "connectionString");
            }

            _connectionString = connectionString;
        }

        /// <summary>Runs a SELECT and returns the rows as a DataTable (ready for grid binding).</summary>
        protected DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();

                var table = new DataTable();
                using (var reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }

                return table;
            }
        }

        /// <summary>Shorthand for a parameter. Null becomes DBNull so callers never think about it.</summary>
        protected static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
    }
}
