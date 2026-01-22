using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace MyBepInExMod
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class Plugin : BasePlugin
    {
        public const string GUID = "com.user.mybepinexmod";
        public const string NAME = "MyBepInExMod";
        public const string VERSION = "1.0.0";

        public override void Load()
        {
            Log.LogInfo($"Plugin {GUID} is loaded!");
        }
    }
}
