using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
	public class Expense
	{
		[Key]
		public Guid Id { get; set; }
		public decimal Amount { get; set; }
		public DateTime ExpenseDate {  get; set; }
		public Guid CategoryId {  get; set; }
		public Guid UserId { get; set; }
		public Category Category { get; set; }
		public User User {  get; set; }
	}
}
