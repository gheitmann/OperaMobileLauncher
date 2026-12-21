# Opera Mobile Launcher 0.4.0.999 for MediaPortal 1.39

Port of Opera Mobile Launcher (SourceForge `mp-plugins` SVN `OperaMobileLauncher`, author Dragy) to MediaPortal 1.39 / .NET Framework 4.7.2. The package bundles the original Opera Mobile Emulator files from the upstream 0.3 MPE1 alongside the rebuilt plugin.

## Status

| Item | Value |
|---|---|
| Version | 0.4.0.999 |
| Package | `OperaMobileLauncher-0.4.0.999.mpe1` (135 files, 18,966,968 bytes) |
| Target | AnyCPU, .NET 4.7.2, MediaPortal 1.39 |
| Build | 0 errors |
| Runtime | MediaPortal 1.39 x64 loads `OperaMobileLauncher.dll` 0.4.0.999, initializes window 156778 with the new Titan skin, and starts the configured external executable (verified with a test stub) |
| MPE1 probe | Preflight PASS; install/uninstall probe OK (0 leftovers) |
| Extension GUID | `5894e835-41fc-4fbe-887e-87ac4740273b` |

## Changes from upstream

- Clean MSBuild 15 project targeting .NET Framework 4.7.2 / MediaPortal 1.39; `CompatibleVersion` set to `1.39.0.0` with minimum `1.1.7.0`; version raised to `0.4.0.999`.
- Added a 1920x1080 Titan skin `OperaMobile.xml` (window 156778).
- Package includes the upstream Opera Mobile Emulator files and the original StreamedMP skin file; plugin DLL rebuilt from source.
