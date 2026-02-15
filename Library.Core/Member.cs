using System;
using System.Collections.Generic;

namespace Library.Core
{
	public class Member : ISearchable
	{
		public string MemberId { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public DateTime MemberSince { get; set; }

		
		public List<Loan> ActiveLoans { get; set; } = new List<Loan>();

		public Member(string id, string name, string email)
		{
			MemberId = id;
			Name = name;
			Email = email;
			MemberSince = DateTime.Now;
		}

		public bool Matches(string searchTerm)
		{
			if (string.IsNullOrWhiteSpace(searchTerm)) return false;
			return Name.ToLower().Contains(searchTerm.ToLower()) || MemberId.Contains(searchTerm);
		}
	}
}