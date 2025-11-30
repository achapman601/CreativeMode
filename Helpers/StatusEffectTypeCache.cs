using CreativeMode;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static eots.bepinex.mod.creative.Core.Constants;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class StatusEffectTypeCache
    {
        private static Dictionary<StatusEffectTypeEnum, StatusEffectType> _cache;

        /// <summary>
        /// Discover and cache all StatusEffectType assets.
        /// </summary>
        public static void Initialize()
        {
            if (_cache != null && _cache.Count > 0)
                return;

            var allTypes = Resources.FindObjectsOfTypeAll<StatusEffectType>();
            _cache = new Dictionary<StatusEffectTypeEnum, StatusEffectType>();

            foreach (var t in allTypes)
            {
                if (Enum.TryParse<StatusEffectTypeEnum>(t.name, out var enumVal))
                {
                    if (!_cache.ContainsKey(enumVal))
                    {
                        _cache[enumVal] = t;
                        //Plugin.Log.LogInfo($"[StatusEffectTypeCache] Cached {enumVal} -> {t.name}");
                    }
                }
                else
                {
                    Plugin.Log.LogWarning($"[StatusEffectTypeCache] Unknown StatusEffectType asset: {t.name}");
                }
            }
        }

        /// <summary>
        /// Get a StatusEffectType asset by enum.
        /// </summary>
        public static StatusEffectType Get(StatusEffectTypeEnum type)
        {
            if (_cache == null || _cache.Count == 0)
                Initialize();

            return _cache.TryGetValue(type, out var asset) ? asset : null;
        }
    }
}
