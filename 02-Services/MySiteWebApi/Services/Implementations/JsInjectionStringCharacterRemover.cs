using Microsoft.AspNetCore.Mvc;
using MySiteShared.Services.Interfaces;

namespace MySiteShared.Services.Implementations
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