using System;
using System.ComponentModel.DataAnnotations;

namespace kmaraszkiewicz.Database.DTO
{
	public class UserDTO
	{
		public int Id { get; set; }
		[Required]
		[Range(1, 250)]
		public string Login { get; set; }
		[Required]
		[Range(1, 250)]
		public string Password { get; set; }
		public string Salt { get; set; }
		public DateTime DateCreate { get; set; }
		public int GroupId { get; set; }
		public virtual GroupDTO Group { get; set; }
	}
}
