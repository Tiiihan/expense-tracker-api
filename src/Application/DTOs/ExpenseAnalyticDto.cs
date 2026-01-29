using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class ExpenseAnalyticDto
	{
		public string CategoryName { get; set; } = null!;
		public decimal TotalAmount { get; set; }
		public decimal Percentage {  get; set; }
	}
}