using System.Collections.Generic;

namespace kmaraszkiewicz.Database.DTO
{
	public partial class GroupDTO
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public virtual ICollection<UserDTO> User { get; set; }
	}
}
