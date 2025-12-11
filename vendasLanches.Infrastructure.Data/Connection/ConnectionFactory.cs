using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace vendasLanches.Infrastructure.Data.Connection
{
    public class ConnectionFactory(IConfiguration configuration)
    {
        private readonly IConfiguration _configuration = configuration;

        public IDbConnection CreateConnection()
        {
            string conn = _configuration.GetConnectionString("DefaultConnection") ?? "";
            return new SqlConnection(conn);
        }
    }
}