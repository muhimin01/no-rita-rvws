using System.Diagnostics;

namespace RITA_RVWS
{
	internal static class RITADebug
	{
		[Conditional("DEBUG")]
		internal static void Log(string message) => RITA.Log.LogDebug(message);
	}
}
