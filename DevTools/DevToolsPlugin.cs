using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace DevTools
{
    [BepInPlugin("com.devtools.lethal", "Dev Tools", "1.0.0")]
    [BepInDependency("evaisa.lethallib", BepInDependency.DependencyFlags.SoftDependency)]
    public class DevToolsPlugin : BaseUnityPlugin
    {
        public static DevToolsPlugin Instance { get; private set; }
        public static ManualLogSource Logger { get; private set; }
        
        private Harmony harmony;
        private DevToolsUI devToolsUI;
        private bool guiEnabled = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Logger = base.Logger;

            Logger.LogInfo("DevTools mod loaded!");

            // Apply Harmony patches
            harmony = new Harmony("com.devtools.lethal");
            try
            {
                harmony.PatchAll();
                Logger.LogInfo("Harmony patches applied successfully!");
            }
            catch (System.Exception ex)
            {
                Logger.LogError($"Failed to apply Harmony patches: {ex}");
            }

            // Create UI
            gameObject.AddComponent<DevToolsUI>();
            Logger.LogInfo("DevTools UI initialized!");

            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (harmony != null)
            {
                harmony.UnpatchAll("com.devtools.lethal");
            }
        }

        private void Update()
        {
            // Toggle UI with Home key
            if (Input.GetKeyDown(KeyCode.Home))
            {
                guiEnabled = !guiEnabled;
                if (devToolsUI != null)
                {
                    devToolsUI.SetUIActive(guiEnabled);
                }
            }
        }
    }
}
