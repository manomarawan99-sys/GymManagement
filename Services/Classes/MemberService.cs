using AutoMapper;
using GYM01.Entities;
using GymManagement.Reposotieres.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Member;
using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepo;

        // Inject MemberRepository From The Container
        // Inject AutoMapper From The Container
        // Inject MembershipRepo
        public MemberService(IMemberRepository memberRepo , IMapper mapper , IMembershipRepository membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            // Member -> MemberViewModel

            // Auto Mapping
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberVM;
        }
        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int Id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(Id, ct);
            if (member is null) return null;

            // Member -> MemberViewModel -> Manual Mapping
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
            };
            return memberVM;
        }
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // Check Email & Phone Existed Or Not
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Email == createMember.Email)) 
                return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == createMember.Phone)) 
                return false;
            // Create Member
            // CreateMemberViewModel -> Member
            var member = mapper.Map<Member>(createMember);
            var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;
        }
        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct:ct );

            if (member is null) return null;

            // Member -> UpdateMemberViewModel
            var MemVM = mapper.Map<UpdateMemberViewModel>(member);

            return MemVM;
        }
        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
                if (member is null) return false;

            // Check Email , Phone Unique
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Email == updateMember.Email && M.Id != id , ct)) 
                return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == updateMember.Phone && M.Id != id , ct)) 
                return false;

            // Update
            // UpdateMemberViewModel -> Member
            mapper.Map(updateMember, member);

            // UpdateAsync
            return await memberRepo.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return false;

            // Delete
            // Business Rule : You Can't Delete Member Has Active Membership

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now , ct);
            if (flag) return false;

            return await memberRepo.DeleteAsync(member, ct) > 0;

        }
    }
}
