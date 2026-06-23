using Dapper;
using Npgsql;
using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Student> GetAll()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            string query = @"SELECT ""Id"", ""Name"", ""Department"", ""Age"" 
                             FROM ""Students"" 
                             ORDER BY ""Id""";
            return connection.Query<Student>(query).ToList();
        }

        public Student GetById(int id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            string query = @"SELECT ""Id"", ""Name"", ""Department"", ""Age"" 
                             FROM ""Students"" 
                             WHERE ""Id"" = @Id";
            return connection.QueryFirstOrDefault<Student>(query, new { Id = id });
        }

        public void Add(Student student)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            string query = @"INSERT INTO ""Students"" (""Name"", ""Department"", ""Age"")
                             VALUES (@Name, @Department, @Age)";
            connection.Execute(query, student);
        }

        public void Update(Student student)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            string query = @"UPDATE ""Students""
                             SET ""Name"" = @Name,
                                 ""Department"" = @Department,
                                 ""Age"" = @Age
                             WHERE ""Id"" = @Id";
            connection.Execute(query, student);
        }

        public void Delete(int id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            string query = @"DELETE FROM ""Students""
                             WHERE ""Id"" = @Id";
            connection.Execute(query, new { Id = id });
        }
    }
}
