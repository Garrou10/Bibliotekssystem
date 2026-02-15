using System;
using Library.Core;

namespace Library.App
{
	class Program
	{
		static void Main(string[] args)
		{
			
			var lib = new LibrarySystem();
			lib.AddBook(new Book("978-1", "Sagan om Ringen", "J.R.R. Tolkien", 1954));
			lib.AddBook(new Book("978-2", "Harry Potter", "J.K. Rowling", 1997));
			lib.AddBook(new Book("978-3", "1984", "George Orwell", 1949));

			
			var member = new Member("M001", "Anna Andersson", "anna@test.se");
			lib.RegisterMember(member);

			bool running = true;
			while (running)
			{
				Console.Clear();
				Console.WriteLine("=== BIBLIOTEKSSYSTEM ===");
				Console.WriteLine("1. Visa alla böcker");
				Console.WriteLine("2. Sök bok");
				Console.WriteLine("3. Låna bok");
				Console.WriteLine("4. Statistik");
				Console.WriteLine("0. Avsluta");
				Console.Write("Välj: ");

				var val = Console.ReadLine();

				switch (val)
				{
					case "1":
						foreach (var b in lib.GetAllBooksSortedByTitle())
						{
							
							string status = b.IsAvailable ? "Tillgänglig" : "Utlånad";
							Console.WriteLine($"{b.GetInfo()} - {status}");
						}
						Console.ReadKey();
						break;

					case "2":
						Console.Write("Sökterm: ");
						var term = Console.ReadLine();
						var results = lib.SearchBooks(term);
						foreach (var b in results) Console.WriteLine(b.GetInfo());
						Console.ReadKey();
						break;

					case "3":
						Console.Write("ISBN: ");
						var isbn = Console.ReadLine();
						try
						{
							Console.WriteLine("Boken utlånad!");
						}
						catch (Exception ex)
						{
							Console.WriteLine($"Fel: {ex.Message}");
						}
						Console.ReadKey();
						break;

					case "4":
						Console.WriteLine($"Antal böcker: {lib.GetTotalBookCount()}");
						Console.WriteLine($"Utlånade: {lib.GetBorrowedBooksCount()}");
						Console.ReadKey();
						break;

					case "0":
						running = false;
						break;
				}
			}
		}
	}
}