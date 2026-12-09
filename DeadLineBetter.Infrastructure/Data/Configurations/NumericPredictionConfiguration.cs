using DeadLineBetter.Domain.Entities.Predictions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class NumericPredictionConfiguration : IEntityTypeConfiguration<NumericPrediction>
  {
    public void Configure(EntityTypeBuilder<NumericPrediction> builder)
    {
      builder.Property(prediction => prediction.Value).HasColumnType("numeric");
    }
  }
}
