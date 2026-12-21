using GymManagementSystemGroup03.Entities;

namespace GymManagementSystemGroup03.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
