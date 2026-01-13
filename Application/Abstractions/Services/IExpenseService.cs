using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Services
{
	public interface IExpenseService
	{
		Task CreateAsync(ExpenseDTO dto, Guid userId);
		Task<IEnumerable<ExpenseResponseDTO>> GetAllAsync(Guid userId);
		Task<IEnumerable<ExpenseResponseDTO>> GetByCategory(string categoryName);
		Task<IEnumerable<ExpenseResponseDTO>> GetOverTimeAsync(DateTime from, DateTime to);
		Task<ExpenseResponseDTO> UpdateAsync(ExpenseDTO dto);
		Task DeleteAsync(ExpenseDTO dto);
	}
}