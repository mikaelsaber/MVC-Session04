using GymManagementSystemGroup03.Repositories.Interfaces;
using GymManagementSystemGroup03.Services.Interfaces;
using GymManagementSystemGroup03.ViewModels;

namespace GymManagementSystemGroup03.Services.Implementation
{
    public class PlanService : IPlanService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IPlanRepository _planRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _memberShipRepository = memberShipRepository;
            _planRepository = planRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();
        }

        public async Task<UpdatePlanViewModel?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
                return null;

            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            var hasCurrentMemberShipsAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (plan is null || (plan.IsActive && hasCurrentMemberShipsAsync))
            {
                return false;
            }

            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(plan, ct) > 0;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            var hasCurrentMemberShipsAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (plan is null || (plan.IsActive && hasCurrentMemberShipsAsync))
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(plan, ct) > 0;
        }
    }
}
