using SocialMedia.Core.CustomEntities;
using SocialMedia.Core.Entities;
using SocialMedia.Core.QueryFilters;

namespace SocialMedia.Core.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllPostAsync(PostQueryFilter postQueryFilter);
        Task<IEnumerable<Post>> GetAllPostDapperAsync();
        Task<IEnumerable<PostComentariosUsersResponse>> GetPostCommentUserAsync();
        Task<IEnumerable<UserResponse>> GetPostsCommentSameUser();
        // -------------------------------
        // 5 ejercicios a eleccion:
        Task<IEnumerable<UserResponse>> GetUsersNeverCommentedAsync();
        Task<IEnumerable<CommentUserAgeResponse>> GetComments3MonthsOlder25Async();
        Task<IEnumerable<PostWithoutCommentsResponse>> GetPostsWithoutCommentsActiveUsersAsync();
        Task<IEnumerable<PostUnderageCommentsResponse>> GetPostsWithUnderageCommentsAsync();
        Task<IEnumerable<UserDifferentPostsResponse>> GetUsersCommentedDifferentPostsAsync();
        // -------------------------------
        Task<Post> GetPostAsync(int id);
        Task InsertPostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(int id);
    }
}
