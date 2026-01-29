using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class CreateExpenseDto
	{
		[Required]
		public decimal Amount { get; set; }

		[Required]
		public DateTime ExpenseDate { get; set; }

		[Required]
		public string CategoryName { get; set; } = null!;
	}
}
