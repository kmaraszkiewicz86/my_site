using Microsoft.AspNetCore.Mvc;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Services.Implementations
{
    public class JsInjectionStringCharacterRemover: IStringCharactersRemover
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