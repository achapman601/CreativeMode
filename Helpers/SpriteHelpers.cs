using CreativeMode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
        internal static class SpriteHelpers
        {
            // Store all loaded sprites
            private static readonly List<Sprite> AllSprites = new();
            // Optional: keep track of bundles you register
            private static readonly Dictionary<string, AssetBundle> AssetBundles = new();

            /// <summary>
            /// Load all sprites from Resources and any registered AssetBundles.
            /// Optionally filter by substring in the sprite name.
            /// </summary>
            public static void LoadAllSprites(string spriteFilter = null)
            {
                AllSprites.Clear();

                // Load from Resources
                var loadedSprites = Resources.FindObjectsOfTypeAll<Sprite>();
                foreach (var sprite in loadedSprites)
                {
                    if (sprite != null && !AllSprites.Contains(sprite))
                    {
                        if (string.IsNullOrEmpty(spriteFilter) || sprite.name.Contains(spriteFilter, StringComparison.OrdinalIgnoreCase))
                        {
                            AllSprites.Add(sprite);
                        }
                    }
                }

                // Load from registered bundles
                foreach (var kvp in AssetBundles)
                {
                    try
                    {
                        UnityEngine.Object[] bundleAssets = kvp.Value.LoadAllAssets();
                        foreach (var obj in bundleAssets)
                        {
                            if (obj is Sprite sprite && !AllSprites.Contains(sprite))
                            {
                                if (string.IsNullOrEmpty(spriteFilter) || sprite.name.Contains(spriteFilter, StringComparison.OrdinalIgnoreCase))
                                {
                                    AllSprites.Add(sprite);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[SpriteHelpers] Failed to load sprites from bundle {kvp.Key}: {ex.Message}");
                    }
                }

                Debug.Log($"[SpriteHelpers] Loaded {AllSprites.Count} sprites total.");
            }

            /// <summary>
            /// Register an AssetBundle to be searched for sprites.
            /// </summary>
            public static void RegisterBundle(string key, AssetBundle bundle)
            {
                if (!AssetBundles.ContainsKey(key))
                    AssetBundles[key] = bundle;
            }

            /// <summary>
            /// Fetch a sprite by its exact name.
            /// </summary>
            public static Sprite FetchSprite(string spriteName)
            {
                if (string.IsNullOrEmpty(spriteName)) return null;

                var sprite = AllSprites.FirstOrDefault(s =>
                    s != null && s.name.Equals(spriteName, StringComparison.OrdinalIgnoreCase));

                if (sprite == null)
                    Debug.LogWarning($"[SpriteHelpers] Sprite not found: {spriteName}");
                else
                    Debug.Log($"[SpriteHelpers] Fetched sprite: {sprite.name}");

                return sprite;
            }

            /// <summary>
            /// List all currently loaded sprite names.
            /// </summary>
            public static IEnumerable<string> ListSpriteNames()
            {
                return AllSprites.Where(s => s != null).Select(s => s.name);
            }
        }

}
