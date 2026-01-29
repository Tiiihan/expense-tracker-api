using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class CategoryStatDto
	{
		public string CategoryName { get; set; } = null!;
		public decimal TotalAmount { get; set; }
	}
}
