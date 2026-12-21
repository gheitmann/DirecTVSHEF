# DirecTV SHEF IP Control 1.2.0.999 for MediaPortal 1.39 TV Server

Port of the DirecTV SHEF IP Control TV Server plugin (author marirs/ajp8164, version 1.2.0.0) to MediaPortal 1.39 TV Server / .NET Framework 4.7.2. Source is the original C# source shipped in the upstream 1.2 distribution package.

## Status

| Item | Value |
|---|---|
| Version | 1.2.0.999 |
| Installer | `DirecTVSHEFPluginSetup_v1.2.0.999.exe` (NSIS) |
| Target | AnyCPU, .NET 4.7.2, TV Server 1.39 |
| Build | 0 errors |
| Smoke test | Plugin loads against 1.39 TV Server DLLs; `CompatibleVersion(1.39.0.0, 1.1.8.0)`; `IsPluginCompatible=True`; setup section tabs `DirecTV SHEF`, `Receiver Setup` |
| Plugin destination | `MediaPortal TV Server\plugins\DirecTV_SHEF.dll` |

## Changes from upstream

- Clean MSBuild 15 project targeting .NET Framework 4.7.2 and installed TV Server 1.39 assemblies.
- `CompatibleVersion` updated to `1.39.0.0` with minimum `1.1.8.0`; version raised to `1.2.0.999`.
- No plugin logic changes: SHEF HTTP commands (`poweron`, `poweroff`, `tv/tune`) and receiver card mapping are unchanged.
