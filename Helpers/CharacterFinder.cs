using SSSGame;
using SSSGame.Combat;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class CharacterFinder
    {
        /// <summary>
        /// Finds all Character instances currently in the scene.
        /// </summary>
        public static List<Character> FindAllCharacters()
        {
            // Unity scans the scene for all Character components
            return UnityEngine.Object.FindObjectsOfType<Character>().ToList();
        }

        /// <summary>
        /// Loop through all characters and run an action.
        /// </summary>
        public static void ForEach(System.Action<Character> action)
        {
            foreach (var character in FindAllCharacters())
            {
                action?.Invoke(character);
            }
        }

        /// <summary>
        /// Example: find all players only.
        /// </summary>
        public static List<Character> FindAllPlayers()
        {
            return FindAllCharacters().Where(c => c.IsPlayer()).ToList();
        }

        /// <summary>
        /// Example: find all enemies of a given faction.
        /// </summary>
        public static List<Character> FindByFaction(Faction faction)
        {
            return FindAllCharacters().Where(c => c.Faction == faction).ToList();
        }
    }
}