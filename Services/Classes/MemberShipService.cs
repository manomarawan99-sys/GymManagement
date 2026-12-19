using AutoMapper;
using GYM01.Entities;
using GymManagement.Reposotieres.Classes;
using GymManagement.Reposotieres.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberShip;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GymManagement.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;
        private readonly IGenaricRepository<Member> memberRepo;
        private readonly IPlanRepository planRepo;

        public MemberShipService(IMembershipRepository membershipRepo ,
                                 IMapper mapper , 
                                 IGenaricRepository<Member> memberRepo ,
                                 IPlanRepository PlanRepo)
        {
            this.membershipRepo = membershipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            planRepo = PlanRepo;
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(M => M.Id == createMemberShip.MemberId, ct)) return false;

            var plan = await planRepo.GetPlanByIdAsync(createMemberShip.PlanId);
            if(plan is null || !plan.IsActive) return false;

            var StartDate = createMemberShip.StartDate ?? DateTime.Now;
            if (StartDate.Date < DateTime.Now.Date)
                return false;

            // Check Member Has Membership Or Not
            var LatestEndDate = await membershipRepo.GetLatestEndDateAsync(createMemberShip.MemberId, DateTime.Now);
            if (LatestEndDate.HasValue && StartDate < LatestEndDate.Value)
                StartDate = LatestEndDate.Value;

            // Add MemberShip
            var membership = new MemberShip()
            {
                MemberId = createMemberShip.MemberId,
                PlanId = createMemberShip.PlanId,
                StartDate = StartDate,
                EndDate = StartDate.AddDays(plan.DurationDays)
            };

            return await membershipRepo.AddAsync(membership, ct) > 0;

        }
        
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepo.GetAllMemberShipsWithMemberAndPlanAsync(ct: ct);
            // MemberShip => MemberShipViewModel
            var MemberShipViewModel = mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);

            return MemberShipViewModel;
        }

        public async Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct: ct);

            // Member -> MemberSelectViewModel
            return mapper.Map<IEnumerable<MemberSelectViewModel>>(members);

        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(P => P.IsActive == true, ct);

            // Plan -> PlanSelectViewModel
            return mapper.Map<IEnumerable<PlanSelectViewModel>>(plans);

        }
        
    }
}
