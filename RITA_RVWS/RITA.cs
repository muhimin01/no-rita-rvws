using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RITA_RVWS
{
	[BepInPlugin(RITAInfo.PLUGIN_GUID, RITAInfo.PLUGIN_DISPLAY, RITAInfo.PLUGIN_VERSION)]

	[BepInDependency(RITAInfo.BEPINEX_CONFIG_MANAGER, BepInDependency.DependencyFlags.SoftDependency)]

	public class RITA: BaseUnityPlugin
	{
		internal static RITA Instance { get; private set; } = null!;
		internal static ManualLogSource Log = null!;
		private Harmony _harmony = null!;

		private static readonly HashSet<string> _customFactions = new HashSet<string>();

		private void Awake()
		{
			Instance = this;

			Log = BepInEx.Logging.Logger.CreateLogSource(RITAInfo.PLUGIN_NAME);

			// Initialize Configuration Settings
			Configuration.InitConfig(Config);
			Configuration.RITAEnabled.SettingChanged += OnRITAToggle;
			Configuration.RITAFactionBDF.SettingChanged += OnRITAFactionToggle;
			Configuration.RITAFactionPALA.SettingChanged += OnRITAFactionToggle;
			Configuration.RITAFactionCustom.SettingChanged += OnRITAFactionToggle;
			Configuration.SetFactionSettingsState(Configuration.RITAEnabled.Value); // Set initial state based on the value RITAEnabled on game launch
			if (!Chainloader.PluginInfos.ContainsKey(RITAInfo.BEPINEX_CONFIG_MANAGER))
				Log.LogInfo("BepInEx Configuration Manager not installed. Recommend install to access RITA settings in-game.");

			// Load Asset Bundle
			BundleLoader.LoadBundle(System.IO.Path.GetDirectoryName(Info.Location));

			// Apply all Harmony patches
			_harmony = new Harmony(RITAInfo.PLUGIN_GUID);
			_harmony.PatchAll();
			RITADebug.Log($"[Awake] Harmony patches applied: {_harmony.GetPatchedMethods().Count()}");

			Log.LogInfo("[Awake] RITA Initialized");
		}

		private void OnDestroy()
		{
			RITADebug.Log("[OnDestroy] Triggered");

			try
			{
				// Unbind SettingChanged events
				Configuration.RITAEnabled.SettingChanged -= OnRITAToggle;
				Configuration.RITAFactionBDF.SettingChanged -= OnRITAFactionToggle;
				Configuration.RITAFactionPALA.SettingChanged -= OnRITAFactionToggle;
				Configuration.RITAFactionCustom.SettingChanged -= OnRITAFactionToggle;

				// Unapply Harmony patches
				_harmony.UnpatchSelf();
			}
			catch (Exception ex)
			{
				Log.LogError(ex);
			}
		}

		private void OnRITAToggle(object sender, EventArgs e)
		{
			Configuration.SetFactionSettingsState(Configuration.RITAEnabled.Value);
			RITADebug.Log($"[OnRITAToggle] RITA {(Configuration.RITAEnabled.Value ? "enabled" : "disabled")}");
		}

		private void OnRITAFactionToggle(object sender, EventArgs e)
		{
			var setting = (ConfigEntry<bool>) sender;
			string factionName = setting.Definition.Key;
			RITADebug.Log($"[OnRITAFactionToggle] {factionName} {(setting.Value ? "enabled" : "disabled")}");
		}

		internal static bool CheckFaction()
		{
			RITADebug.Log("[CheckFaction] Triggered");

			if (!GameManager.GetLocalHQ(out FactionHQ currentPlayerFaction))
				return false;

			string currentFaction = currentPlayerFaction.name;
			RITADebug.Log($"[CheckFaction] Current faction: {currentFaction}");

			// Check for official factions
			if (Configuration.OfficialFactions.TryGetValue(currentFaction, out ConfigEntry<bool> isCurrentFaction))
				return isCurrentFaction.Value;

			// Add to custom faction if not in official factions list
			if (_customFactions.Add(currentFaction))
				Log.LogDebug($"[CheckFaction] Treating '{currentFaction}' as a custom faction");

			return Configuration.RITAFactionCustom.Value;
		}
	}
}
