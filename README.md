# OPNX.UI

[한국어](https://github.com/OPNXLabs/opnx-ui/blob/master/README.ko.md)

**A Windows WPF UI library for VMS and custom monitoring applications.**

Compose multi-channel video displays, recording/event timelines and 2D maps with tree views, lists, search, paging and input controls. Apply consistent themes and colors, and connect OPNX.Lib to build monitoring interfaces that bring video, maps and device status together.

[Developer quick start](#start-here) · [Discuss a project](#video-integration-and-custom-development)

![OPNX.V multi-channel monitoring built on the OPNX SDKs](https://raw.githubusercontent.com/OPNXLabs/opnx-ui/master/docs/images/opnx-v-live-monitoring.png)

Representative multi-channel OPNX.V screen built on OPNX.Lib and OPNX.UI. The product GIF below demonstrates one channel's live, recording and playback workflow.

## What You Can Build

| Foundation | Interfaces you can build |
| --- | --- |
| Video presentation and MultiView | Multi-channel live viewing and video review |
| PlaybackTimeline | Recording/event navigation and thumbnail preview UI |
| 2D maps | Device placement, status and alarms on floor plans |
| Tree views, lists, search and paging | Device navigation, results and configuration screens |
| Themes, inputs and operational controls | Consistent application-wide operator UI |

The controls provide presentation and interaction; the application supplies video acquisition/decoding, recording queries, device status and alarm data.

## Components And Project Scope

| Component | Role |
| --- | --- |
| [OPNX.Lib](https://github.com/OPNXLabs/opnx-lib) | C#/.NET video pipelines, streaming, networking and data infrastructure |
| [OPNX.UI](https://github.com/OPNXLabs/opnx-ui) | Windows WPF controls for monitoring and video review |
| [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) | Runnable entry points for evaluating individual SDK capabilities |
| OPNX.V | A private VMS application and project foundation under development |

The initial OPNX.V configuration is scoped to the first customer's requirements. Its source remains private. Public availability, pricing, advertising model and release dates are not committed here.

## OPNX.V Product Demonstration

OPNX.V demonstrates how the same foundations are composed into actual live-monitoring, recording, search and alarm workflows.

![Actual OPNX.V live monitoring and recorded playback with synthetic road footage](https://raw.githubusercontent.com/OPNXLabs/opnx-ui/master/docs/images/opnx-v-live-record-playback.gif)

Synthetic road footage travels over local RTSP into actual OPNX.V live monitoring, recording files and timeline playback. A separate demo database, account and storage were used. The 12-second clip cuts from live to recorded playback and omits the recording wait. It was captured from the app visual tree and video-capture API, without the desktop. This is a product demonstration, separate from the SDK samples and not an installer or a public release.

## Start Here

```powershell
dotnet add package OPNX.UI.WPF --prerelease
```

Use [`OPNX.Samples.RtspViewer`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.RtspViewer) to evaluate live video and MultiView composition, or [`OPNX.Samples.PlaybackTimeline`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.PlaybackTimeline) to explore recorded ranges, events, selection, navigation, and styling.


OPNX.UI is the reusable .NET UI foundation for OPNX video clients. The current implementation is `OPNX.UI.WPF`, a Windows WPF control library for VMS, NVR, monitoring, playback, and review applications.

## Video UI Components That Are Usually Product Code

OPNX.UI packages difficult, domain-specific controls that are commonly rebuilt inside each VMS or NVR product:

- **Direct3D video presentation for WPF** — `OpnxImage` supports Direct3D-based video presentation with a fallback for environments such as remote sessions.
- **A real playback timeline** — `OpnxPlaybackTimeline` presents recording ranges and event data across multiple channels, supports time-range navigation and selection, and exposes styling and layout controls for review applications.
- **Operational multi-view, not a uniform grid** — `OpnxMultiView` supports configurable and irregular cell layouts, split/merge-style layout operations, cell selection, zoom/full-screen flows, synchronized layout state, thumbnails, and Drag-and-drop content placement.
- **Reusable 2D floor-plan editing** — `Opnx2DMapControl` draws embedded backgrounds, shapes, images, text and point-by-point polylines with SkiaSharp, with editing and read-only modes.
- **Controls for dense operator workflows** — hierarchical TreeList, paging, navigation, custom window chrome, selection primitives, and shared Drag-and-drop infrastructure complete the screens around the video itself.

These controls are reusable library components rather than screenshots or application-specific prototypes. They are designed to be composed with OPNX.Lib media, streaming, networking, and entity infrastructure.

## Why OPNX.UI Exists

Video clients repeatedly need dense multi-channel layouts, rendering-oriented image controls, playback timelines, hierarchical operational views, paged data navigation, custom window integration, and drag-and-drop infrastructure. OPNX.UI keeps those capabilities reusable instead of tying them to one product screen.

## Current Implementation

### OPNX.UI.WPF

`OPNX.UI.WPF` provides controls and infrastructure for:

- Multi-tile video display and rendering-oriented media presentation
- Recorded-media timelines, event ranges, selection, navigation, and review workflows
- Tree and flat-list surfaces with viewport-aware row density for operational data
- MVVM paging navigation with finely themeable page and movement states
- Determinate and indeterminate radial progress for wait and loading experiences
- Operational navigation, custom title bars, input primitives, and drag-and-drop
- Integration with OPNX.Lib-based media, networking, streaming, and data layers

GIS provider adapters and their browser runtimes belong to the OPNX.V application layer; OPNX.UI.WPF does not bundle Kakao or CEF.

## Core Video UI

### Direct3D Video Presentation

`OpnxImage` supports Direct3D-based multi-channel video presentation, with a fallback path for remote-session environments.

Frame decoding, conversion, and ownership remain in the OPNX.Lib media layer, while OPNX.UI focuses on presentation surfaces and WPF composition. The same rendering control can therefore be reused for live, playback, thumbnail, and analytics-result views.

### Operational MultiView

`OpnxMultiView` is not a simple uniform grid. It manages the video-cell layout behavior expected from VMS/NVR operations screens.

- Regular grids and irregular cell layouts
- Cell split/merge behavior and layout-state save/restore
- Single/multiple cell selection and selection highlighting
- Cell zoom, full-screen flow, and synchronized zoom state
- Cell and layout synchronization across multiple MultiView instances
- Thumbnail generation and drag-and-drop video placement
- Per-cell entity association and change events
- Tile-boundary theming through `CellBorderBrush` and `CellBorderThickness`
- Independent outer-edge control through `ShowOuterBorder`
- Connected internal-boundary dragging through `IsBoundaryResizeEnabled` and minimum tile sizing through `MinimumCellSize`
- Element transfer without disposal through `DetachCellElementAsync`

Layout and cell state remain in dedicated models, allowing applications to change views or persist user layouts without rebuilding the screen. The control can serve live monitoring, playback review, event walls, and multi-output workspaces.

Use `CellBorderBrush` and `CellBorderThickness` to style boundaries. `ShowOuterBorder="False"` hides only the outside edge; cell-selection and mouse-over highlights remain visible.

```xml
<opnx:OpnxMultiView Background="#080B10"
                    CellBorderBrush="#4D8FA3B8"
                    CellBorderThickness="1"
                    ShowOuterBorder="False" />
```

Use `IsBoundaryResizeEnabled` to enable boundary resizing and `MinimumCellSize` to set the minimum tile dimensions. Connected boundaries can be resized together, including merged-tile layouts.

Call `DetachCellElementAsync` on the UI thread and check its Boolean result before rehosting an element. On success, it detaches the element and its size bindings without disposing it or raising the removal event. A zoomed view is restored first; detachment can return `false` while zoom transitions or a held zoom prevent it. Applications manage the detached element's new host and eventual disposal. Separate-window creation and reattachment are application responsibilities.

### Multi-Channel Playback Timeline

![Timeline sample selecting overlapping simulated events and generated thumbnails](https://raw.githubusercontent.com/OPNXLabs/opnx-ui/master/docs/images/playback-timeline.gif)

The [runnable timeline sample](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.PlaybackTimeline) shows individual event selection and click previews. Recording ranges/events are simulated and thumbnails are generated images; no camera or recording backend is connected. Verified with current local SDK sources; published package capabilities depend on the selected version.

`OpnxPlaybackTimeline` is a review control for navigating recording ranges and events from multiple channels on one time axis rather than a simple slider.

- Per-channel recording start/end ranges
- `AddRecordData` and `AddEventData` accept recording/event ranges and brushes. Recording ranges merge for the same brush instance; events remain individually selectable items.
- Timeline events may opt into individual selection with `IsSelectable` and `SelectedEventInfo`, independently of camera-row selection. Event descriptions appear as hover tooltips; right-click hit testing selects the target without requesting a seek.
- Event type, color, description, and merge information
- Navigation based on center time and visible time range
- Range-change and visible-data request events
- Recording/event hit testing and selection results
- A `PlaybackTimelineRateType` selection model for 0.25x, 0.5x, 1x, 2x, 4x, and 8x rates
- Themeable selected channels, row heights, recording bars, ticks, and separators
- Optional channel panel and entity-name presentation

The control does not need to own an entire recording history. It can request data for the currently visible time range, making it suitable for long-duration archives and multi-channel review workflows.

Enable `IsThumbnailPreviewEnabled` to open a preview by clicking a recorded area. Horizontal movement within the same camera row updates the preview; dragging, leaving the timeline or moving to another row closes it. Handle `ThumbnailPreviewChanged` to request the image for the supplied entity and time, and assign the result to `ThumbnailSource` on the UI thread. `ThumbnailRequest` can hold application-defined request state to reject outdated results. The application supplies image retrieval and decoding; the control does not fetch video. Keep the current image while a replacement is pending and clear request state when the preview closes.

### 2D Map Editing And Display

`Opnx2DMapControl` is self-contained under `Controls/Opnx2DMapControl`; it does not use GIS coordinates, a map provider, CEF or DevExpress. The application supplies device artwork and interprets optional `Map2DItem.DataKey` associations.

- Background images, cursor-centered zoom, pan, fit-to-view and 100% view
- Rectangles, ellipses, lines, polygons, SVG path geometry, embedded images, text and polylines
- Move, resize, rotate, stacking order, lock, fill/stroke/opacity/font settings, undo and redo
- Point-by-point polyline drawing: Enter/double-click to finish, Esc to cancel, Backspace to remove the last vertex
- `ItemClick`, `ItemDoubleClick`, `SelectionChanged`, `DocumentChanged`, `ViewChanged` and `DrawingModeChanged`
- `IsBlinking` / `SetItemBlinking` and transient `DisplayScale` in read-only views; these visual states are not serialized
- JSON persistence with embedded image data; separate dependency properties for viewport and document base colors

```xml
<opnx:Opnx2DMapControl xmlns:opnx="clr-namespace:OPNX.UI.WPF.Controls;assembly=OPNX.UI.WPF"
                     x:Name="MapSurface"
                     IsEditMode="True"
                     ViewportBackgroundColor="#191E27"
                     DocumentBackgroundColor="#F1F4F8" />
```

```csharp
MapSurface.SetBackgroundImage(File.ReadAllBytes("floor-plan.png"));
MapSurface.AddItem(new Map2DItem
{
    Kind = Map2DItemKind.Rectangle, X = 100, Y = 80, Width = 160, Height = 90,
    Fill = "#5538BDF8", Stroke = "#087FBC", DataKey = "application-defined-key"
});
MapSurface.BeginPolyline();
MapSurface.AddPolylinePoint(new Point(100, 200));
MapSurface.AddPolylinePoint(new Point(300, 200));
MapSurface.AddPolylinePoint(new Point(300, 400));
MapSurface.CompletePolyline();
string json = MapSurface.SaveDocument();
MapSurface.LoadDocument(json);
```

The example assumes `System.IO`, `System.Windows` and `OPNX.UI.WPF.Controls` imports; declare `xmlns:x` on the containing XAML view. SVG support is path data, not an SVG document/script engine. Fonts are referenced by family name and must exist on the target system. Database persistence, file transfer, device lookup, alarms and popups remain application responsibilities.

The `2DMap` sample uses an English UI, OPNX window/button controls and a generated demo plan. See its [run instructions](https://github.com/OPNXLabs/opnx-samples#run-2d-map) for setup and usage.

## Main Components

| Component | Purpose |
| --- | --- |
| `OpnxMultiView` | Configurable video-cell layouts, selection, zoom, synchronization, thumbnails, and Drag-and-drop |
| `OpnxImage` | Direct3D/D3DImage video surfaces with a remote-session-compatible buffered path |
| `OpnxImageViewer` | Video presentation and interaction built around `OpnxImage` |
| `Opnx2DMapControl` | SkiaSharp floor-plan display/editing, shapes/images/text/polylines and JSON documents |
| `OpnxPlaybackTimeline` | Multi-channel recording ranges, events, selection, time navigation, styling, and playback review |

## Supporting Operational Controls

OPNX.UI.WPF is more than a collection of video surfaces. It provides a themed control set for login, device and user management, configuration, log search, playback control, and runtime status. A typical NVR/VMS client can be built primarily with OPNX.UI.WPF without requiring a separate commercial WPF control suite.

| Area | Controls |
| --- | --- |
| Video presentation | `OpnxImage`, `OpnxImageViewer`, `OpnxMultiView`, `OpnxPlaybackTimeline` |
| Data presentation | `OpnxTreeListView`, `OpnxPagingControl` |
| Text and value input | `OpnxTextBox`, `OpnxPasswordBox`, `OpnxNumericBox`, `OpnxIpTextBox` |
| Dates, time, and selection | `OpnxComboBox`, `OpnxCheckBox`, `OpnxRadioButton`, `OpnxDatePicker`, `OpnxTimePicker`, `OpnxDateRangeSelector`, `OpnxStepSelector` |
| Commands | `OpnxButton`, `OpnxToggleButton`, `OpnxArcButton`, `OpnxRoundRectButton` |
| Application structure | `OpnxNavigator`, `OpnxTabControl`, `OpnxTabItem`, `OpnxTitlebar` |
| Progress and status | `OpnxRadialProgressBar` |
| Notifications and tray | `OpnxNotification`, `OpnxNotificationService`, `OpnxNotifyIcon` |
| Taskbar | `Infrastructure.WindowTaskbar` |
| Shared foundations | `Controls.Primitives`, drag-and-drop, and selection building blocks |

`OpnxTreeListView` supports parent/child tree presentation and a flat-list mode. With `RowSizingMode="FitViewport"` and `FitRowCount`, it can calculate row height so a fixed page size fills the current viewport, reducing excessive empty space on large displays and avoidable scrolling on smaller layouts.

`SearchText` performs the built-in search over displayed columns, while `Filter` accepts an application predicate. Tree rebuilds caused by search or source-collection changes restore expansion state and safely complete pending edits. `ColumnHeaderSpacing` controls the gap between the header and first row, independently of inter-row `RowSpacing`.

```xml
<opnx:OpnxTreeListView ItemsSource="{Binding Items}"
                       ViewMode="Flat"
                       RowSizingMode="FitViewport"
                       FitRowCount="20"
                       SearchText="{Binding SearchText}"
                       Filter="{Binding ItemFilter}"
                       ColumnHeaderSpacing="7"
                       RowSpacing="7" />
```

`OpnxPagingControl` preserves the external view model for `SelectedPageNumber` and `MaxPageNumber` while managing page items and Next/Previous state. Normal, selected, and disabled pages plus movement-button backgrounds, foregrounds, and mouse-over/pressed opacity can be themed independently.

`OpnxComboBox` separates the main control and dropdown-panel backgrounds, borders, and interaction colors, making it suitable for dense checkable-filter interfaces. In addition to `PlaceholderTextMargin`, `TextMargin` controls the inset of ordinary selected text. `OpnxRadialProgressBar` provides determinate and indeterminate progress without application-specific behavior and can be used in splash screens, wait overlays, and long-running task indicators.

`OpnxNavigatorItem` supports unread/status badges through `IsBadgeVisible`, `BadgeBrush`, `BadgeSize`, alignment, and margin options.

### Notifications, Tray, And Time Input

`OpnxNotificationService` manages desktop popups containing WPF content. Options include visible-item limits, duration, screen/position, spacing, and pause on mouse-over. These are WPF notification windows, separate from Windows system toast notifications.

`OpnxNotifyIcon` provides a tray icon, Open/Exit menus, and window hide/restore behavior. `OpnxNotifyIconOptions` controls menu visibility and themes; dispose the icon when finished. `Infrastructure.WindowTaskbar` sets a window's application ID and flashes its taskbar entry.

`OpnxTimePicker` exposes a `TimeSpan`-based `SelectedTime` with `Minimum`/`Maximum` bounds. `OpnxDatePicker` controls date presentation through `DisplayFormat` and `CalendarButtonVisibility`. `OpnxRadioButton` joins the themed selection controls.

`OpnxDatePicker.CalendarButtonMargin` configures calendar-icon spacing in normal or compact mode; `null` uses the control defaults.

ComboBox separates main-control and dropdown-selection backgrounds; `DropDownItemForeground` and `DropDownItemSelectedForeground` configure normal/selected item text. Current source uses FFmpeg bindings `9.0.1.1`; native libraries must match the ABI and process architecture.

## Design Direction

- Controls target dense operational interfaces such as VMS/NVR clients.
- Public behavior remains reusable across products rather than one application screen.
- OPNX.UI works with OPNX.Lib without duplicating application-specific logic.
- Additional .NET UI stacks may be added later, but only `OPNX.UI.WPF` is currently implemented.
- Public APIs remain preview quality while samples and integration contracts mature.

## Current Status

OPNX.UI is under active development. The current package is intended for preview evaluation, integration testing, research, non-commercial experimentation, and early feedback rather than as a stable production UI SDK.

## NuGet Package And Build

```powershell
dotnet add package OPNX.UI.WPF --prerelease
dotnet build OPNX.UI.slnx -c Debug
dotnet pack .\src\OPNX.UI.WPF\OPNX.UI.WPF.csproj -c Release -p:Platform=x64
```

Requirements: .NET 10 SDK and a Windows development environment with WPF support. The library targets `net10.0-windows7.0`; the target framework name alone does not guarantee that the .NET runtime and native dependencies support every Windows version.

Release selects the optimized build configuration; the `-preview` version suffix keeps the package a prerelease. The package date defaults to the local build date. For repeatable packaging, pass `-p:PreviewDate=yyyyMMdd -p:PreviewRevision=1` with the intended date; use a higher revision for another package on that date. The revision is independent of the Lib package revision.

The default `OpnxLibVersion` is `0.1.0-preview.20261215.1`, published on NuGet.org. Package-mode restore uses that public Lib version. To select another validated version, pass `-p:OpnxLibVersion=<version>` consistently to restore, build and pack. Validate the restored dependency graph and resulting UI package; Dev-solution builds alone do not validate NuGet consumption.

```powershell
dotnet restore OPNX.UI.slnx -p:Configuration=Debug -p:RestoreAdditionalProjectSources="<local-package-directory>"
dotnet build OPNX.UI.slnx -c Debug --no-restore
```

After packaging, check that the archive includes both READMEs, `LICENSE.txt`, `LICENSE.ko.txt`, `THIRD-PARTY-NOTICES.md`, and the referenced third-party license files. README images use public absolute GitHub URLs so the same document can be included in the NuGet package. Commit and push the referenced assets together with this README, verify each public image URL, then check the packaged README in the NuGet Gallery preview before publishing. Newly added assets are not available at those URLs until pushed; Gallery rendering has not yet been verified.

- `OPNX.UI.slnx` uses the configured published OPNX.Lib package.
- `OPNX.UI.Dev.slnx` uses sibling local OPNX.Lib source projects for cross-repository development.

## Source And Published Package Scope

Capabilities here describe current repository source; published NuGet APIs and dependencies may differ by version. Check the sample [Directory.Build.props](https://github.com/OPNXLabs/opnx-samples/blob/master/Directory.Build.props) for default pins. A default pin is not proof of public-feed restore or execution of current features. Current source mode and actual published-package mode require separate validation; samples do not cover every SDK capability.

## Samples And Documentation

Find eight NuGet-based examples in [OPNX Samples](https://github.com/OPNXLabs/opnx-samples), including `2DMap`. No private OPNX.V project is required.

| Sample | What to evaluate |
| --- | --- |
| [`RtspViewer`](https://github.com/OPNXLabs/opnx-samples#run-rtsp-viewer) | RTSP input, FFmpeg decoding, MultiView layout, zoom, capture and detached video windows |
| [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples#run-webrtc-viewer) | H.264 RTSP-to-WebRTC bridge, embedded WebView2/browser playback and receive statistics |
| [`PlaybackTimeline`](https://github.com/OPNXLabs/opnx-samples#run-playback-timeline) | Simulated multi-channel recordings/events, time navigation, selection and appearance settings |
| [`ControlGallery`](https://github.com/OPNXLabs/opnx-samples#run-control-gallery) | WPF input, selection, dates/time, tree/list search, paging, notifications and tray integration |
| [`SystemMonitoring`](https://github.com/OPNXLabs/opnx-samples#run-system-monitoring) | Live CPU, memory, current-process, network, disk-capacity and supported GPU metrics |
| [`2DMap`](https://github.com/OPNXLabs/opnx-samples#run-2d-map) | Floor-plan editing, shapes/images/text, polylines, JSON, undo/redo and blinking |
| [`ProtocolChat`](https://github.com/OPNXLabs/opnx-samples#run-protocol-chat) | TCP / Named Pipe / SharedMemory chat, shared request/response, timeout and cancellation logic |
| [`EntityStore`](https://github.com/OPNXLabs/opnx-samples#run-entitystore) | In-memory CRUD, immutable row changes, property notifications and tracked-instance identity |

The original five WPF samples share OPNX.UI styles, OPNX.V Dark / Graphite / Light themes and Blue / Teal / Amber accents. WebRtcViewer uses an HTML `<video>` player in WebView2; ProtocolChat and EntityStore are console examples. RtspViewer requires compatible FFmpeg native DLLs; WebRtcViewer requires the WebView2 Runtime and an H.264 source. PlaybackTimeline uses simulated data and does not play recorded media.

## Evaluation And Code Reuse

- Personal learning, research, testing, and non-commercial evaluation are permitted.
- Internal non-production evaluation, proof of concept, and technical review by a commercial organization are also permitted under the license without separate written permission.
- Production use, customer-facing services, commercial/OEM integration, and redistribution require prior written permission.
- Permission to modify evaluation code does not grant permission to include it in a commercial product or redistribute modified copies.
- OPNX-owned code and dependencies have separate licenses. The repository's English license controls the final terms.

## Video Integration And Custom Development

OPNX works with customers to connect video to their existing systems and operator workflows. Start with a scoped paid proof of concept (PoC), then agree the development, integration, OEM supply or joint-development scope that the results support.

| Project need | Scope to discuss |
| --- | --- |
| VMS/NVR or an existing monitoring system | Camera connectivity, live viewing, recording/search and operator UI integration |
| RTSP/WebRTC streaming | Desktop or browser delivery, signaling and deployment constraints |
| AI or sensor events | Mapping external events to devices and timestamps, then connecting alarms and video review |
| Weather data and road-risk events | Data-source integration, event mapping and development/validation collaboration |

Object detection, black-ice detection and weather-linked road-risk handling are examples of potential project or validation work. They are not claims of completed field deployments, certification, validated safety performance or generally available OPNX features.

### From A Paid PoC To Delivery

1. Share the existing system, video/data interfaces, operator scenario and deployment constraints.
2. Agree a narrow paid PoC, inputs, deliverables and acceptance criteria before work begins.
3. Use the results to agree the implementation, delivery, source-code rights, support and commercial permissions in writing.

For a project discussion, contact **opnx@opnx.kr** or visit [OPNX](https://www.opnx.kr/). A useful first brief names the system to integrate, the expected input/output and one workflow to demonstrate. Do not send credentials or private footage in the initial inquiry.

Public SDK code and samples provide a technical evaluation entry point. Internal non-production evaluation is distinct from paid customer work; the public license does not authorize production, customer-facing use, commercial integration or redistribution. SDK-only licensing can also be discussed where it fits the project.

## License And Support

Discuss video integration, scoped paid PoCs, custom development, OEM delivery or joint development for your existing system. Development deliverables, permitted use/distribution, source-code delivery and modification rights, and support are agreed separately in writing. A project inquiry or PoC discussion does not itself grant these rights.

- Website: [OPNX](https://www.opnx.kr/)
- Project inquiries: **opnx@opnx.kr**

Source-available OPNX code is not open-source software. The public license permits learning, evaluation, research, testing and non-commercial use within its terms, including internal non-production evaluation, proof-of-concept work and technical review by commercial organizations. It does not permit production, customer-facing or revenue-generating use, redistribution, sublicensing or inclusion in a commercial product or service. Commercial use and redistribution require prior written permission. The English license controls; dependencies and third-party notices remain separate.

[LICENSE.txt](https://github.com/OPNXLabs/opnx-ui/blob/master/LICENSE.txt) · [LICENSE.ko.txt](https://github.com/OPNXLabs/opnx-ui/blob/master/LICENSE.ko.txt) · [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-ui/blob/master/THIRD-PARTY-NOTICES.md)

- Security: [SECURITY.md](https://github.com/OPNXLabs/opnx-ui/blob/master/SECURITY.md)
- Contributions: [CONTRIBUTING.md](https://github.com/OPNXLabs/opnx-ui/blob/master/CONTRIBUTING.md)

## Related Projects

- [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) — runnable OPNX.Lib and OPNX.UI examples
- `OPNX.Lib` — networking, media, streaming, data, and system infrastructure
- `OPNX.V` — video-platform applications built on OPNX.Lib and OPNX.UI

---

> **“Have not I commanded thee? Be strong and of a good courage; be not afraid, neither be thou dismayed: for the LORD thy God is with thee whithersoever thou goest.”**
>
> — Joshua 1:9, King James Version (KJV)
