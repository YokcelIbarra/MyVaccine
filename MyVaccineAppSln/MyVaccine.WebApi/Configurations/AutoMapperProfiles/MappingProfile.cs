using AutoMapper;
using MyVaccine.WebApi.Configurations.Validators;
using MyVaccine.WebApi.Dtos.Dependent;
using MyVaccine.WebApi.Dtos;
using MyVaccine.WebApi.Models;

namespace MyVaccine.WebApi.Configurations.AutoMapperProfiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Dependent, DependentRequestDto>().ReverseMap();
        CreateMap<Dependent, DependentResponseDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DependentId)).ReverseMap();
        CreateMap<User, UserResponseDto>();
        CreateMap<FamilyGroup, FamilyGroupResponseDto>()
            .ForMember(dest => dest.UserIds, opt => opt.MapFrom(src => src.Users.Select(user => user.UserId)));
        CreateMap<Allergy, AllergyResponseDto>();
        CreateMap<Vaccine, VaccineResponseDto>()
            .ForMember(dest => dest.CategoryIds, opt => opt.MapFrom(
                src => src.Categories.Select(category => category.VaccineCategoryId)));
        CreateMap<VaccineCategory, VaccineCategoryResponseDto>()
            .ForMember(dest => dest.VaccineIds, opt => opt.MapFrom(
                src => src.Vaccines.Select(vaccine => vaccine.VaccineId)));
        CreateMap<VaccineRecord, VaccineRecordResponseDto>();
    }
}
