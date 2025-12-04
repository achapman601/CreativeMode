using SSSGame;
using SSSGame.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Core
{
    public static class Globals
    {
        public static bool CharacterPatchWasInitialized = false;

        public static Character Character;
        public static CoroutineHelper coroutineHelper;

        public static string XMLExportDirectory { get; internal set; }
        public static PlayerWaypoint waypointPrefab { get; internal set; }

        public static Action OnMainMenu;

    }
}
