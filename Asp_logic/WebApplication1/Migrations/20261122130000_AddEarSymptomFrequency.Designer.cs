using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WebApplication1.Data;

#nullable disable

namespace WebApplication1.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261122130000_AddEarSymptomFrequency")]
partial class AddEarSymptomFrequency
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        new CurrentModelSnapshot().Build(modelBuilder);
    }

    private sealed class CurrentModelSnapshot : ApplicationDbContextModelSnapshot
    {
        public void Build(ModelBuilder modelBuilder) => BuildModel(modelBuilder);
    }
}
