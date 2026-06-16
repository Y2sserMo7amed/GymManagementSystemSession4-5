using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.BLL.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace GymManagementSystem.BLL.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepo;
        private readonly IGenericRepository<Session> _sessionRepo;
        private readonly IWebHostEnvironment _env;

        public TrainerService(IGenericRepository<Trainer> trainerRepo,
                              IGenericRepository<Session> sessionRepo,
                              IWebHostEnvironment env)
        {
            _trainerRepo = trainerRepo;
            _sessionRepo = sessionRepo;
            _env         = env;
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
            => _trainerRepo.GetAll().Select(t => new TrainerViewModel
            {
                Id             = t.Id,
                Name           = t.Name,
                Email          = t.Email,
                Phone          = t.Phone,
                Specialization = t.Specialization,
                Photo          = t.Photo
            });

        public TrainerDetailsViewModel? GetTrainerDetails(int id)
        {
            var t = _trainerRepo.GetById(id);
            if (t is null) return null;
            return new TrainerDetailsViewModel
            {
                Id             = t.Id,
                Name           = t.Name,
                Email          = t.Email,
                Phone          = t.Phone,
                Specialization = t.Specialization,
                Photo          = t.Photo
            };
        }

        public bool CreateTrainer(TrainerCreateViewModel model)
        {
            var trainer = new Trainer
            {
                Name           = model.Name,
                Email          = model.Email,
                Phone          = model.Phone,
                Specialization = model.Specialization,
                Photo          = SavePhoto(model.Photo)
            };
            _trainerRepo.Add(trainer);
            _trainerRepo.SaveChanges();
            return true;
        }

        public TrainerEditViewModel? GetTrainerForEdit(int id)
        {
            var t = _trainerRepo.GetById(id);
            if (t is null) return null;
            return new TrainerEditViewModel
            {
                Id             = t.Id,
                Name           = t.Name,
                Email          = t.Email,
                Phone          = t.Phone,
                Specialization = t.Specialization,
                ExistingPhoto  = t.Photo
            };
        }

        public bool EditTrainer(TrainerEditViewModel model)
        {
            var trainer = _trainerRepo.GetById(model.Id);
            if (trainer is null) return false;

            trainer.Email          = model.Email;
            trainer.Phone          = model.Phone;
            trainer.Specialization = model.Specialization;

            if (model.Photo is not null)
                trainer.Photo = SavePhoto(model.Photo);

            _trainerRepo.Update(trainer);
            _trainerRepo.SaveChanges();
            return true;
        }

        public TrainerDeleteViewModel? GetTrainerForDelete(int id)
        {
            var t = _trainerRepo.GetById(id);
            if (t is null) return null;
            return new TrainerDeleteViewModel { Id = t.Id, Name = t.Name };
        }

        public bool DeleteTrainer(int id)
        {
            if (HasScheduledSessions(id)) return false;

            var trainer = _trainerRepo.GetById(id);
            if (trainer is null) return false;

            _trainerRepo.Delete(trainer);
            _trainerRepo.SaveChanges();
            return true;
        }

        public bool HasScheduledSessions(int id)
            => _sessionRepo.GetAll()
                           .Any(s => s.TrainerId == id &&
                                     s.Date >= DateOnly.FromDateTime(DateTime.Today));

        private string? SavePhoto(IFormFile? photo)
        {
            if (photo is null || photo.Length == 0) return null;

            var folder = Path.Combine(_env.WebRootPath, "images", "trainers");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            photo.CopyTo(stream);

            return $"trainers/{fileName}";
        }
    }
}
