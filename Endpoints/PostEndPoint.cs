using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

using List;
public static class PostEndPoint
{
    public static void Post(this WebApplication app)
    {
        var group = app.MapGroup("api/post");

        group.MapGet("get", async (AppDbContext db) =>
        {
            List<Post> AllPosts = await db.Posts.ToListAsync();
            if (AllPosts == null) { return Results.BadRequest(); }
            return Results.Ok(AllPosts);
        });
        group.MapGet("comments/{postId}", async (string postId, AppDbContext db) =>
        {
            List<CommentPost> Allpost = await db.Comments.Where(c=>c.ParentPostId==postId).ToListAsync();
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

        privateGroup.MapPost("make", async (PostReq req, HttpContext http, AppDbContext db) =>
        {
            string user=(string)http.Items["user"]!;
            if (string.IsNullOrWhiteSpace(req.text))
            {
                return Results.BadRequest(new{error="Empty post"});
            }
            db.Posts.Add(new Post(user, req.text));
            await db.SaveChangesAsync();
            return Results.Ok();
        });
        
        privateGroup.MapPost("like/{id}", async (string id, HttpContext http, AppDbContext db) =>
        {
            string user=(string)http.Items["user"]!;
            var post = await db.Posts.FirstOrDefaultAsync(p=>p.PostID==id);
            if (post==null){return Results.NotFound();}
            bool isLiked = post.setLike(user);
            await db.SaveChangesAsync();
            return Results.Ok(new{like=isLiked, likes=post.likes});
        });
        privateGroup.MapDelete("delete/{id}", async (string id, HttpContext http, AppDbContext db) =>
        {
            string user=(string)http.Items["user"]!;

            var post = await db.Posts.FirstOrDefaultAsync(p => p.PostID == id);
            if (post != null)
            {
                if (post.username != user) { return Results.Forbid(); }
                
                var postComments = await db.Comments.Where(c=>c.ParentPostId==id).ToListAsync();
                db.Comments.RemoveRange(postComments);
                db.Posts.Remove(post);
                await db.SaveChangesAsync();
                return Results.Ok(new { deleted = "post" });
            }

            var comment = await db.Comments.FirstOrDefaultAsync(c => c.PostID == id);
            if (comment != null)
            {
                if (comment.username != user) { return Results.Forbid(); }

                db.Comments.Remove(comment);
                await db.SaveChangesAsync();
                return Results.Ok(new { deleted = "comment" });
            }

            return Results.NotFound();
        });
        privateGroup.MapPost("comment/{postId}", async (string postId, PostReq req, HttpContext http, AppDbContext db) =>
        {
            string user=(string)http.Items["user"]!;

            var mother_post = await db.Posts.FirstOrDefaultAsync(p=>p.PostID==postId);
            if (mother_post==null){return Results.NotFound();}
            if (string.IsNullOrWhiteSpace(req.text))
            {
                return Results.BadRequest(new{error="Empty post"});
            }
            db.Comments.Add(new CommentPost(user,mother_post.PostID, req.text));
            await db.SaveChangesAsync();
            return Results.Ok();
        });
        
    }
}

public record PostReq(string text);