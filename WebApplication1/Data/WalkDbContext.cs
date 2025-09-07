using Microsoft.EntityFrameworkCore;
using System.Data;
using WebApplication1.Models.Domain;

namespace WebApplication1.Data
{
    public class WalkDbContext: DbContext
    {
        public WalkDbContext(DbContextOptions<WalkDbContext> dbContextOptions): base(dbContextOptions) 
        {
        
        
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id = Guid.Parse("1901dd0c-0944-4401-9c7e-0b84737055de"),
                    Name = "Easy"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("4fb90402-6fb9-4cde-96e4-35cd655f72ad"),
                    Name = "Medium"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("3098d571-6317-49f9-81e6-932eebaa85f6"),
                    Name = "Hard"
                }
            };

            modelBuilder.Entity<Difficulty>().HasData(difficulties);



            var regions = new List<Region>()
            {
                new Region()
                {
                    Id = Guid.Parse("f30c6ec0-4141-45c2-b137-a746327ae8cb"),
                    Name = "Osun",
                    Code = "OS",
                    RegionImageUrl = "Osun.png"
                },
                 new Region()
                {
                    Id = Guid.Parse("943aea72-187f-4cad-8a74-2910cba6bb42"),
                    Name = "Oyo",
                    Code = "IB",
                    RegionImageUrl = "Oyo.png"
                },
                  new Region()
                {
                    Id = Guid.Parse("a8a648d1-1ddf-4bf4-9594-77b2a08cd291"),
                    Name = "Lagos",
                    Code = "LAG",
                    RegionImageUrl = "Lagos.png"
                },
                   new Region()
                {
                    Id = Guid.Parse("74609865-2777-49dc-93bd-19ec8c8d9a79"),
                    Name = "Ogun",
                    Code = "OG",
                    RegionImageUrl = "Ogun.png"
                }
            };

            modelBuilder.Entity<Region>().HasData(regions);
        }


    }
}
