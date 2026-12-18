// Audio related Harmony patches
using HarmonyLib;
using System;
using UnityEngine;

namespace RITA_RVWS.Patches
{
	internal static class AudioPatch
	{
		private static bool TryGetActiveReplacement(AudioClip? clip, AudioSource source, string caller, out AudioClip ritaClip)
		{
			ritaClip = null!;

			if (clip == null)
			{
				//RITA.Log.LogDebug($"[{caller}] Skipped: clip is null (source '{source.name}')");
				return false;
			}

			if (!AudioMap.TryGetReplacement(clip, out ritaClip))
			{
				//RITA.Log.LogDebug($"[{caller}] Incoming '{clip.name}' on '{source.name}': no replacement");
				return false;
			}

			// From here on the clip is one we map
			if (!Configuration.RITAEnabled.Value)
			{
				//RITA.Log.LogDebug($"[{caller}] Skipped '{clip.name}' on '{source.name}': mod is disabled");
				return false;
			}

			if (!RITA.CheckFaction())
			{
				//RITA.Log.LogDebug($"[{caller}] Skipped '{clip.name}' on '{source.name}': RITA not enabled for current player faction");
				return false;
			}

			return true;
		}

		[HarmonyPatch(typeof(AudioSource), nameof(AudioSource.Play), new Type[] { })]
		internal static class PatchAudioSourcePlay
		{
			// Returning false skips the original Play()
			private static bool Prefix(AudioSource __instance)
			{
				if (!TryGetActiveReplacement(__instance.clip, __instance, "Play", out AudioClip ritaClip))
					return true;

				// PlayOneShot can't loop, so leave looping sources alone
				if (__instance.loop)
				{
					//RITA.Log.LogDebug($"[Play] Skipped '{__instance.clip.name}' on '{__instance.name}': source is looping");
					return true;
				}

				//RITA.Log.LogDebug($"[Play] Replacing: '{__instance.clip.name}' => '{ritaClip.name}' on '{__instance.name}'");

				__instance.PlayOneShot(ritaClip);
				return false;
			}
		}

		[HarmonyPatch(typeof(AudioSource), nameof(AudioSource.PlayOneShot), new Type[] { typeof(AudioClip) })]
		internal static class PatchAudioSourcePlayOneShot
		{
			private static void Prefix(AudioSource __instance, ref AudioClip clip)
			{
				if (!TryGetActiveReplacement(clip, __instance, "PlayOneShot", out AudioClip ritaClip))
					return;

				//RITA.Log.LogDebug($"[PlayOneShot] Replacing: '{clip.name}' => '{ritaClip.name}' on '{__instance.name}'");
				clip = ritaClip;
			}
		}

		[HarmonyPatch(typeof(AudioSource), nameof(AudioSource.PlayOneShot), new Type[] { typeof(AudioClip), typeof(float) })]
		internal static class PatchAudioSourcePlayOneShotVolume
		{
			private static void Prefix(AudioSource __instance, ref AudioClip clip)
			{
				if (!TryGetActiveReplacement(clip, __instance, "PlayOneShotVolume", out AudioClip ritaClip))
					return;

				//RITA.Log.LogDebug($"[PlayOneShotVolume] Replacing: '{clip.name}' => '{ritaClip.name}' on '{__instance.name}'");
				clip = ritaClip;
			}
		}
	}
}
