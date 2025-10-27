using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;

namespace SocialMedia.Core.Interfaces
{
    public interface IPostRepository : IBaseRepository<Post>
    {
        Task<IEnumerable<Post>> GetAllPostByUserAsync(int idUser);
        Task<IEnumerable<Post>> GetAllPostDapperAsync(int limit = 10);
        Task<IEnumerable<PostComentariosUsersResponse>> GetPostCommentUserAsync();
        Task<IEnumerable<UserResponse>> GetPostsCommentSameUser();
        // 5 ejercicios a eleccion:
        Task<IEnumerable<UserResponse>> GetUsersNeverCommentedAsync();
        Task<IEnumerable<CommentUserAgeResponse>> GetComments3MonthsOlder25Async();
        Task<IEnumerable<PostWithoutCommentsResponse>> GetPostsWithoutCommentsActiveUsersAsync();
        Task<IEnumerable<PostUnderageCommentsResponse>> GetPostsWithUnderageCommentsAsync();
        Task<IEnumerable<UserDifferentPostsResponse>> GetUsersCommentedDifferentPostsAsync();

    }
}