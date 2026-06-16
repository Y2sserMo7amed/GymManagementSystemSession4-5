using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.BLL.ViewModels;

namespace GymManagementSystem.BLL.Services
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan>       _planRepo;
        private readonly IGenericRepository<Membership> _membershipRepo;

        public PlanService(IGenericRepository<Plan> planRepo,
                           IGenericRepository<Membership> membershipRepo)
        {
            _planRepo       = planRepo;
            _membershipRepo = membershipRepo;
        }

        public IEnumerable<PlanViewModel> GetAllPlans()
            => _planRepo.GetAll().Select(p => new PlanViewModel
            {
                Id          = p.Id,
                Name        = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price       = p.Price,
                IsActive    = p.IsActive
            });

        public PlanDetailsViewModel? GetPlanDetails(int id)
        {
            var p = _planRepo.GetById(id);
            if (p is null) return null;
            return new PlanDetailsViewModel
            {
                Id          = p.Id,
                Name        = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price       = p.Price,
                IsActive    = p.IsActive
            };
        }

        public PlanEditViewModel? GetPlanForEdit(int id)
        {
            var p = _planRepo.GetById(id);
            if (p is null) return null;
            return new PlanEditViewModel
            {
                Id          = p.Id,
                Name        = p.Name,
                DurationDays = p.DurationDays,
                Price       = p.Price,
                Description = p.Description
            };
        }

        public bool EditPlan(PlanEditViewModel model)
        {
            var plan = _planRepo.GetById(model.Id);
            if (plan is null) return false;

            plan.DurationDays = model.DurationDays;
            plan.Price        = model.Price;
            plan.Description  = model.Description;

            _planRepo.Update(plan);
            _planRepo.SaveChanges();
            return true;
        }

        public bool ToggleActivation(int id)
        {
            var plan = _planRepo.GetById(id);
            if (plan is null) return false;

            if (plan.IsActive && HasActiveMembers(id))
                return false;

            plan.IsActive = !plan.IsActive;
            _planRepo.Update(plan);
            _planRepo.SaveChanges();
            return true;
        }

        public bool HasActiveMembers(int id)
            => _membershipRepo.GetAll()
                              .Any(m => m.PlanId == id &&
                                        m.EndDate >= DateOnly.FromDateTime(DateTime.Today));
    }
}
