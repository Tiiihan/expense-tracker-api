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
		Task CreateAsync(CreateExpenseDto dto, Guid userId);
		Task<IEnumerable<ExpenseResponseDto>> GetAllAsync(Guid userId);
		Task<IEnumerable<ExpenseResponseDto>> GetByCategory(string categoryName, Guid userId);
		Task<IEnumerable<ExpenseAnalyticDto>> GetOverTimeAsync(DateTime from, DateTime to, Guid userId);
		Task<ExpenseResponseDto> UpdateAsync(UpdateExpenseDto dto, Guid userId);
		Task DeleteAsync(Guid expenseId, Guid userId);
	}
}