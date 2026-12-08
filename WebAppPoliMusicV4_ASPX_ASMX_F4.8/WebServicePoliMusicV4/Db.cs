using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services.Protocols;

namespace WebServicePoliMusicV4
{
    internal static class Db
    {
        private const string ConnectionName = "BDD_PoliMusicConnectionString";

        private static SqlConnection OpenConnection()
        {
            string connectionString = ConfigurationManager.AppSettings[ConnectionName]
                ?? ConfigurationManager.ConnectionStrings[ConnectionName].ConnectionString;
            return new SqlConnection(connectionString);
        }

        internal static List<T> Read<T>(string sql, Func<SqlDataReader, T> map)
        {
            var rows = new List<T>();
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        rows.Add(map(reader));
                }
            }

            return rows;
        }

        internal static DataSet ReadDataSet(string sql, string tableName)
        {
            var dataSet = new DataSet();
            using (var connection = OpenConnection())
            using (var adapter = new SqlDataAdapter(sql, connection))
                adapter.Fill(dataSet, tableName);
            return dataSet;
        }

        internal static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery();
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    throw new SoapException(
                        "La operación no es válida por una relación con otro registro.",
                        SoapException.ClientFaultCode);
                }
            }
        }

        internal static SqlParameter Text(string name, string value, int length, bool required = false)
        {
            if ((required && string.IsNullOrWhiteSpace(value)) || (value != null && value.Length > length))
                throw new SoapException("Valor no válido para " + name.TrimStart('@') + ".", SoapException.ClientFaultCode);

            return new SqlParameter(name, SqlDbType.VarChar, length) { Value = (object)value ?? DBNull.Value };
        }

        internal static SqlParameter Integer(string name, int? value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = (object)value ?? DBNull.Value };
        }

        internal static SqlParameter Date(string name, DateTime? value)
        {
            if (value.HasValue && (value.Value < System.Data.SqlTypes.SqlDateTime.MinValue.Value
                || value.Value > System.Data.SqlTypes.SqlDateTime.MaxValue.Value))
                throw new SoapException("Fecha fuera del intervalo admitido por SQL Server.", SoapException.ClientFaultCode);

            return new SqlParameter(name, SqlDbType.DateTime) { Value = (object)value ?? DBNull.Value };
        }

        internal static T? Nullable<T>(SqlDataReader reader, int index) where T : struct
        {
            return reader.IsDBNull(index) ? (T?)null : reader.GetFieldValue<T>(index);
        }

        internal static string OptionalText(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }
    }
}
