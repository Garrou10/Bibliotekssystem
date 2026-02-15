using System;

namespace Library.Core
{
	public class Loan
	{
		public Book Book { get; set; }
		public Member Member { get; set; }
		public DateTime LoanDate { get; set; }
		public DateTime DueDate { get; set; }
		public DateTime? ReturnDate { get; set; } 

		public Loan(Book book, Member member)
		{
			Book = book;
			Member = member;
			LoanDate = DateTime.Now;
			DueDate = DateTime.Now.AddDays(14);

			
			Book.IsAvailable = false;
		}

		
		public bool IsOverdue
		{
			get
			{
				
				if (ReturnDate != null) return false;

				
				return DateTime.Now > DueDate;
			}
		}

		
		public void ReturnBook()
		{
			ReturnDate = DateTime.Now;
			Book.IsAvailable = true; 
		}
	}
}