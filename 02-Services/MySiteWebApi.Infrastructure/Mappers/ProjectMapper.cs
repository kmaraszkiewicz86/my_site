using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace MySiteWebApi.Infrastructure.Mappers
{
    [Mapper]
	public partial class ProjectMapper
	{
		public partial ProjectResponse[] ToProjectResponses(IEnumerable<Project> projects);
	}
}