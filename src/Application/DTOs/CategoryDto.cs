using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class CategoryDto
	{
		[Required]
		[StringLength(100, ErrorMessage = "Category name must have less then 100 characters")]
		public string CategoryName { get; set; } = null!;
	}
}