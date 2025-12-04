using CreativeMode;
using SSSGame;
using SSSGame.Combat;
using SSSGame.Network;
using UnityEngine;

internal static class BuildSiteHelpers
{
    public static BuildSite FindNearbyBuildSite(Transform playerTransform, float maxDistanceMeters = 5f)
    {
        Collider[] colliders = Physics.OverlapSphere(playerTransform.position, maxDistanceMeters);

        foreach (var col in colliders)
        {
            var buildSite = col.GetComponentInParent<BuildSite>();
            if (buildSite != null && !col.transform.IsChildOf(playerTransform))
                return buildSite;
        }

        return null;
    }

    //public static void SimulateHammerBuild(BuildSite buildSite)
    //{
    //    if (buildSite == null)
    //    {
    //        Plugin.Log.LogInfo("No BuildSite nearby.");
    //        return;
    //    }

    //    var hittable = buildSite.hittable;
    //    if (hittable == null)
    //    {
    //        Plugin.Log.LogInfo("BuildSite has no NetworkHittable.");
    //        return;
    //    }

    //    // Construct a HitInfo similar to what your patch logged
    //    var hitInfo = new NetworkHittable.HitInfo
    //    {
    //        damage = 0.365f,
    //        position = Vector3.zero,   // matches your log
    //        direction = Vector3.zero,  // matches your log
    //        damageDealer = default,    // TODO: set to player’s NetworkId
    //        weaponID = 0,              // hammer ID (from your log)
    //        flags = 0                  // no flags in your log
    //    };

    //    Plugin.Log.LogInfo($"[HOTKEY] Simulating hammer hit on BuildSite layer {buildSite.GetCurrentLayerIndex()}");

    //    // Call the hittable with the full signature
    //    var runner = UnityEngine.Object.FindObjectOfType<Fusion.NetworkRunner>();
    //    var playerRef = runner != null ? runner.LocalPlayer : default;

    //    hittable.Hit(ref hitInfo, false, null, playerRef);
    //}
}