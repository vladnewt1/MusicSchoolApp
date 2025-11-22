using Microsoft.Data.SqlClient;

public class Database
{
    private readonly string _connectionString = "Server=localhost\\SQLEXPRESS;Database=MusicSchoolDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}