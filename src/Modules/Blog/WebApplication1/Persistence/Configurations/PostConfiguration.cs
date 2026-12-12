using Blog.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Api.Persistence.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.ToTable("Posts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Slug)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Summary)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.Content)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.MetaTitle)
                .HasMaxLength(70);

            builder.Property(x => x.MetaDescription)
                .HasMaxLength(170);

            builder.Property(x => x.CoverImageCardKey)
                .HasMaxLength(1000);

            builder.Property(x => x.CoverImageHeroKey)
                .HasMaxLength(1000);

            builder.Property(x => x.CoverImageOriginalKey)
                .HasMaxLength(1000);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.AuthorId)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired(false);

            builder.Property(x => x.PublishedAt)
                .IsRequired(false);

            builder.Property(x => x.IsFeatured)
                .IsRequired();

            builder.Property(x => x.AllowComments)
                .IsRequired();

            builder.HasIndex(x => x.Slug)
                .IsUnique();

            builder.HasMany(x => x.Comments)
                .WithOne(x => x.Post)
                .HasForeignKey(x => x.PostId);

            builder.HasOne(x => x.Category)
                .WithMany(x => x.Posts)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Tags)
                .WithMany(x => x.Posts)
                .UsingEntity(j => j.ToTable("PostTags"));
        }
    }
}