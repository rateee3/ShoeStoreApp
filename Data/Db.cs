using System.Configuration;
using Npgsql;

namespace ShoeStoreApp.Data
{
    public static class Db
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["ShoeStore"].ConnectionString;

        public static NpgsqlConnection Open()
        {
            var c = new NpgsqlConnection(ConnectionString);
            c.Open();
            return c;
        }
    }
}