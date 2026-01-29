using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class ExpenseResponseDto
	{
		public Guid Id { get; set; }
		public decimal Amount { get; set; }
		public DateTime ExpenseDate { get; set; }
		public string CategoryName { get; set; } = null!;
	}
}