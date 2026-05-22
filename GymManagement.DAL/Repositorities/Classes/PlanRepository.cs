using GymManagement.DAL.Repositorities.Interfaces;
using GymMangement.DbContexts;
using GymMangement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositorities.Classes
{
    public class PlanRepository : IplaneRepository
    {
        private readonly GymDbContext dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
           this.dbContext = dbContext;
        }
        public async Task<int> AddAsync(Plan plan, CancellationToken ct = default)
        {
            dbContext.plans.Add(plan);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Plan plan, CancellationToken ct = default)
        {
            dbContext.plans.Remove(plan);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Plan> Query = tracking ? dbContext.plans : dbContext.plans.AsNoTracking();
            return await Query.ToListAsync(ct);
        }

        public async Task<Plan?> GetbyIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            dbContext.plans.Update(plan);
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}
