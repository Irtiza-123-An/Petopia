using AutoMapper;
using Petopia.BLL.DTOs;
using Petopia.DAL.Models;

namespace Petopia.BLL.Profiles;

/// <summary>
/// AutoMapper rules: how entities are converted to DTOs and back.
/// Reading uses ProjectTo (the mapping is translated into SQL),
/// so no Include() is needed for the related names.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ---- User ----
        CreateMap<User, UserResponseDto>();
        CreateMap<RegisterUserDto, User>();

        // ---- Category ----
        CreateMap<Category, CategoryResponseDto>();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        // ---- Pet ----
        CreateMap<Pet, PetResponseDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(p => p.Category.Name));
        CreateMap<CreatePetDto, Pet>();
        CreateMap<UpdatePetDto, Pet>();
    }
}