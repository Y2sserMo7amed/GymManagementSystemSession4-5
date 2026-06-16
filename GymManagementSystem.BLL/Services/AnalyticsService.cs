using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.BLL.ViewModels;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member>     _memberRepo;
        private readonly IGenericRepository<Trainer>    _trainerRepo;
        private readonly IGenericRepository<Session>    _sessionRepo;
        private readonly IGenericRepository<Plan>       _planRepo;
        private readonly IGenericRepository<Membership> _membershipRepo;
        private readonly IGenericRepository<Category>   _categoryRepo;

        public AnalyticsService(
            IGenericRepository<Member>     memberRepo,
            IGenericRepository<Trainer>    trainerRepo,
            IGenericRepository<Session>    sessionRepo,
            IGenericRepository<Plan>       planRepo,
            IGenericRepository<Membership> membershipRepo,
            IGenericRepository<Category>   categoryRepo)
        {
            _memberRepo     = memberRepo;
            _trainerRepo    = trainerRepo;
            _sessionRepo    = sessionRepo;
            _planRepo       = planRepo;
            _membershipRepo = membershipRepo;
            _categoryRepo   = categoryRepo;
        }

        public AnalyticsViewModel GetAnalytics()
        {
            var allMembers     = _memberRepo.GetAll().ToList();
            var allTrainers    = _trainerRepo.GetAll().ToList();
            var allSessions    = _sessionRepo.GetAll().ToList();
            var allPlans       = _planRepo.GetAll().ToList();
            var allMemberships = _membershipRepo.GetAll().ToList();
            var allCategories  = _categoryRepo.GetAll().ToList();

            int totalMembers   = allMembers.Count;
            int totalTrainers  = allTrainers.Count;
            int totalSessions  = allSessions.Count;
            int activePlans    = allPlans.Count(p => p.IsActive);

            int maleCount   = allMembers.Count(m => m.Gender == "Male");
            int femaleCount = allMembers.Count(m => m.Gender == "Female");

            var sessionsByCategory = allCategories
                .Select(cat => new CategorySessionCount
                {
                    CategoryName = cat.Name,
                    Count        = allSessions.Count(s => s.CategoryId == cat.Id)
                })
                .ToList();

            var planPopularity = allPlans
                .Select(plan => new PlanMembershipCount
                {
                    PlanName    = plan.Name,
                    MemberCount = allMemberships.Count(ms => ms.PlanId == plan.Id)
                })
                .OrderByDescending(x => x.MemberCount)
                .ToList();

            var recentMembers = allMembers
                .TakeLast(5)
                .Select(m => new MemberViewModel
                {
                    Id     = m.Id,
                    Name   = m.Name,
                    Email  = m.Email,
                    Phone  = m.Phone,
                    Gender = m.Gender,
                    Photo  = m.Photo
                })
                .ToList();

            return new AnalyticsViewModel
            {
                TotalMembers      = totalMembers,
                TotalTrainers     = totalTrainers,
                TotalSessions     = totalSessions,
                ActivePlans       = activePlans,
                MaleMembersCount  = maleCount,
                FemaleMembersCount= femaleCount,
                SessionsByCategory= sessionsByCategory,
                PlanPopularity    = planPopularity,
                RecentMembers     = recentMembers
            };
        }
    }
}
