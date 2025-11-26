using CreativeMode;
using System;
using System.Linq;
using System.Reflection;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class ReflectionHelper
    {
        public static void DumpMethods(Type type)
        {
            Plugin.Log.LogInfo("##############################################");
            Plugin.Log.LogInfo($"--- Dumping methods for {type.FullName} ---");

            var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static |
                                          BindingFlags.Public | BindingFlags.NonPublic);

            foreach (var m in methods)
            {
                string access = m.IsPublic ? "public"
                              : m.IsPrivate ? "private"
                              : m.IsFamily ? "protected"
                              : m.IsAssembly ? "internal"
                              : "unknown";

                string staticness = m.IsStatic ? "static" : "instance";

                string parameters = string.Join(", ",
                    m.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));

                Plugin.Log.LogInfo($"Method: {m.Name} | {access} {staticness} | Params: ({parameters})");
            }
        }
    }
}