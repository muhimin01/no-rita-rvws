using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

using RITA_RVWS.Patches;

namespace RITA_RVWS
{
	[BepInPlugin(RITAInfo.PLUGIN_GUID, RITAInfo.PLUGIN_DISPLAY, RITAInfo.PLUGIN_VERSION)]

	[BepInDependency(RITAInfo.BEPINEX_CONFIG_MANAGER, BepInDependency.DependencyFlags.SoftDependency)]
	[BepInIncompatibility("com.nikkorap.WSOYappinator")]
	[BepInIncompatibility("com.JUSTJ7780.globalsoundreplacerno")]

	public class RITA: BaseUnityPlugin
	{
		internal static RITA Instance { get; private set; } = null!;
		internal static ManualLogSource Log = null!;
		private Harmony _harmony = null!;

		private void Awake()
		{
			Instance = this;

			Log = BepInEx.Logging.Logger.CreateLogSource(RITAInfo.PLUGIN_NAME);

			// Initialize Configuration Settings
			Configuration.InitConfig(Config);
			Configuration.RITAEnabled.SettingChanged += OnRITAToggle;
			Configuration.SetFactionSettingsState(Configuration.RITAEnabled.Value); // Set initial state based on the value RITAEnabled on game launch
			if (!Chainloader.PluginInfos.ContainsKey(RITAInfo.BEPINEX_CONFIG_MANAGER))
				Log.LogInfo("BepInEx Configuration Manager not installed. Recommend install to access RITA settings in-game.");

			// Load Asset Bundle
			BundleLoader.LoadBundle(System.IO.Path.GetDirectoryName(Info.Location));

			// Apply all Harmony patches
			_harmony = new Harmony(RITAInfo.PLUGIN_GUID);
			_harmony.PatchAll();
			//Log.LogDebug($"[Awake] Harmony patches applied: {_harmony.GetPatchedMethods().Count()}");

			SceneManager.sceneLoaded += OnSceneLoaded;
			SceneManager.sceneUnloaded += OnSceneUnloaded;

			Log.LogInfo("[Awake] RITA Initialized");
		}

		private void OnDestroy()
		{
			//Log.LogDebug("[OnDestroy] Triggered");

			try
			{
				StopAllCoroutines();
				_harmony.UnpatchSelf();
				//Log.LogDebug("[OnDestroy] Harmony patches unapplied");
			}
			catch (Exception ex)
			{
				Log.LogError(ex);
			}
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			//Log.LogDebug($"[OnSceneLoaded] Triggered");
			PlayerPatch.currentFaction = null;
		}

		private void OnSceneUnloaded(Scene scene)
		{
			//Log.LogDebug($"[OnSceneUnloaded] Triggered");
			StopAllCoroutines();
			PlayerPatch.currentFaction = null;
		}

		private void OnRITAToggle(object sender, EventArgs e)
		{
			Configuration.SetFactionSettingsState(Configuration.RITAEnabled.Value);
			//Log.LogDebug($"[OnRITAToggle] RITA {(Configuration.RITAEnabled.Value ? "enabled" : "disabled")}");
		}

		internal static bool CheckFaction()
		{
			//Log.LogDebug("[CheckFaction] Triggered");

			string? currentFaction = PlayerPatch.currentFaction;
			//Log.LogDebug($"[CheckFaction] Current faction: {currentFaction}");

			if (currentFaction == null)
			{
				//Log.LogDebug("[CheckFaction] Skipped: currentFaction is null — aircraft not yet selected");
				return false;
			}

			// Check for official factions
			if (Configuration.OfficialFactions.TryGetValue(currentFaction, out ConfigEntry<bool> factionEntry))
			{
				//Log.LogDebug($"[CheckFaction] Official faction matched: {currentFaction}, Enabled: {factionEntry.Value}");
				return factionEntry.Value;
			}

			// Check for custom factions
			if (Configuration.RITAFactionCustom.Value)
			{
				//Log.LogDebug($"[CheckFaction] Custom faction matched: {currentFaction}");
				return true;
			}

			//Log.LogDebug($"[CheckFaction] No faction matched: {currentFaction}");
			return false;
		}

		// Restore the original AudioClip on an AudioSource after the RITA clip finishes playing.
		internal IEnumerator RestoreClipAfterPlay(AudioSource source, AudioClip noClip, AudioClip ritaClip)
		{
			AudioSource tempSource = source.gameObject.AddComponent<AudioSource>();

			// Copy all settings from the original source
			JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(source), tempSource);

			// Override exceptions
			tempSource.loop = false;
			tempSource.playOnAwake = false;

			// Restore the original clip immediately so subsequent Play() calls are unaffected
			source.clip = noClip;

			// Play the replacement on the temporary source
			tempSource.clip = ritaClip;
			tempSource.Play();

			yield return new WaitForSeconds(ritaClip.length);

			if (tempSource != null)
				Destroy(tempSource);
		}

		// Log AudioClips for debugging
		internal static void LogClips()
		{
			AudioClip[] clips = Resources.FindObjectsOfTypeAll<AudioClip>();
			foreach (var clip in clips)
			{
				Log.LogDebug($"[LogClips] Found AudioClip in Resources: {clip.name}");
			}
		}
	}
}
