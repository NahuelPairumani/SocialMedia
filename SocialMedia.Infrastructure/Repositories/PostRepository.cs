using Microsoft.EntityFrameworkCore;
using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Enum;
using SocialMedia.Core.Interfaces;
using SocialMedia.Infrastructure.Data;
using SocialMedia.Infrastructure.Queries;

namespace SocialMedia.Infrastructure.Repositories
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        private readonly IDapperContext _dapper;
        //private readonly SocialMediaContext _context;
        public PostRepository(SocialMediaContext context, IDapperContext dapper) : base(context)
        {
            _dapper = dapper;
            //_context = context;
        }

        public async Task<IEnumerable<Post>> GetAllPostByUserAsync(int idUser)
        {
            var posts = await _entities.Where(x => x.UserId == idUser).ToListAsync();
            return posts;
        }


        public async Task<IEnumerable<Post>> GetAllPostDapperAsync(int limit = 10)
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.PostQuerySqlServer,
                    DatabaseProvider.MySql => PostQueries.PostQueryMySQl,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<Post>(sql, new { Limit = limit });
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<PostComentariosUsersResponse>> GetPostCommentUserAsync()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.MySql => PostQueries.PostsWithCommentsActiveUsersSqlServer,
                    DatabaseProvider.SqlServer => PostQueries.PostsWithCommentsActiveUsersMySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<PostComentariosUsersResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        public async Task<IEnumerable<UserResponse>> GetPostsCommentSameUser()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.PostsWithOwnCommentsSqlServer,
                    DatabaseProvider.MySql => PostQueries.PostsWithOwnCommentsMySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<UserResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        //public async Task<Post> GetPostAsync(int id)
        //{
        //    var post = await _context.Posts.FirstOrDefaultAsync(
        //        x => x.Id == id);
        //    return post;
        //}

        //public async Task InsertPostAsync(Post post)
        //{
        //    _context.Posts.Add(post);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task UpdatePostAsync(Post post)
        //{
        //    _context.Posts.Update(post);
        //    await _context.SaveChangesAsync();
        //}

        //public async Task DeletePostAsync(Post post)
        //{
        //    _context.Posts.Remove(post);
        //    await _context.SaveChangesAsync();
        //}


        // 5 ejercicios a eleccion:
        // ejercicio 1
        public async Task<IEnumerable<UserResponse>> GetUsersNeverCommentedAsync()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.MySql => PostQueries.UsersNeverCommentedSqlServer,
                    DatabaseProvider.SqlServer => PostQueries.UsersNeverCommentedMySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<UserResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }

        // ejercicio 2
        public async Task<IEnumerable<CommentUserAgeResponse>> GetComments3MonthsOlder25Async()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.Comments3MonthsOlder25SqlServer,
                    DatabaseProvider.MySql => PostQueries.Comments3MonthsOlder25MySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<CommentUserAgeResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        // ejercicio 3
        public async Task<IEnumerable<PostWithoutCommentsResponse>> GetPostsWithoutCommentsActiveUsersAsync()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.PostsWithoutCommentsActiveUsersSqlServer,
                    DatabaseProvider.MySql => PostQueries.PostsWithoutCommentsActiveUsersMySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<PostWithoutCommentsResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        // ejercicio 4
        public async Task<IEnumerable<PostUnderageCommentsResponse>> GetPostsWithUnderageCommentsAsync()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.PostsWithUnderageCommentsSqlServer,
                    DatabaseProvider.MySql => PostQueries.PostsWithUnderageCommentsMySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<PostUnderageCommentsResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        // ejercicio 5
        public async Task<IEnumerable<UserDifferentPostsResponse>> GetUsersCommentedDifferentPostsAsync()
        {
            try
            {
                var sql = _dapper.Provider switch
                {
                    DatabaseProvider.SqlServer => PostQueries.UsersCommentedDifferentPostsSqlServer,
                    DatabaseProvider.MySql => PostQueries.UsersCommentedDifferentPostsMySql,
                    _ => throw new NotSupportedException("Provider no soportado")
                };

                return await _dapper.QueryAsync<UserDifferentPostsResponse>(sql);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}
