using GymManagementSystemGroup03.Entities;
using GymManagementSystemGroup03.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemGroup03.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
