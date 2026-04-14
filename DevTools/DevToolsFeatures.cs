using HarmonyLib;
using UnityEngine;
using GameNetcodeStuff;

namespace DevTools
{
    public class DevToolsFeatures
    {
        public static bool InfiniteStaminaEnabled { get; private set; } = false;
        public static bool GodModeEnabled { get; private set; } = false;

        public static void SetInfiniteStamina(bool enabled)
        {
            InfiniteStaminaEnabled = enabled;
            DevToolsPlugin.Logger.LogInfo($"Infinite Stamina: {enabled}");
        }

        public static void SetGodMode(bool enabled)
        {
            GodModeEnabled = enabled;
            DevToolsPlugin.Logger.LogInfo($"God Mode: {enabled}");
        }

        public static void SpawnItem()
        {
            try
            {
                // Get player
                PlayerControllerB player = GameNetworkManager.Instance?.localPlayerController;
                if (player == null)
                {
                    DevToolsPlugin.Logger.LogWarning("Could not find local player!");
                    return;
                }

                // Spawn a flashlight in front of player
                Vector3 spawnPos = player.gameObject.transform.position + player.gameObject.transform.forward * 2f;

                // Note: This is a simplified example. You'll need to find the actual item prefab in the game
                DevToolsPlugin.Logger.LogInfo($"Spawning item at position: {spawnPos}");
                
                // Placeholder message
                HUDManager hudManager = HUDManager.Instance;
                if (hudManager != null)
                {
                    hudManager.UseItemBatteryUI.enabled = false;
                }
            }
            catch (System.Exception ex)
            {
                DevToolsPlugin.Logger.LogError($"Error spawning item: {ex}");
            }
        }
    }

    // Patches for infinite stamina
    [HarmonyPatch(typeof(PlayerControllerB), "Update")]
    public class PlayerStaminaPatch
    {
        [HarmonyPostfix]
        public static void Postfix(PlayerControllerB __instance)
        {
            if (!DevToolsFeatures.InfiniteStaminaEnabled) return;

            __instance.sprintMeter = 1f;
        }
    }

    // Patches for god mode
    [HarmonyPatch(typeof(PlayerControllerB), "DamagePlayer")]
    public class GodModePatch
    {
        [HarmonyPrefix]
        public static bool Prefix(PlayerControllerB __instance, int damageNumber)
        {
            if (!DevToolsFeatures.GodModeEnabled) return true;

            // Prevent damage
            DevToolsPlugin.Logger.LogInfo("God Mode: Damage prevented!");
            return false;
        }
    }
}
