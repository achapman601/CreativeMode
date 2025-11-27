using CreativeMode;
using SandSailorStudio.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    internal class AttributeConfigHelpers
    {
        private static Dictionary<int, AttributeConfig> _cacheById;
        private static List<AttributeConfig> _allConfigs;

        /// <summary>
        /// Discover all AttributeConfig assets once and cache them.
        /// </summary>
        public static List<AttributeConfig> DiscoverAllAttributeConfigs()
        {
            if (_allConfigs != null && _allConfigs.Count > 0)
                return _allConfigs;

            try
            {
                var attrType = Il2CppSystem.Type.GetType("SandSailorStudio.Attributes.AttributeConfig, SandSailorStudio");
                if (attrType == null)
                {
                    Plugin.Log.LogWarning("[StatusEffectFactory] Could not resolve AttributeConfig type.");
                    _allConfigs = new List<AttributeConfig>();
                    return _allConfigs;
                }

                var assets = Resources.FindObjectsOfTypeAll(attrType);
                if (assets == null || assets.Length == 0)
                {
                    Plugin.Log.LogWarning("[StatusEffectFactory] No AttributeConfig assets found.");
                    _allConfigs = new List<AttributeConfig>();
                    return _allConfigs;
                }

                _allConfigs = assets.Select(a => a.TryCast<AttributeConfig>())
                                    .Where(b => b != null)
                                    .ToList();

                _cacheById = new Dictionary<int, AttributeConfig>();
                foreach (var cfg in _allConfigs)
                {
                    if (!_cacheById.ContainsKey(cfg.attributeId))
                        _cacheById[cfg.attributeId] = cfg;
                }

                Plugin.Log.LogInfo($"[StatusEffectFactory] Cached {_allConfigs.Count} AttributeConfigs.");
                return _allConfigs;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogInfo($"[StatusEffectFactory] DiscoverAllAttributeConfigs failed: {ex.Message}");
                _allConfigs = new List<AttributeConfig>();
                _cacheById = new Dictionary<int, AttributeConfig>();
                return _allConfigs;
            }
        }

        /// <summary>
        /// Find an AttributeConfig by ID using the cache.
        /// </summary>
        public static AttributeConfig FindAttributeConfigById(int id)
        {
            if (_cacheById == null || _cacheById.Count == 0)
                DiscoverAllAttributeConfigs();

            _cacheById.TryGetValue(id, out var cfg);
            return cfg;
        }

        /// <summary>
        /// Optionally: find by name.
        /// </summary>
        public static AttributeConfig FindAttributeConfigByName(string name)
        {
            if (_allConfigs == null || _allConfigs.Count == 0)
                DiscoverAllAttributeConfigs();

            return _allConfigs.FirstOrDefault(cfg => cfg.localizedName != null && cfg.localizedName.Contains(name));
        }

    }
}
