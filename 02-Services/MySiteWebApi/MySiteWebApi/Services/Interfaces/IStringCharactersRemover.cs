namespace MySiteWebApi.Services.Interfaces
{
    public interface IStringCharactersRemover
    {
        string RemoveNotSupportedCharacters(string text);
    }
}