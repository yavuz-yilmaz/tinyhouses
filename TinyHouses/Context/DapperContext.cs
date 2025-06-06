using System.Data.SqlClient;

namespace TinyHouses.Context;

public class DapperContext
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public DapperContext(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("DefaultConnection") ?? 
                            "Server=localhost;Database=TinyHouseDb;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public SqlConnection CreateConnection() => new SqlConnection(_connectionString);
}