using Microsoft.EntityFrameworkCore;
using List;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

    public DbSet<User> Users {get;set;}
    public DbSet<Post> Posts {get;set;}
    public DbSet<CommentPost> Comments { get; set; }
    public DbSet<PostLike> Likes{get;set;}
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PostLike>()
            .HasKey(pl=>new{pl.PostID,pl.username});
    }
}