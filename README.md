# MyBepInExMod

A BepInEx (IL2CPP) mod for *Sons of The Forest*.

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [BepInEx 6 (IL2CPP) for Sons of The Forest](https://github.com/BepInEx/BepInEx)

## Project Structure

- `MyBepInExMod/` - Source code for the mod.
- `MyBepInExMod/Plugin.cs` - Main plugin entry point.

## Build Instructions

1. Ensure you have the .NET 6 SDK installed.
2. The project is configured to use BepInEx NuGet packages from the BepInEx feed (configured in `nuget.config`).
3. Local Unity assemblies are referenced from the standard r2modman profile path. If your path differs, you may need to update the `<HintPath>` in `MyBepInExMod/MyBepInExMod.csproj`.

```xml
<Reference Include="UnityEngine">
  <HintPath>C:\Users\ruan9\AppData\Roaming\r2modmanPlus-local\SonsOfTheForest\profiles\test\BepInEx\unity-libs\UnityEngine.dll</HintPath>
</Reference>
```

4. Run the build command:
   ```powershell
   dotnet build MyBepInExMod/MyBepInExMod.csproj
   ```

## Development

The mod uses `BepInEx.Unity.IL2CPP` v6.
The main class inherits from `BasePlugin` instead of `BaseUnityPlugin` (which is for Mono).

```csharp
[BepInPlugin(GUID, NAME, VERSION)]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        Log.LogInfo($"Plugin {GUID} is loaded!");
    }
}
```
