using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Services
{
	public interface ICategoryService
	{
		Task<IEnumerable<CategoryResponseDto>> GetAllAsync(Guid userId);
		Task<CategoryResponseDto> CreateAsync(CategoryDto dto, Guid userId);
		Task DeleteAsync(Guid categoryId, Guid userId);
	}
}