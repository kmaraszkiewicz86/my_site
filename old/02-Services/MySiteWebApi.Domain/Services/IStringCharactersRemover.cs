namespace MySiteWebApi.Domain.Services
{
	public interface IStringCharactersRemover
	{
		string RemoveNotSupportedCharacters(string text);
	}
}