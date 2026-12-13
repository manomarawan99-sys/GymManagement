using AutoMapper;
using AutoMapper.Execution;
using GYM01.Entities;
using GymManagement.ViewModels.Member;
using GymManagement.ViewModels.Members;
using Member = GYM01.Entities.Member;

namespace GymManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
        }

        private void MemberMapping()
        {
            CreateMap<GYM01.Entities.Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }
    }
}
