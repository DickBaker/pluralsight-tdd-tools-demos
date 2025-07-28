namespace CommentApi.Services;

public interface IBlogPostService
{
    Task<CommentPermissionResult> CheckCommentPermission(int postId);
}

public enum CommentPermissionResult
{
    Allowed,
    PostNotFound,
    CommentsDisabled
}