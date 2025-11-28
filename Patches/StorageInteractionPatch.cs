using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers;
using HarmonyLib;
using SandSailorStudio.Inventory;
using SSSGame;
using UnityEngine;
using static Il2CppMono.Security.X509.X520;

namespace eots.bepinex.mod.creative.Patches
{
    [HarmonyPatch(typeof(StorageInteraction))]
    public class StorageInteractionPatch
    {
        // Patch for Check(ItemInfo)
        [HarmonyPatch(nameof(StorageInteraction.Check))]
        [HarmonyPrefix]
        public static bool CheckPrefix(SandSailorStudio.Inventory.ItemInfo itemInfo, ref bool __result)
        {
            Plugin.Log.LogInfo($"[Patch] StorageInteraction.Check called with itemInfo={itemInfo}");
            __result = true;
            return false; // skip original
        }

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(StorageInteraction), "_OnStartSession")]
        //public static void Postfix(StorageInteraction __instance, InteractionSession session)
        //{
        //    Plugin.Log.LogInfo("##############################################");
        //    Plugin.Log.LogInfo("[Patch] StorageInteraction._OnStartSession fired.");

        //    // Config info
        //    var cfg = session.Config;
        //    Plugin.Log.LogInfo($"Config type: {cfg?.GetType().FullName}, name={cfg?.name}");

        //    // Interaction info
        //    var inter = session.Interaction;
        //    Plugin.Log.LogInfo($"Interaction type: {inter?.GetType().FullName}");
        //    var hostGo = inter?.GetHostObject() as GameObject;
        //    Plugin.Log.LogInfo($"Interaction host GameObject: {hostGo?.name}");

        //    // Agent info
        //    var agent = session.Agent;
        //    Plugin.Log.LogInfo($"Agent type: {agent?.GetType().FullName}");
        //    var agentTf = agent?.GetTransform();
        //    Plugin.Log.LogInfo($"Agent Transform: {agentTf}, GameObject={agentTf?.gameObject?.name}");

        //    // Storage info
        //    var container = __instance.Container;
        //    Plugin.Log.LogInfo($"Container type: {container?.GetType().FullName}");

        //    // Scan host hierarchy for panel-like components
        //    if (hostGo != null)
        //    {
        //        foreach (var c in hostGo.GetComponentsInChildren<Component>(true))
        //        {
        //            var tn = c.GetType().FullName;
        //            var gn = c.gameObject.name;
        //            if (tn.IndexOf("Panel", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                tn.IndexOf("Container", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                gn.IndexOf("Panel", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                gn.IndexOf("Hearthstone", StringComparison.OrdinalIgnoreCase) >= 0)
        //            {
        //                Plugin.Log.LogInfo($"[UI-Scan] Host child: GO={gn}, Type={tn}");
        //            }
        //        }
        //    }

        //    // Scan agent hierarchy
        //    if (agentTf?.gameObject != null)
        //    {
        //        foreach (var c in agentTf.gameObject.GetComponentsInChildren<Component>(true))
        //        {
        //            var tn = c.GetType().FullName;
        //            var gn = c.gameObject.name;
        //            if (tn.IndexOf("Panel", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                tn.IndexOf("Container", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                gn.IndexOf("Panel", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                gn.IndexOf("Hearthstone", StringComparison.OrdinalIgnoreCase) >= 0)
        //            {
        //                Plugin.Log.LogInfo($"[UI-Scan] Agent child: GO={gn}, Type={tn}");
        //            }
        //        }
        //    }

        //    // Scan all canvases
        //    foreach (var canvas in GameObject.FindObjectsOfType<Canvas>(true))
        //    {
        //        Plugin.Log.LogInfo($"Canvas: {canvas.gameObject.name}");
        //        foreach (var c in canvas.GetComponentsInChildren<Component>(true))
        //        {
        //            var tn = c.GetType().FullName;
        //            var gn = c.gameObject.name;
        //            if (tn.IndexOf("Panel", StringComparison.OrdinalIgnoreCase) >= 0 ||
        //                gn.IndexOf("Hearthstone", StringComparison.OrdinalIgnoreCase) >= 0)
        //            {
        //                Plugin.Log.LogInfo($"[UI-Scan] Canvas child: GO={gn}, Type={tn}");
        //            }
        //        }
        //    }

        //    Plugin.Log.LogInfo("##############################################");
        //}

        [HarmonyPostfix]
        [HarmonyPatch(typeof(StorageInteraction), "_OnStartSession")]
        public static void Postfix(StorageInteraction __instance, InteractionSession session)
        {
            var rootGo = __instance.gameObject;
                Plugin.Log.LogInfo($"[StorageInteraction] Interacting with: {rootGo?.name}");
            if (rootGo == null
                || (!rootGo.name.Contains("Menu/Deposit/ActivationInteraction")
                    && !rootGo.name.Contains("StorageJotun")))
            {
                Plugin.Log.LogInfo($"[StorageInteraction] Skipping non-OdinStone panel: {rootGo?.name}");
                return;
            }

            //foreach (var comp in __instance.gameObject.GetComponentsInChildren<Component>(true))
            //{
            //    Plugin.Log.LogInfo($"Component: {comp.GetType().FullName}, GO={comp.gameObject.name}");
            //}

            foreach (var comp in __instance.gameObject.GetComponents<Component>())
            {
                Plugin.Log.LogInfo($"Component type: {comp.GetType().FullName}, GO={comp.gameObject.name}");
            }


            if(PluginSettingsManager.Toggle_AutoFillOdinStone.Value == false)
            {
                Plugin.Log.LogInfo($"[Patch] Auto-fill Odin Stone is disabled in config.");
                return;
            }

            var container = __instance.Container;
            if (container == null) return;

            // Build lookup of ItemInfo by name
            var itemInfoSO = new Dictionary<string, ItemInfo>();
            foreach (var item in Resources.FindObjectsOfTypeAll<ItemInfo>())
                if (!itemInfoSO.ContainsKey(item.name))
                    itemInfoSO.Add(item.name, item);

            // Eye of Odin top-up (limit 5)
            ItemInfo eyeInfo = itemInfoSO.GetValueOrDefault("Item_Magic_EyeOfOdin");
            if (eyeInfo != null)
            {
                int existingEye = 0;
                var eyeItems = new Il2CppSystem.Collections.Generic.List<Item>();
                container.GetItemsToList(eyeItems);
                foreach (var it in eyeItems)
                    if (it.info == eyeInfo)
                        existingEye += it.count;

                int toAdd = Math.Max(0, 5 - existingEye);
                while (toAdd-- > 0)
                {
                    var newItem = eyeInfo.CreateItem();
                    container.AddItem(newItem, 1);
                    container.OnItemCountChanged?.Invoke(newItem);
                }
                Plugin.Log.LogInfo($"[Patch] EyeOfOdin topped up to 5 (existing={existingEye}).");
            }

            //// Jotun Glass Shards normalize to 5 stacks of 30
            //ItemInfo shardInfo = itemInfoSO.GetValueOrDefault("Item_Magic_JotunGlassShards");
            //if (shardInfo != null)
            //{
            //    // Remove existing shards if needed
            //    var shardItems = new Il2CppSystem.Collections.Generic.List<Item>();
            //    container.GetItemsToList(shardItems);
            //    if (shardItems.Count < 150)
            //    {
            //        foreach (var it in shardItems)
            //            if (it.info == shardInfo)
            //                container.RemoveItem(it, it.count);

            //        // Add back 5 stacks of 30
            //        for (int i = 0; i < 5; i++)
            //        {
            //            var newItem = shardInfo.CreateItem();
            //            container.AddItem(newItem, 30);
            //            container.OnItemCountChanged?.Invoke(newItem);
            //        }
            //    }

            //    Plugin.Log.LogInfo("[Patch] JotunGlassShards normalized to 5 stacks of 30 (150 total).");
            //}

            Plugin.Log.LogInfo($"[Patch] Scanning UI under StorageInteraction root: {rootGo.name}");

            var buttons = rootGo.GetComponentsInChildren<UnityEngine.UI.Button>(true);
            if (buttons.Length == 0)
            {
                Plugin.Log.LogInfo("[Patch] No buttons found under StorageInteraction root.");
            }
            else
            {
                foreach (var btn in buttons)
                {
                    var textComp = btn.GetComponentInChildren<UnityEngine.UI.Text>(true);
                    var text = textComp?.text;
                    Plugin.Log.LogInfo($"[Patch] Button: GO={btn.gameObject.name}, Text={text}");

                    if (!string.IsNullOrEmpty(text) &&
                        text.IndexOf("Summon", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        btn.interactable = true;
                        Plugin.Log.LogInfo("[Patch] Summon button forced enabled.");
                    }
                }
            }



        }

        [HarmonyPatch(typeof(StorageInteraction), "_OnFinishSession")]
        [HarmonyPostfix]
        public static void OnFinishSessionPostfix(StorageInteraction __instance, InteractionSession s, InteractionSessionState reason)
        {
            Plugin.Log.LogInfo($"[OnFinishSessionPostfix] StorageInteraction Reason={reason}");
        }

    }
}