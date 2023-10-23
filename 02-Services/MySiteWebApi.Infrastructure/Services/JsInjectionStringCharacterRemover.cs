using MySiteWebApi.Domain.Services;

namespace MySiteWebApi.Infrastructure.Services
{
	public class JsInjectionStringCharacterRemover : IStringCharactersRemover
	{
		private static readonly string[] CharacterToRemove = new[]
		{
			"<",
			">"
		};

		public string RemoveNotSupportedCharacters(string text)
		{
			var supportedCharacters = text;

			foreach (var characterToRemove in CharacterToRemove)
			{
				supportedCharacters = supportedCharacters.Replace(characterToRemove, "");
			}

			return supportedCharacters;
		}
	}
}