using CreativeMode;
using SSSGame;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class CharacterHelper
    {
        // Keep track of all spawned characters
        private static readonly List<Character> _characters = new List<Character>();

        /// <summary>
        /// Register a character when it spawns.
        /// </summary>
        public static void Register(Character character)
        {
            if (character == null) return;
            if (!_characters.Contains(character))
            {
                _characters.Add(character);
                Plugin.Log.LogInfo($"[CharacterHelper] Registered {character.name}");
            }
        }

        /// <summary>
        /// Unregister a character (optional, if you have a despawn event).
        /// </summary>
        public static void Unregister(Character character)
        {
            if (character == null) return;
            if (_characters.Contains(character))
            {
                _characters.Remove(character);
                Plugin.Log.LogInfo($"[CharacterHelper] Unregistered {character.name}");
            }
        }

        /// <summary>
        /// Get all currently tracked characters.
        /// </summary>
        public static IEnumerable<Character> GetAllCharacters() => _characters;

        /// <summary>
        /// Loop through all characters and call a method.
        /// </summary>
        public static void ForEach(System.Action<Character> action)
        {
            foreach (var character in _characters.ToList()) // ToList avoids collection modification issues
            {
                action?.Invoke(character);
            }
        }
    }
}
