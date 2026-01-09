using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
	public class Category
	{
		[Key]
		public Guid Id { get; set; }

		[Required]
		[StringLength(100)]
		public string CategoryName { get; set; }
		public Guid UserId { get; set; }
		public User User { get; set; }
		public ICollection<Expense>? Expenses { get; set; }
	}
}
