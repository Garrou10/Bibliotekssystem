using System;
using System.Collections.Generic;
using System.Linq; 

namespace Library.Core
{
	public class LibrarySystem
	{
		private List<Book> _books = new List<Book>();
		private List<Member> _members = new List<Member>();
		private List<Loan> _loans = new List<Loan>();

		
		public void AddBook(Book book) => _books.Add(book);
		public void RegisterMember(Member member) => _members.Add(member);

		
		public List<Book> SearchBooks(string term)
		{
			
			return _books.Where(b => b.Matches(term)).ToList();
		}

		
		public List<Book> GetAllBooksSortedByTitle()
		{
			
			return _books.OrderBy(b => b.Title).ToList();
		}

		
		public void CreateLoan(string isbn, string memberId)
		{
			var book = _books.FirstOrDefault(b => b.ISBN == isbn);
			var member = _members.FirstOrDefault(m => m.MemberId == memberId);

			if (book == null || member == null) throw new Exception("Bok eller medlem hittades ej.");
			if (!book.IsAvailable) throw new Exception("Boken är redan utlånad.");

			var loan = new Loan(book, member);
			_loans.Add(loan);
			member.ActiveLoans.Add(loan);
		}

		
		public int GetTotalBookCount() => _books.Count;

		public int GetBorrowedBooksCount() => _books.Count(b => !b.IsAvailable);

		public Member GetMostActiveMember()
		{
			
			var mostActive = _loans.GroupBy(l => l.Member)
								   .OrderByDescending(g => g.Count())
								   .FirstOrDefault();

			return mostActive?.Key; 
		}
	}
}