using AutoMapper;
using AutoMapper.Execution;
using GYM01.Entities;
using GymManagement.ViewModels.Member;
using GymManagement.ViewModels.Members;
using GymManagement.ViewModels.MemberShip;
using GymManagement.ViewModels.Trainer;
using System.Globalization;
using Member = GYM01.Entities.Member;

namespace GymManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            MemberShipMapping();
        }

        private void MemberShipMapping()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.plan.Name));

            CreateMap<Member, MemberSelectViewModel>();
            CreateMap<Plan, PlanSelectViewModel>();
        }

        private void TrainerMapping()
        {
            CreateMap<GYM01.Entities.Trainer, TrainerViewModel>()
                .ForMember(D => D.Speciality, Opt => Opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S =>
                $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.Country}"));

            CreateMap<CreateTrainerViewModel, GYM01.Entities.Trainer>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber!.Value,
                    Country = S.City,
                    Street = S.Street
                }));

            CreateMap<GYM01.Entities.Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S =>
                    S.DateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)))
                .ForMember(D => D.HireDate, opt => opt.MapFrom(S =>
                    S.CreatedAt.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)))
                .ForMember(D => D.Address, opt => opt.MapFrom(S =>
                    $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.Country}"));

            // Edit (GET): Entity -> ViewModel
            CreateMap<GYM01.Entities.Trainer, UpdateTrainerViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));

            // Edit (POST): ViewModel -> Entity
            CreateMap<UpdateTrainerViewModel, GYM01.Entities.Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber!.Value;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });

        }

        private void MemberMapping()
        {
            CreateMap<GYM01.Entities.Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber!.Value,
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
                    D.Address.BuildingNumber = S.BuildingNumber!.Value;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }

        
    }
}
