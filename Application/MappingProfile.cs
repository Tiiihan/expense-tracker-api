using Application.DTOs;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
	internal class MappingProfile : Profile
	{
		public MappingProfile() {
			CreateMap<User, RegistrationResponseDto>();

			CreateMap<RegistrationDto, User>()
				.ForMember(dest => dest.Password, opt => opt.Ignore())
				.ForMember(dest => dest.Salt, opt => opt.Ignore())
				.ForMember(dest => dest.Id, opt => opt.Ignore());

			CreateMap<User, LoginResponseDto>()
				.ForMember(dest => dest.JWTToken, opt => opt.Ignore());

			CreateMap<Expense, ExpenseResponseDto>()
				.ForMember(dest => dest.CategoryName, 
							opt => opt.MapFrom(src => src.Category.CategoryName));

			CreateMap<CategoryDto, Category>();

			CreateMap<Category, CategoryResponseDto>();
		}
	}
}
