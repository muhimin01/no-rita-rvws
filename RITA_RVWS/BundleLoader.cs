// Loads RITA's asset bundle
using BepInEx;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RITA_RVWS
{
	internal static class BundleLoader
	{
		internal static void LoadBundle(string pluginDir)
		{
			const string assetBundle = "rita_rvws.assetbundle";
			try
			{
				string[] found = Directory.GetFiles(pluginDir, assetBundle, SearchOption.AllDirectories);
				if (found.Length == 0)
				{
					RITA.Log.LogError($"[LoadBundle] {assetBundle} not found under {pluginDir}");
					return;
				}

				AssetBundle bundle = AssetBundle.LoadFromFile(found[0]);
				if (bundle == null)
				{
					RITA.Log.LogError($"[LoadBundle] Failed to load {found[0]}");
					return;
				}
				LoadAssets(bundle);
			}
			catch (Exception ex)
			{
				RITA.Log.LogError($"[LoadBundle] Exception: {ex}");
			}
		}

		internal static void LoadAssets(AssetBundle bundle)
		{
			//RITA.Log.LogDebug("[LoadAssets] Loading assets...");

			// Load AudioClips from AssetBundle
			Dictionary<string, AudioClip> bundleClips = new Dictionary<string, AudioClip>();
			foreach (AudioClip clip in bundle.LoadAllAssets<AudioClip>())
			{
				if (clip.loadState != AudioDataLoadState.Loaded)
				{
					clip.LoadAudioData();
					//RITA.Log.LogDebug($"[LoadAssets] Loading: {clip.name}, State: {clip.loadState}");
				}

				bundleClips[clip.name] = clip;
			}

			// Map AudioClips
			foreach (var clip in AudioMap.ClipMap)
			{
				string noClip = clip.Key;
				string ritaClip = clip.Value;

				if (bundleClips.TryGetValue(ritaClip, out AudioClip replacement))
				{
					AudioMap._ritaClips[noClip] = replacement;
					//RITA.Log.LogDebug($"[LoadAssets] Mapped: {noClip} => {ritaClip}");
				}
				else
				{
					RITA.Log.LogError($"[LoadAssets] {ritaClip} not found, (expected for {noClip})");
				}
			}

			// Prevent clip overwrites
			AudioMap.MarkReplacementsAsIgnored();

			// Unload AssetBundle from memory
			bundle.Unload(false);

			//RITA.Log.LogDebug($"[LoadAssets] Replacements count after load: {AudioMap._ritaClips.Count}");
		}
	}
}
