using AutoMapper;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Trainer;

namespace GymManagement.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepo;
        private readonly ISessionRepository sessionRepo;
        private readonly IMapper mapper;

        public TrainerService(ITrainerRepository trainerRepo , ISessionRepository sessionRepo, IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.sessionRepo = sessionRepo;
            this.mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            // Check Email
            if (await trainerRepo.AnyAsync(T => T.Email == createTrainer.Email, ct))
                return false;

            // Check Phone
            if (await trainerRepo.AnyAsync(T => T.Phone == createTrainer.Phone, ct))
                return false;

            // TrainerVM -> Trainer
            var trainer = mapper.Map<Trainer>(createTrainer);

            // SaveChanges
            return await trainerRepo.AddAsync(trainer, ct) > 0;

        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            // Check Trainer Is Exist?
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return false;

            // Have a Session?
            if (await sessionRepo.AnyAsync(S => S.TrainerId == id, ct))
                return false;

            // Delete
            return await trainerRepo.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);

            // Trainer -> TrainerVM
            return mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }
        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            // Check Trainer
            if (trainer is null) return null;

            return mapper.Map<TrainerDetailsViewModel>(trainer);

        }

        public async Task<TrainerViewModel?> GetTrainerToDeleteAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            // Check Trainer
            if (trainer is null) return null;

            return mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);

            // Check Trainer
            if (trainer is null)
                return null;

            return mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            // Check Trainer Is Exist?
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return false;

            // Check Email
            if (await trainerRepo.AnyAsync(T => T.Email == updateTrainer.Email && T.Id != id, ct))
                return false;

            // Check Phone
            if (await trainerRepo.AnyAsync(T => T.Phone == updateTrainer.Phone && T.Id != id, ct))
                return false;

            // AutoMapper
            mapper.Map(updateTrainer, trainer);

            // SaveChanges
            return await trainerRepo.UpdateAsync(ct) > 0;

        }
    }
}
