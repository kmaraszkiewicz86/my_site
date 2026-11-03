using MySiteShared.Models.Responses;
using MySiteWebApi.Domain.Entities;
using Riok.Mapperly.Abstractions;

namespace MySiteWebApi.Infrastructure.Mappers
{
    [Mapper]
	public partial class LanguageMapper
	{
		public partial LanguageResponse[] LanguageToLanguageResponse(IEnumerable<Language> languages);

    }
}