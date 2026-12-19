using HarmonyLib;
using OWML.Common;
using OWML.ModHelper;
using System.Reflection;

namespace NoGhostSleep;

public class NoGhostSleep : ModBehaviour
{
	public static NoGhostSleep Instance;

	public void Awake()
	{
		Instance = this;
	}

	public void Start()
	{
		ModHelper.Console.WriteLine($"{nameof(NoGhostSleep)} is ready!", MessageType.Success);

		new Harmony("SplasBoi.NoGhostSleep").PatchAll(Assembly.GetExecutingAssembly());
	}
}

