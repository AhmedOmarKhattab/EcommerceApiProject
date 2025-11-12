using GraduationProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GraduationProject.DataAccess.ModelConfigrations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasOne(c => c.Category).WithMany(c => c.Products)
                .HasForeignKey(c => c.CategoryId);
            builder.Property(c => c.Name).IsRequired(true);
        }
    }
}
