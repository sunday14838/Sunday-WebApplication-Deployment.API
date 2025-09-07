using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplication1.Data;
using WebApplication1.Models.Domain;
using WebApplication1.Models.DTO;

namespace WebApplication1.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly WalkDbContext dbContext;

        public SQLWalkRepository(WalkDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> DeleteAsync(Guid id)
        {
            var existingData = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (existingData==null)
            {
                return null;
            }
            dbContext.Walks.Remove(existingData);
            await dbContext.SaveChangesAsync();
            return existingData;


        }

        public async Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterQuery = null, string? sortBy = null, bool isAscending = true, int pageNumber = 1, int pageSize = 5)
        {
            var walks= dbContext.Walks.Include("Difficulty").Include("Region").AsQueryable();

            //filtering
            if (string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false )
            {
                if (filterOn.Equals("Name",StringComparison.OrdinalIgnoreCase) )
                {
                    walks= walks.Where(x => x.Name.Contains(filterQuery));   
                }
            }

            // Sorting
            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.Name) : walks.OrderByDescending(x => x.Name);
                }
            }

            // Pagination

            var result = (pageNumber - 1) * pageSize;

            var getAll = await walks.Skip(result).Take(pageSize).ToListAsync();
            return getAll;
        }

        public async Task<Walk?> GetByIdAsync(Guid id)
        {
           var existingData = await dbContext.Walks.FirstOrDefaultAsync(x=>x.Id==id);
            return existingData;
        }

        public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
        {
            var existingData = await dbContext.Walks.FirstOrDefaultAsync(x=>x.Id== id);
            if (existingData==null)
            {
                return null;
            }
            existingData.LengthInKm = walk.LengthInKm;
            existingData.DifficultyId = walk.DifficultyId;
            existingData.Name = walk.Name;
            existingData.WalkImageUrl = walk.WalkImageUrl;
            existingData.RegionId = walk.RegionId;
            existingData.Description = walk.Description;

            await dbContext.SaveChangesAsync();
            return existingData;
        }
    }
}
