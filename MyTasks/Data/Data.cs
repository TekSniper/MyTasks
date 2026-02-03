using Microsoft.Data.SqlClient;

namespace MyTasks.Data
{
    public class Data
    {
        private string _connectionString { get; set; } = string.Empty;
        IConfigurationRoot root()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            return builder.Build();
        }
        public Data()
        {
            //this._connectionString = root().GetSection("ConnectionStrings").GetSection("furs@").Value!;
            this._connectionString = root().GetSection("ConnectionStrings").GetSection("DefaultConnection").Value!;
        }
        public SqlConnection GetConnection()
        {
            return new SqlConnection(this._connectionString);
        }
    }
}
