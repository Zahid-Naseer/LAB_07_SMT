using Book_Management_System.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Book_Management_System.Data
{
    public class BookRepository
    {
        private readonly string _connectionString;

        public BookRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is missing.");
        }

        public async Task<List<Book>> GetAllAsync()
        {
            var books = new List<Book>();

            const string sql = """
                SELECT Id, title, author, [description],
                       publisher, [status], category
                FROM dbo.books
                ORDER BY Id DESC;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                books.Add(MapBook(reader));
            }

            return books;
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            const string sql = """
                SELECT Id, title, author, [description],
                       publisher, [status], category
                FROM dbo.books
                WHERE Id = @Id;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapBook(reader);
            }

            return null;
        }

        public async Task<int> CreateAsync(Book book)
        {
            const string sql = """
                INSERT INTO dbo.books
                    (title, author, [description],
                     publisher, [status], category)
                OUTPUT INSERTED.Id
                VALUES
                    (@Title, @Author, @Description,
                     @Publisher, @Status, @Category);
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            AddBookParameters(command, book);

            await connection.OpenAsync();

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            const string sql = """
                UPDATE dbo.books
                SET title = @Title,
                    author = @Author,
                    [description] = @Description,
                    publisher = @Publisher,
                    [status] = @Status,
                    category = @Category
                WHERE Id = @Id;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            AddBookParameters(command, book);

            command.Parameters.Add("@Id", SqlDbType.Int).Value =
                book.Id;

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                DELETE FROM dbo.books
                WHERE Id = @Id;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }

        private static Book MapBook(SqlDataReader reader)
        {
            return new Book
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = GetStringOrEmpty(reader, "title"),
                Author = GetStringOrEmpty(reader, "author"),
                Description = GetStringOrEmpty(reader, "description"),
                Publisher = GetStringOrEmpty(reader, "publisher"),
                Status = GetStringOrEmpty(reader, "status"),
                Category = GetStringOrEmpty(reader, "category")
            };
        }

        private static string GetStringOrEmpty(
            SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal)
                ? string.Empty
                : reader.GetString(ordinal);
        }

        private static void AddBookParameters(
            SqlCommand command, Book book)
        {
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 50)
                .Value = book.Title;

            command.Parameters.Add("@Author", SqlDbType.NVarChar, 50)
                .Value = book.Author;

            command.Parameters.Add("@Description", SqlDbType.NVarChar, 50)
                .Value = book.Description;

            command.Parameters.Add("@Publisher", SqlDbType.NVarChar, 50)
                .Value = book.Publisher;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 50)
                .Value = book.Status;

            command.Parameters.Add("@Category", SqlDbType.NVarChar, 50)
                .Value = book.Category;
        }
    }
}
