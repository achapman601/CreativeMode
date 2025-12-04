//using CreativeMode;
//using HarmonyLib;
//using SSSGame;
//using SSSGame.Network;

//[HarmonyPatch(typeof(NetworkHittable))]
//public class NetworkHittablePatch
//{
//    //[HarmonyPostfix]
//    //[HarmonyPatch(nameof(BuildSite.UpdateLayerProgress))]
//    //static void UpdateLayerProgressPostfix(ref int currentLayer, ref float progress)
//    //{
//    //    // Force progress to full every time it’s updated
//    //    progress = 1.0f;
//    //    Plugin.Log.LogInfo($"[PATCH] BuildSite instantly completed: layer={currentLayer}, progress={progress}");
//    //}


//    [HarmonyPrefix]
//    [HarmonyPatch(nameof(NetworkHittable.Hit))]
//    static void HitPrefix(ref NetworkHittable.HitInfo hitInfo, bool excludeSelf, object authority, object targetPlayer)
//    {

//        Plugin.Log.LogInfo($"[PATCH] Hit called: " +
//            $"damage={hitInfo.damage}, weaponID={hitInfo.weaponID}, flags={hitInfo.flags}, " +
//            $"dealer={hitInfo.damageDealer}, pos={hitInfo.position}, dir={hitInfo.direction}, " +
//            $"excludeSelf={excludeSelf}, authority={authority}, player={targetPlayer}");
//    }

//    //[HarmonyPostfix]
//    //[HarmonyPatch(nameof(NetworkHittable.Hit))]
//    //static void HitPostfix(ref NetworkHittable.HitInfo hitInfo, bool excludeSelf, object authority, object targetPlayer)
//    //{
//    //    // Force the final damage value after the game calculates it
//    //    hitInfo.damage = 9999f;

//    //    Plugin.Log.LogInfo($"[PATCH] Postfix override: damage={hitInfo.damage}, weaponID={hitInfo.weaponID}, flags={hitInfo.flags}");
//    //}


//    [HarmonyPrefix]
//    [HarmonyPatch(nameof(NetworkHittable.HitStateAuthority))]
//    static void HitStateAuthorityPrefix(ref NetworkHittable.HitInfo hitInfo, bool excludeSelf, object authority)
//    {
//        Plugin.Log.LogInfo($"[PATCH] HitStateAuthority called: " +
//            $"damage={hitInfo.damage}, weaponID={hitInfo.weaponID}, flags={hitInfo.flags}, " +
//            $"dealer={hitInfo.damageDealer}, pos={hitInfo.position}, dir={hitInfo.direction}, " +
//            $"excludeSelf={excludeSelf}, authority={authority}");
//    }
//}