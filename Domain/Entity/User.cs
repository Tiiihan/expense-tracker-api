using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
	public class User 
	{
		[Key]
		public Guid Id {  get; set; }

		[Required]
		[StringLength(100)]
		public string UserName {  get; set; }

		[Required]
		public string Password { get; set; } = null!;
		public byte[] Salt { get; set; } = null!;
		public ICollection<Expense>? Expenses { get; set; }
		public ICollection<Category>? Categories { get; set; }
	}
}
