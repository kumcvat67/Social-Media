using System.Text.Json.Serialization;
using List;
public static class PostEndPoint
{
    public static void Post(this WebApplication app)
    {
        var group = app.MapGroup("api/post");

        group.MapGet("get", () =>
        {
            List<Post> AllPosts = DataBase.Posts;
            if (AllPosts == null) { return Results.BadRequest(); }
            return Results.Ok(AllPosts);
        });
        group.MapGet("comments/{postId}", (string postId) =>
        {
            List<CommentPost> Allpost = DataBase.Comments.Where(c=>c.ParentPostId==postId).ToList();
            return Results.Ok(Allpost);
        });

        var privateGroup = group.MapGroup("").AddEndpointFilter(async (context, next) =>
        {
            string? authHeader = context.HttpContext.Request.Headers.Authorization;
            if (string.IsNullOrWhiteSpace(authHeader))
            {
                return Results.Unauthorized();
            }
            string? user = tokenBase.checkToken(authHeader);
            if (user == null)
            {
                return Results.Unauthorized();
            }
            context.HttpContext.Items["user"]=user;
            return await next(context);
        });

        privateGroup.MapPost("make", (PostReq req, HttpContext http) =>
        {
            string user=(string)http.Items["user"]!;
            if (string.IsNullOrWhiteSpace(req.text))
            {
                return Results.BadRequest(new{error="Empty post"});
            }
            DataBase.Posts.Add(new Post(user, req.text));
            return Results.Ok();
        });
        
        privateGroup.MapPost("like/{id}", (string id, HttpContext http) =>
        {
            string user=(string)http.Items["user"]!;
            var post = DataBase.Posts.FirstOrDefault(p=>p.PostID==id);
            if (post==null){return Results.NotFound();}
            bool isLiked = post.setLike(user);
            return Results.Ok(new{like=isLiked, likes=post.likes});
        });
        privateGroup.MapDelete("delete/{id}", (string id, HttpContext http) =>
        {
            string user=(string)http.Items["user"]!;

            var post = DataBase.Posts.FirstOrDefault(p => p.PostID == id);
            if (post != null)
            {
                if (post.username != user) { return Results.Forbid(); }

                DataBase.Posts.Remove(post);
                DataBase.Comments.RemoveAll(c => c.ParentPostId == id); 
                return Results.Ok(new { deleted = "post" });
            }

            var comment = DataBase.Comments.FirstOrDefault(c => c.PostID == id);
            if (comment != null)
            {
                if (comment.username != user) { return Results.Forbid(); }

                DataBase.Comments.Remove(comment);
                return Results.Ok(new { deleted = "comment" });
            }

            return Results.NotFound();
        });
        privateGroup.MapPost("comment/{postId}", (string postId, PostReq req, HttpContext http) =>
        {
            string user=(string)http.Items["user"]!;

            var mother_post = DataBase.Posts.FirstOrDefault(p=>p.PostID==postId);
            if (mother_post==null){return Results.NotFound();}
            if (string.IsNullOrWhiteSpace(req.text))
            {
                return Results.BadRequest(new{error="Empty post"});
            }
            DataBase.Comments.Add(new CommentPost(user,mother_post.PostID, req.text));
            return Results.Ok();
        });
        
    }
}

public record PostReq(string text);