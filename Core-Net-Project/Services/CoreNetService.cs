using Core_Net_Project.Model;
using Microsoft.Extensions.Caching.Memory;
using Npgsql;

namespace Core_Net_Project.Services
{
    public class CoreNetService : ICoreNetServices
    {
        private readonly string _connectionString;
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _cacheDuration = TimeSpan.FromHours(24);
<<<<<<< HEAD

        // Čuvamo sve keširane liste postova
=======
>>>>>>> a5c34d7 (my pull reustInitial commit - Core Net Project)
        private readonly HashSet<string> _postsCacheKeys = new();

        public CoreNetService(string connectionString, IMemoryCache cache)
        {
            _connectionString = connectionString;
            _cache = cache;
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
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await using var cmd = new NpgsqlCommand(sql, connection, transaction);
                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("body", body);

                Post post;
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (!await reader.ReadAsync())
                    {
                        await transaction.RollbackAsync();
                        return null;
                    }

                    post = new Post
                    {
                        Id = reader.GetGuid(0),
                        Title = reader.GetString(1),
                        Body = reader.GetString(2),
                        CreatedAt = reader.GetDateTime(3)
                    };
                }

                await transaction.CommitAsync();
                InvalidateCache(post.Id);
                return post;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Post?> GetPostByIdAsync(Guid id)
        {
            string cacheKey = $"post:{id}";
            if (_cache.TryGetValue(cacheKey, out Post cachedPost)) return cachedPost;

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

                _cache.Set(cacheKey, post, _cacheDuration);
                return post;
            }

            return null;
        }

        public async Task<List<Post>> GetPostsAsync(int page = 1, int pageSize = 20, string? title = null, DateTime? from = null, DateTime? to = null)
        {
            var cacheKey = $"posts:page{page}:size{pageSize}";
            if (_cache.TryGetValue(cacheKey, out List<Post> cachedPosts)) return cachedPosts;

            try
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

                _cache.Set(cacheKey, posts, _cacheDuration);
                _postsCacheKeys.Add(cacheKey);

                return posts;
            }
            catch
            {
                throw;
            }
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
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await using var cmd = new NpgsqlCommand(sql, connection, transaction);
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("title", title);
                cmd.Parameters.AddWithValue("body", body);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync())
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                var post = new Post
                {
                    Id = reader.GetGuid(0),
                    Title = reader.GetString(1),
                    Body = reader.GetString(2),
                    CreatedAt = reader.GetDateTime(3),
                    UpdatedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4)
                };

                await transaction.CommitAsync();

<<<<<<< HEAD
                // Briše keš
=======
>>>>>>> a5c34d7 (my pull reustInitial commit - Core Net Project)
                InvalidateCache(id);

                return post;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
<<<<<<< HEAD


=======
>>>>>>> a5c34d7 (my pull reustInitial commit - Core Net Project)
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

                var affectedRows = await cmd.ExecuteNonQueryAsync();
                if (affectedRows > 0)
                {
                    await transaction.CommitAsync();
                    InvalidateCache(id);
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

    

         public void InvalidateCache(Guid postId)
        {
<<<<<<< HEAD
            // Briše pojedinačni post
            _cache.Remove($"post:{postId}");

            // Briše sve keširane liste postova
=======
            _cache.Remove($"post:{postId}");

>>>>>>> a5c34d7 (my pull reustInitial commit - Core Net Project)
            foreach (var key in _postsCacheKeys)
            {
                _cache.Remove(key);
            }
            _postsCacheKeys.Clear();
        }
    }
}
