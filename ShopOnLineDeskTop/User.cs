using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopOnLineDeskTop
{
	public class User
	{
		static int countUser = 0;
		public int Id { get; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
		public string Address { get; set; }

		public User(string name, string email, string password, string address)
		{
			name = Name;
			email = Email;
			password = Password;
			address = Address;
		}
	}
	public class Users
	{
		List<User> listUser = new List<User>();
		public int Count { get { return listUser.Count; } }
		public Users() { }

		public User GerById(int id)
		{
			foreach (var item in listUser)
			{
				if (item.Id == id) 
					return item;
			}
			return null;
		}
		public User GetByCredential(string email, string password)
		{
			foreach (var item in listUser)
			{
				if (item.Email==email.Trim().ToLower() && item.Password == password)
					return item;
			}
			return null;
		}
		public List<User> GetAll()
		{
			return new List<User>(listUser);
		}
	}
}
