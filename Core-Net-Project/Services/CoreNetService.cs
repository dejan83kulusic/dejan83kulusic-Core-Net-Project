using Core_Net_Project.Model;
using Microsoft.Extensions.Caching.Memory;
using Npgsql;

namespace Core_Net_Project.Services
{
    public class CoreNetService : ICoreNetServices
    {
        private readonly string _connectionString;
        private readonly IMemoryCache _cache;


        public CoreNetService(string connectionString, IMemoryCache cache)
        {
            _connectionString = connectionString;
            _cache = cache;
        }

        public CoreNetService(string? connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<Post?> CreatePostAsync(string title, string body)
        {
            const string sql = @"
        INSERT INTO posts (title, body)
        VALUES (@title, @body)
        RETURNING id, title, body, created_at;
    ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                await using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("body", body);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var post = new Post
                    {
                        Id = reader.GetGuid(0),
                        Title = reader.GetString(1),
                        Body = reader.GetString(2),
                        CreatedAt = reader.GetDateTime(3)
                    };

                    return post;
                }

                return null;
            }
            catch
            {
                throw;
            }
        }



        public async Task<Post?> GetPostByIdAsync(Guid id)
        {
            string cacheKey = $"post:{id}";


            if (_cache.TryGetValue(cacheKey, out Post cachedPost))
            {
                return cachedPost;
            }

           
            const string sql = @"
        SELECT id, title, body, created_at, updated_at, deleted_at
        FROM posts
        WHERE id = @id AND deleted_at IS NULL;
    ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var post = new Post
                {
                    Id = reader.GetGuid(0),
                    Title = reader.GetString(1),
                    Body = reader.GetString(2),
                    CreatedAt = reader.GetDateTime(3),
                    UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    DeletedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                };

                _cache.Set(cacheKey, post, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24) 
                });

                return post;
            }

            return null;
        }


        public async Task<List<Post>> GetPostsAsync(int page = 1, int pageSize = 20, string? title = null, DateTime? from = null, DateTime? to = null)
        {
            var sql = @"
            SELECT id, title, body, created_at, updated_at, deleted_at
            FROM posts
            WHERE deleted_at IS NULL
        ";

            var parameters = new List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(title))
            {
                sql += " AND title ILIKE @title";
                parameters.Add(new NpgsqlParameter("@title", $"%{title}%"));
            }
            if (from.HasValue)
            {
                sql += " AND created_at >= @from";
                parameters.Add(new NpgsqlParameter("@from", from.Value));
            }
            if (to.HasValue)
            {
                sql += " AND created_at <= @to";
                parameters.Add(new NpgsqlParameter("@to", to.Value));
            }

            sql += " ORDER BY created_at DESC LIMIT @limit OFFSET @offset";
            parameters.Add(new NpgsqlParameter("@limit", pageSize));
            parameters.Add(new NpgsqlParameter("@offset", (page - 1) * pageSize));

            var posts = new List<Post>();

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddRange(parameters.ToArray());

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                posts.Add(new Post
                {
                    Id = reader.GetGuid(0),
                    Title = reader.GetString(1),
                    Body = reader.GetString(2),
                    CreatedAt = reader.GetDateTime(3),
                    UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    DeletedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5)
                });
            }

            return posts;
        }


        public async Task<Post?> UpdatePostAsync(Guid id, string title, string body)
        {
            const string sql = @"
        UPDATE posts
        SET title = @title,
            body = @body,
            updated_at = NOW()
        WHERE id = @id AND deleted_at IS NULL
        RETURNING id, title, body, created_at, updated_at;
    ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                await using var cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("body", body);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var post = new Post
                    {
                        Id = reader.GetGuid(0),
                        Title = reader.GetString(1),
                        Body = reader.GetString(2),
                        CreatedAt = reader.GetDateTime(3),
                        UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4)
                    };

                    _cache.Remove($"post:{id}");

                    return post;
                }

                return null;
            }
            catch
            {
                throw;
            }
        }




        public async Task<bool> DeletePostAsync(Guid id)
        {
            const string sql = @"
        UPDATE posts
        SET deleted_at = NOW()
        WHERE id = @id AND deleted_at IS NULL;
    ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await using var cmd = new NpgsqlCommand(sql, connection, transaction);
                cmd.Parameters.AddWithValue("@id", id);

                var rows = await cmd.ExecuteNonQueryAsync();
                if (rows > 0)
                {
                    await transaction.CommitAsync();

                    _cache.Remove($"post:{id}");
                    return true;
                }

                await transaction.RollbackAsync();
                return false;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }

}
    

