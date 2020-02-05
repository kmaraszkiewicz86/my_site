using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kmaraszkiewicz.Database.DTO
{
	public class ChangePasswordDTO
	{
		[Required]
		[StringLength(50, MinimumLength = 8)]
		public string OldPassword { get; set; }

		[Required]
		[StringLength(50, MinimumLength = 8)]
		public string NewPassword { get; set; }

		[Required]
		[StringLength(50, MinimumLength = 8)]
		[Compare("OldPassword")]
		public string ReNewPassword { get; set; }
	}
}
