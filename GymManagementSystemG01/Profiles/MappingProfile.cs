using AutoMapper;
using GymManagementSystemG01.Entities;
using GymManagementSystemG01.ViewModels.Members;

namespace GymManagementSystemG01.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Memberships.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate,
                    o => o.MapFrom(s => s.Memberships.Any()
                        ? s.Memberships.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate,
                    o => o.MapFrom(s => s.Memberships.Any()
                        ? s.Memberships.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());
        }
    }
}