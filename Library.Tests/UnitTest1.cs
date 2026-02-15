using Xunit;
using Library.Core;
using System;
using System.Linq;

namespace Library.Tests
{
	public class LibraryTests
	{
		
		[Fact]
		public void Book_Constructor_ShouldSetProperties()
		{
			var book = new Book("123", "Titel", "Författare", 2024);
			Assert.Equal("123", book.ISBN);
			Assert.Equal("Titel", book.Title);
			Assert.True(book.IsAvailable);
		}

		[Fact]
		public void Book_Matches_ShouldFindKeywordInTitle()
		{
			var book = new Book("123", "Harry Potter", "Rowling", 2000);
			Assert.True(book.Matches("potter"));
			Assert.False(book.Matches("Gandalf"));
		}

		[Fact]
		public void Book_GetInfo_ShouldReturnFormattedString()
		{
			var book = new Book("123", "Bok", "Jag", 2024);
			Assert.Contains("Bok", book.GetInfo());
		}

		// --- LOAN TESTS ---
		[Fact]
		public void Loan_ShouldMarkBookAsUnavailable()
		{
			var book = new Book("1", "A", "B", 2020);
			var member = new Member("M1", "N", "E");
			var loan = new Loan(book, member);
			Assert.False(book.IsAvailable);
		}

		[Fact]
		public void Loan_IsOverdue_ShouldBeFalse_IfDateIsInFuture()
		{
			var book = new Book("1", "A", "B", 2020);
			var member = new Member("M1", "N", "E");
			var loan = new Loan(book, member);
			Assert.False(loan.IsOverdue);
		}

		[Fact]
		public void Loan_ReturnBook_ShouldMakeBookAvailable()
		{
			var book = new Book("1", "A", "B", 2020);
			var member = new Member("M1", "N", "E");
			var loan = new Loan(book, member);
			loan.ReturnBook();
			Assert.True(book.IsAvailable);
		}

		
		[Fact]
		public void Library_AddBook_ShouldIncreaseCount()
		{
			var lib = new LibrarySystem();
			lib.AddBook(new Book("1", "A", "B", 2000));
			Assert.Equal(1, lib.GetTotalBookCount());
		}

		[Fact]
		public void Library_Search_ShouldReturnCorrectBooks()
		{
			var lib = new LibrarySystem();
			lib.AddBook(new Book("1", "C# Proffs", "Kalle", 2024));
			var result = lib.SearchBooks("C#");
			Assert.Single(result);
		}

		[Fact]
		public void Library_Sort_ShouldOrderAlphabetically()
		{
			var lib = new LibrarySystem();
			lib.AddBook(new Book("1", "Zebra", "A", 2000));
			lib.AddBook(new Book("2", "Apa", "B", 2000));
			var result = lib.GetAllBooksSortedByTitle();
			Assert.Equal("Apa", result[0].Title);
		}

		[Fact]
		public void Library_MostActiveMember_ShouldReturnCorrectPerson()
		{
			var lib = new LibrarySystem();
			var member1 = new Member("1", "Flitig", "a@a.com");
			lib.RegisterMember(member1);
			lib.AddBook(new Book("B1", "Bok1", "A", 2000));

			lib.CreateLoan("B1", "1");

			Assert.Equal("Flitig", lib.GetMostActiveMember().Name);
		}
	}
}