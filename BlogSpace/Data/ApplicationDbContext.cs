using BlogSpace.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogSpace.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<PostLike> PostLikes => Set<PostLike>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<PostTag> PostTags => Set<PostTag>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<PostLike>()
            .HasIndex(x => new { x.PostId, x.UserId }).IsUnique();

        builder.Entity<PostTag>()
            .HasKey(x => new { x.PostId, x.TagId });

        builder.Entity<PostTag>()
            .HasOne(x => x.Post).WithMany(x => x.PostTags).HasForeignKey(x => x.PostId);

        builder.Entity<PostTag>()
            .HasOne(x => x.Tag).WithMany(x => x.PostTags).HasForeignKey(x => x.TagId);

        builder.Entity<Post>()
            .HasOne(x => x.Author).WithMany(x => x.Posts)
            .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Comment>()
            .HasOne(x => x.Author).WithMany(x => x.Comments)
            .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Notification>()
            .HasOne(x => x.Recipient).WithMany()
            .HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
    }
}
