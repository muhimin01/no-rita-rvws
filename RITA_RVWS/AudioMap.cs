// Stores and maps audio files
using System.Collections.Generic;
using UnityEngine;

namespace RITA_RVWS
{
	internal static class AudioMap
	{
		internal static Dictionary<string, AudioClip> _ritaClips = new Dictionary<string, AudioClip>();
		private static readonly Dictionary<int, AudioClip?> _lookup = new Dictionary<int, AudioClip?>();

		internal static readonly Dictionary<string, string> ClipMap = new Dictionary<string, string>
		{
			{ "eject1", "warnEject" },
			{ "raisegear1", "warnGear" },
			{ "lowerGearJennifer", "warnGearLower" },
			{ "stall1", "warnAOA" },
			{ "VRSJennifer", "warnVRS" },
			{ "overSpeedJennifer", "warnSpeed" },
			{ "lowFuel", "warnFuel" },
			{ "terrain", "warnPullUp" },
			{ "engineFire", "engineFire" },
			{ "engine1Fire", "engineFire1" },
			{ "engine2Fire", "engineFire2" },
			{ "engine3Fire", "engineFire3" },
			{ "engine4Fire", "engineFire4" },
			{ "mainRotorDamageJennifer", "rotorFailureMain" },
			{ "tailRotorFailureJennifer", "rotorFailureTail" },
			{ "frontLeftEngineFailureJennifer", "engineFailureFrontLeft" },
			{ "frontRightEngineFailureJennifer", "engineFailureFrontRight" },
			{ "rearLeftEngineFailureJennifer", "engineFailureRearLeft" },
			{ "reaRightEngineFailureJennifer", "engineFailureRearRight" },
			{ "leftEngineFailureJennifer", "engineFailureLeft" },
			{ "leftEngineFire", "engineFireLeft" },
			{ "leftFanFailureJennifer", "rotorFailureLeft" },
			{ "leftPropStrike", "rotorFailureLeft" },
			{ "rightEngineFailureJennifer", "engineFailureRight" },
			{ "rightEngineFire", "engineFireRight" },
			{ "rightFanFailureJennifer", "rotorFailureRight" },
			{ "rightPropStrike", "rotorFailureRight" },
		};

		internal static void MarkReplacementsAsIgnored()
		{
			foreach (AudioClip replacement in _ritaClips.Values)
				_lookup[replacement.GetInstanceID()] = null;
		}

		internal static bool TryGetReplacement(AudioClip clip, out AudioClip replacement)
		{
			int id = clip.GetInstanceID();

			if (!_lookup.TryGetValue(id, out AudioClip? cached))
			{
				_ritaClips.TryGetValue(clip.name, out AudioClip? found);
				cached = found;
				_lookup[id] = cached;
			}

			replacement = cached!;
			return cached != null;
		}
	}
}
