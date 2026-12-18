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
				RITADebug.Log($"[{caller}] Skipped: clip is null (source '{source.name}')");
				return false;
			}

			if (!AudioMap.TryGetReplacement(clip, out ritaClip))
			{
				RITADebug.Log($"[{caller}] Incoming '{clip.name}' on '{source.name}': no replacement");
				return false;
			}

			if (!Configuration.RITAEnabled.Value)
			{
				RITADebug.Log($"[{caller}] Skipped '{clip.name}' on '{source.name}': mod is disabled");
				return false;
			}

			if (!RITA.CheckFaction())
			{
				RITADebug.Log($"[{caller}] Skipped '{clip.name}' on '{source.name}': RITA not enabled for current player faction");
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

				if (__instance.loop)
				{
					RITADebug.Log($"[Play] Skipped '{__instance.clip.name}' on '{__instance.name}': source is looping");
					return true;
				}

				RITADebug.Log($"[Play] Replacing: '{__instance.clip.name}' => '{ritaClip.name}' on '{__instance.name}'");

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

				RITADebug.Log($"[PlayOneShot] Replacing: '{clip.name}' => '{ritaClip.name}' on '{__instance.name}'");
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

				RITADebug.Log($"[PlayOneShotVolume] Replacing: '{clip.name}' => '{ritaClip.name}' on '{__instance.name}'");
				clip = ritaClip;
			}
		}
	}
}
