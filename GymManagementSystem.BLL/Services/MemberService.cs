using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.BLL.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member>     _memberRepo;
        private readonly IGenericRepository<Membership> _membershipRepo;
        private readonly IGenericRepository<HealthRecord> _healthRepo;
        private readonly IWebHostEnvironment _env;

        public MemberService(IGenericRepository<Member> memberRepo,
                             IGenericRepository<Membership> membershipRepo,
                             IGenericRepository<HealthRecord> healthRepo,
                             IWebHostEnvironment env)
        {
            _memberRepo     = memberRepo;
            _membershipRepo = membershipRepo;
            _healthRepo     = healthRepo;
            _env            = env;
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
            => _memberRepo.GetAll().Select(m => new MemberViewModel
            {
                Id    = m.Id,
                Name  = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender,
                Photo = m.Photo
            });

        public MemberViewModel? GetMemberDetails(int id)
        {
            var m = _memberRepo.GetById(id);
            if (m is null) return null;

            var ms = _membershipRepo.GetAll()
                                    .Where(x => x.MemberId == id)
                                    .OrderByDescending(x => x.EndDate)
                                    .FirstOrDefault();

            return new MemberViewModel
            {
                Id                  = m.Id,
                Name                = m.Name,
                Email               = m.Email,
                Phone               = m.Phone,
                Gender              = m.Gender,
                DateOfBirth         = m.DateOfBirth,
                Photo               = m.Photo,
                BuildingNumber      = m.BuildingNumber,
                Street              = m.Street,
                City                = m.City,
                MembershipStartDate = ms?.StartDate,
                MembershipEndDate   = ms?.EndDate
            };
        }

        public bool CreateMember(CreateMemberViewModel model)
        {
            var member = new Member
            {
                Name           = model.Name,
                Email          = model.Email,
                Phone          = model.Phone,
                Gender         = model.Gender,
                DateOfBirth    = model.DateOfBirth,
                BuildingNumber = model.BuildingNumber,
                Street         = model.Street,
                City           = model.City,
                Photo          = SavePhoto(model.Photo)
            };

            _memberRepo.Add(member);
            _memberRepo.SaveChanges();

            if (model.Height.HasValue || model.Weight.HasValue || model.BloodType != null)
            {
                var hr = new HealthRecord
                {
                    MemberId  = member.Id,
                    Height    = model.Height,
                    Weight    = model.Weight,
                    BloodType = model.BloodType,
                    Note      = model.Note
                };
                _healthRepo.Add(hr);
                _healthRepo.SaveChanges();
            }

            return true;
        }

        public EditMemberViewModel? GetMemberForEdit(int id)
        {
            var m = _memberRepo.GetById(id);
            if (m is null) return null;
            return new EditMemberViewModel
            {
                Id             = m.Id,
                Name           = m.Name,
                Photo          = m.Photo,
                Email          = m.Email,
                Phone          = m.Phone,
                BuildingNumber = m.BuildingNumber,
                Street         = m.Street,
                City           = m.City
            };
        }

        public bool EditMember(EditMemberViewModel model)
        {
            var member = _memberRepo.GetById(model.Id);
            if (member is null) return false;

            member.Email          = model.Email;
            member.Phone          = model.Phone;
            member.BuildingNumber = model.BuildingNumber;
            member.Street         = model.Street;
            member.City           = model.City;

            _memberRepo.Update(member);
            _memberRepo.SaveChanges();
            return true;
        }

        public bool DeleteMember(int id)
        {
            var member = _memberRepo.GetById(id);
            if (member is null) return false;
            _memberRepo.Delete(member);
            _memberRepo.SaveChanges();
            return true;
        }

        private string? SavePhoto(IFormFile? photo)
        {
            if (photo is null || photo.Length == 0) return null;
            var folder = Path.Combine(_env.WebRootPath, "images", "members");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            photo.CopyTo(stream);
            return $"members/{fileName}";
        }
    }
}
