using SSSGame;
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

        public static string XMLExportDirectory { get; internal set; }
    }
}
