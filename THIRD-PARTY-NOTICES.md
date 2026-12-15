# Third-Party Notices

This document describes third-party software used by `OPNX.UI.WPF` that is subject to separate license terms.

The OPNX source-available license applies only to OPNX-owned code in this repository. Third-party packages, native runtimes, notices, and attribution materials included in or used by this repository remain subject to their own license terms and attribution requirements.

## Scope

This notice covers the third-party components currently referenced or used by this repository, including:

- direct NuGet package references used by OPNX.UI.WPF
- OPNX.Lib, which is used as the OPNX platform infrastructure dependency
- selected native runtime components that OPNX.UI.WPF can interoperate with, but does not license or provide under the OPNX license

Users who redistribute, package, or deploy software based on OPNX.UI.WPF are responsible for reviewing the exact dependency graph, OPNX.Lib version, and native binaries they ship.

## OPNX Platform Dependency

## OPNX.Lib

- Component: `OPNX.Lib`
- Package-mode version: `0.1.0-preview.20261215.1` (published on NuGet.org); Dev solutions use sibling source projects
- Project: [https://github.com/OPNXLabs/opnx-lib](https://github.com/OPNXLabs/opnx-lib)
- License: OPNX source-available license for learning, evaluation, research, testing, and non-commercial use
- Usage: common platform, networking, media, data, and streaming infrastructure used by `OPNX.UI.WPF`

Important notes:

- During local development, `OPNX.UI.WPF` may reference local OPNX.Lib projects.
- Package builds may reference the configured OPNX.Lib package version.
- OPNX.Lib has its own license, third-party notices, and transitive dependencies.
- Users who redistribute or deploy OPNX.UI.WPF together with OPNX.Lib are responsible for complying with the OPNX.Lib license and its third-party notices.

## Direct NuGet Package References

The following packages are directly referenced by `OPNX.UI.WPF`. Their versions match the current project references; the generated package manifest and restored assets determine the shipped dependency graph.

## FFmpeg.AutoGen

- Component: `FFmpeg.AutoGen`
- Version: `9.0.1.1`
- Project: [https://www.nuget.org/packages/FFmpeg.AutoGen](https://www.nuget.org/packages/FFmpeg.AutoGen)
- Upstream source: [https://github.com/Ruslan-B/FFmpeg.AutoGen](https://github.com/Ruslan-B/FFmpeg.AutoGen)
- License: `MIT`
- Used by: `OPNX.UI.WPF`
- Usage: .NET bindings used by rendering and media-oriented WPF controls to interoperate with FFmpeg native libraries

The full MIT license text is provided in:

- [third_party_licenses/FFmpeg.AutoGen-MIT.txt](https://github.com/OPNXLabs/opnx-ui/blob/master/third_party_licenses/FFmpeg.AutoGen-MIT.txt)

## SharpDX

- Components:
  - `SharpDX` (`4.2.0`)
  - `SharpDX.Direct3D9` (`4.2.0`)
- Project: [https://github.com/sharpdx/SharpDX](https://github.com/sharpdx/SharpDX)
- Package references:
  - [https://www.nuget.org/packages/SharpDX](https://www.nuget.org/packages/SharpDX)
  - [https://www.nuget.org/packages/SharpDX.Direct3D9](https://www.nuget.org/packages/SharpDX.Direct3D9)
- License: `MIT`
- Used by: `OPNX.UI.WPF`
- Usage: Direct3D9 interop and rendering support used by `OpnxImage` and related WPF rendering infrastructure

The full MIT license text is provided in:

- [third_party_licenses/SharpDX-MIT.txt](https://github.com/OPNXLabs/opnx-ui/blob/master/third_party_licenses/SharpDX-MIT.txt)

## SkiaSharp And 2D Map Rendering

- Components: `SkiaSharp` and the selected native Skia runtime assets (Windows builds use `SkiaSharp.NativeAssets.Win32`).
- Dependency: supplied through OPNX.Lib/OPNX.Lib.Media; the restored graph determines the exact version. Current Lib source declares `4.157.0`; older published OPNX packages can differ.
- License: SkiaSharp's MIT text is preserved in [third_party_licenses/SkiaSharp-MIT.txt](third_party_licenses/SkiaSharp-MIT.txt).
- Native notices: [third_party_licenses/SkiaSharp-Native-THIRD-PARTY-NOTICES.txt](third_party_licenses/SkiaSharp-Native-THIRD-PARTY-NOTICES.txt), verified against the Windows native-assets `4.157.0` package. Match these notices to the actual runtime shipped when changing dependency versions.
- Usage: `Opnx2DMapControl` renders backgrounds, shapes, images, text and polylines. It does not bundle a GIS SDK, map tiles or a browser runtime.

The original `rotate.svg` / `rotate.cur` assets under `Controls/Opnx2DMapControl/Resources` are OPNX source assets, not extracted Windows cursor files. Imported floor plans, user images, SVG path artwork and installed font files are not granted rights by the OPNX license. The control stores font family names and image bytes; it does not bundle Windows fonts or transfer ownership of imported content.

## Native Runtime Components

## FFmpeg Native Libraries

- Component: `FFmpeg` native libraries
- Typical libraries: `avcodec`, `avformat`, `avutil`, `swresample`, `swscale`, `avfilter`, `avdevice`
- Project: [https://ffmpeg.org/](https://ffmpeg.org/)
- License: depends on the selected build and enabled components

Important notes:

- `OPNX.UI.WPF` references `FFmpeg.AutoGen`, but native FFmpeg libraries are separate from `FFmpeg.AutoGen` and from OPNX-owned code.
- OPNX does not grant any rights to FFmpeg native binaries under the OPNX source-available license.
- OPNX recommends that users obtain and configure FFmpeg native binaries separately.
- If you bundle, redistribute, or otherwise provide FFmpeg native binaries with your product or service, you are responsible for complying with the applicable FFmpeg license terms for the specific build you use.
- FFmpeg is generally available under `LGPL-2.1-or-later`, but some builds or enabled components may cause `GPL` terms to apply.

## Lib Package Runtime Requirements

The referenced Lib package uses Kestrel and declares the `Microsoft.AspNetCore.App` shared framework for WebRTC signaling. Framework-dependent applications consuming this package require the ASP.NET Core 10 runtime, or can be published self-contained.

DataChannelDotnet's managed wrapper declares MIT; native libdatachannel and OpenSSL retain their own MPL-2.0 and Apache-2.0 terms. Review the Lib native-component notices and the actual runtime assets being shipped. When distributing those binaries, preserve their upstream notices and identify the corresponding native build and source availability information described by the selected Lib package. The managed wrapper's MIT declaration does not cover all native assets.

## Additional OPNX.Lib Third-Party Notices

Because `OPNX.UI.WPF` is designed to work with `OPNX.Lib`, users should also review the third-party notices provided by the OPNX.Lib version they use.

The list below describes the configured Lib package. Earlier published versions can have a different graph; use the notices shipped with the exact package being deployed.

Lib package notices include, among others:

- ZstdSharp.Port
- Npgsql
- MySqlConnector
- OpenCvSharp4
- SkiaSharp
- DataChannelDotnet
- SharpRTSP-derived source portions
- FFmpeg native library reference materials
