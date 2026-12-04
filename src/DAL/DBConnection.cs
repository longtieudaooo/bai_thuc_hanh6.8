using System;
using System.Configuration;
using System.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public static class DBConnection
    {
        private const string DefaultConnectionString =
            @"Data Source=ADMIN-PC\KTEAM;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;";

        public static string GetConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["BilliardsDB"];
            if (settings != null && !string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                return settings.ConnectionString;
            }
            return DefaultConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }
    }
}
