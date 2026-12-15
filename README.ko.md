# OPNX.UI

[English](https://github.com/OPNXLabs/opnx-ui/blob/master/README.md)

**VMS와 맞춤 관제 솔루션의 운영 화면을 구성하는 Windows WPF UI 라이브러리입니다.**

다채널 영상 표시, 녹화·이벤트 타임라인, 2D맵부터 트리뷰·목록·검색·페이징·입력 컨트롤까지 제공합니다. 테마와 색상을 일관되게 적용하고, OPNX.Lib와 연결해 영상·지도·장치 상태를 함께 다루는 관제 화면을 구성할 수 있습니다.

[개발자 시작](#여기서-시작하세요) · [프로젝트 상담](#영상-연동과-맞춤-개발)

![OPNX SDK로 구성한 OPNX.V 다채널 관제 대표 화면](https://raw.githubusercontent.com/OPNXLabs/opnx-ui/master/docs/images/opnx-v-live-monitoring.png)

OPNX.Lib·OPNX.UI를 사용하는 OPNX.V의 다채널 대표 화면입니다. 아래 제품 GIF는 한 채널의 라이브·녹화·재생 동작 예시입니다.

## 이 기반으로 만들 수 있는 것

| 제공하는 기반 | 구성할 수 있는 화면 |
| --- | --- |
| 영상 표시·MultiView | 다채널 라이브와 영상 확인 화면 |
| PlaybackTimeline | 녹화 구간·이벤트 탐색과 썸네일 미리보기 UI |
| 2D맵 | 도면 위 장치 배치와 상태·알람 표시 |
| 트리뷰·목록·검색·페이징 | 장치 탐색과 검색 결과·설정 화면 |
| 테마·입력·운영 컨트롤 | 제품 전반의 일관된 운영 UI |

컨트롤은 화면 구성과 상호작용을 담당하며 영상 취득·디코딩, 녹화 조회, 장치 상태·알람 데이터는 애플리케이션에서 연결합니다.

## 구성 요소와 프로젝트 범위

| 구성 요소 | 역할 |
| --- | --- |
| [OPNX.Lib](https://github.com/OPNXLabs/opnx-lib) | C#/.NET 영상 파이프라인, 스트리밍·네트워크·데이터 기반 |
| [OPNX.UI](https://github.com/OPNXLabs/opnx-ui) | Windows WPF 관제·영상 확인 UI 컨트롤 |
| [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) | SDK의 개별 기능을 실행해 보는 평가 진입점 |
| OPNX.V | 비공개로 개발 중인 VMS 제품·프로젝트 기반 |

OPNX.V의 초기 구성은 첫 고객의 요구 범위에 맞춰 정합니다. 소스 코드는 비공개로 유지하며, 여기서 공개 여부·가격·광고 모델·출시일을 확약하지 않습니다.

## OPNX.V 제품 데모

OPNX.V는 같은 기반을 라이브 관제·녹화·검색·알람 등의 실제 제품 흐름으로 구성한 사례입니다.

![합성 도로 영상의 실제 OPNX.V 라이브 관제와 녹화 재생](https://raw.githubusercontent.com/OPNXLabs/opnx-ui/master/docs/images/opnx-v-live-record-playback.gif)

합성 도로 영상을 로컬 RTSP로 전달해 실제 OPNX.V에서 라이브 표시·파일 녹화·타임라인 재생까지 검증했습니다. 별도 데모 DB·계정·저장소를 사용했으며, 12초 영상은 라이브에서 저장 영상 재생으로 전환하고 녹화 대기 시간은 생략했습니다. 데스크톱 대신 앱 시각 트리와 영상 캡처 API로 촬영했습니다. SDK 샘플과 구분되는 제품 데모이며 설치본이나 공개 릴리스가 아닙니다.

## 여기서 시작하세요

```powershell
dotnet add package OPNX.UI.WPF --prerelease
```

라이브 영상과 MultiView 구성을 평가하려면 [`OPNX.Samples.RtspViewer`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.RtspViewer)를, 녹화 구간·이벤트·선택·탐색·스타일을 확인하려면 [`OPNX.Samples.PlaybackTimeline`](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.PlaybackTimeline)을 실행하세요.


OPNX.UI는 OPNX 영상 클라이언트를 위한 재사용 가능한 .NET UI 기반입니다. 현재 구현체는 VMS, NVR, 모니터링, 재생 및 리뷰 애플리케이션을 위한 Windows WPF 컨트롤 라이브러리인 `OPNX.UI.WPF`입니다.

## 보통 제품 내부에만 존재하는 영상 UI 컴포넌트

OPNX.UI는 VMS나 NVR 제품마다 반복해서 개발되는 어렵고 도메인 특화된 Control을 재사용 가능한 형태로 제공합니다.

- **WPF용 Direct3D 영상 표시** — `OpnxImage`는 Direct3D 기반 영상 표시와 원격 세션 대응 경로를 제공합니다.
- **실제 운영을 위한 Playback Timeline** — `OpnxPlaybackTimeline`은 여러 채널의 녹화 구간과 Event 데이터를 표시하고, 시간 범위 이동·선택과 Review 화면에 필요한 Style·Layout 설정을 제공합니다.
- **단순 균등 Grid가 아닌 운영용 MultiView** — `OpnxMultiView`는 정형·비정형 Cell Layout, 분할·병합형 Layout 동작, Cell 선택, 확대·전체 화면 흐름, Layout 상태 동기화, Thumbnail 및 Drag-and-drop 배치를 지원합니다.
- **재사용 가능한 2D 도면 편집** — `Opnx2DMapControl`은 SkiaSharp로 내장 배경·도형·이미지·문자·점 지정 폴리라인을 표시하며 편집 모드와 읽기 전용 모드를 제공합니다.
- **밀도 높은 운영 화면용 Control** — 계층형 TreeList, Paging, Navigation, Custom Window Chrome, Selection Primitive 및 공통 Drag-and-drop 인프라가 영상 주변의 실제 운영 화면을 구성합니다.

이 기능들은 화면 시안이나 특정 애플리케이션 전용 Prototype이 아니라 재사용 가능한 Library Component입니다. OPNX.Lib의 Media, Streaming, Network 및 Entity 인프라와 조합하도록 설계되어 있습니다.

## OPNX.UI를 만든 이유

영상 클라이언트에는 다중 채널 레이아웃, 렌더링 중심 이미지 컨트롤, 재생 타임라인, 계층형 운영 화면, 페이징, 커스텀 윈도우 및 Drag-and-drop 인프라가 반복적으로 필요합니다. OPNX.UI는 이런 기반이 특정 제품 화면에 종속되지 않고 재사용되도록 합니다.

## 현재 구현체

### OPNX.UI.WPF

`OPNX.UI.WPF`는 다음 기능을 제공합니다.

- 다중 타일 영상 표시와 렌더링 중심 미디어 표현
- 녹화·이벤트 구간, 선택, 시간 이동 및 리뷰를 위한 재생 타임라인
- 장치 계층과 운영 목록을 함께 지원하는 TreeList와 Viewport 맞춤 Row 밀도
- MVVM 페이징 탐색과 화면 상태에 맞게 세밀하게 조정 가능한 Control Theme
- Determinate·Indeterminate 원형 진행 표시와 Wait UI 구성요소
- 운영 Navigation, 커스텀 Titlebar, 입력 Primitive 및 Drag-and-drop
- OPNX.Lib 기반 Media, Network, Streaming 및 Data 계층 통합

GIS 공급자 어댑터와 브라우저 런타임은 OPNX.V 애플리케이션 계층에서 관리하며, OPNX.UI.WPF는 카카오 지도나 CEF를 포함하지 않습니다.

## 핵심 영상 UI

### Direct3D 기반 고속 영상 표시

`OpnxImage`는 Direct3D 기반 다채널 영상 표시를 지원하며 원격 세션 환경을 위한 대체 표시 경로도 제공합니다.

영상 Frame의 Decode·변환·수명주기는 OPNX.Lib Media 계층에 두고 OPNX.UI는 표시 Surface와 UI 합성에 집중하므로, 동일한 렌더링 Control을 Live, Playback, Thumbnail 및 분석 결과 화면에 재사용할 수 있습니다.

### 운영용 MultiView

`OpnxMultiView`는 단순한 UniformGrid가 아니라 VMS/NVR 운영 화면의 영상 Cell Layout을 관리합니다.

- 정형 Grid와 비정형 Cell Layout
- Cell 분할·병합과 Layout 상태 저장·복원
- 단일·다중 Cell 선택과 선택 강조
- Cell 확대, 전체 화면 및 Zoom 상태 동기화
- 여러 MultiView 사이의 Cell·Layout 동기화
- Thumbnail 생성과 Drag-and-drop 영상 배치
- Cell별 Entity 연결과 변경 이벤트
- `CellBorderBrush`와 `CellBorderThickness`를 통한 타일 경계선 Theme
- `ShowOuterBorder`를 통한 외곽선 독립 표시 제어
- `IsBoundaryResizeEnabled`를 통한 연결된 내부 경계선 드래그와 `MinimumCellSize`를 통한 타일 최소 크기 설정
- `DetachCellElementAsync`를 통한 요소를 Dispose하지 않는 분리

Layout과 Cell 상태가 별도 모델로 유지되므로 화면을 다시 만들지 않고 View 구성을 변경하거나 사용자 Layout을 저장할 수 있습니다. Live Monitor뿐 아니라 Playback Review, Event Wall 및 다중 출력 화면의 기반으로 사용할 수 있습니다.

`CellBorderBrush`와 `CellBorderThickness`로 경계선을 꾸미고 `ShowOuterBorder="False"`로 외곽선만 숨길 수 있습니다. Cell 선택과 MouseOver 강조는 유지됩니다.

```xml
<opnx:OpnxMultiView Background="#080B10"
                    CellBorderBrush="#4D8FA3B8"
                    CellBorderThickness="1"
                    ShowOuterBorder="False" />
```

`IsBoundaryResizeEnabled`로 경계선 크기 조절을 켜거나 끄고 `MinimumCellSize`로 타일 최소 크기를 지정할 수 있습니다. 병합 타일을 포함한 연결 경계선도 함께 조절합니다.

`DetachCellElementAsync`는 UI 스레드에서 호출하고 반환값을 확인한 뒤 요소를 다른 Host에 배치합니다. 성공 시 요소를 Dispose하거나 제거 이벤트를 발생시키지 않고 셀에서 분리하며 크기 Binding을 해제합니다. 확대된 View는 먼저 복원하며 확대 전환 중이거나 고정된 확대 상태 등에서는 `false`를 반환할 수 있습니다. 분리한 요소의 새 Host와 최종 Dispose는 애플리케이션에서 관리합니다. 별도 창 생성과 재결합 흐름은 애플리케이션의 역할입니다.

### 다채널 Playback Timeline

![겹치는 모의 이벤트 선택과 생성 썸네일을 보여주는 타임라인 샘플](https://raw.githubusercontent.com/OPNXLabs/opnx-ui/master/docs/images/playback-timeline.gif)

개별 이벤트 선택과 클릭 미리보기를 보여주는 [실제 타임라인 샘플](https://github.com/OPNXLabs/opnx-samples/tree/master/src/OPNX.Samples.PlaybackTimeline)입니다. 녹화 구간·이벤트는 모의 데이터, 썸네일은 생성 이미지이며 카메라·녹화 백엔드는 연결하지 않았습니다. 현재 로컬 SDK로 검증했으며 공개 패키지의 기능은 선택한 버전에 따라 다를 수 있습니다.

`OpnxPlaybackTimeline`은 단순 Slider가 아니라 여러 채널의 녹화 구간과 Event를 하나의 시간 축에서 탐색하기 위한 Review Control입니다.

- 채널별 녹화 시작·종료 구간 표시
- `AddRecordData`·`AddEventData`로 녹화·이벤트 구간과 브러시를 지정합니다. 같은 브러시 인스턴스의 녹화 범위는 병합하고 이벤트는 개별 선택 가능한 항목으로 유지합니다.
- 타임라인 이벤트는 `IsSelectable`·`SelectedEventInfo`로 카메라 행과 별도의 개별 선택을 사용할 수 있습니다. 호버 시 이벤트 설명을 툴팁으로 표시하고 우클릭 판정은 Seek 요청 없이 대상을 선택합니다.
- Event 종류, 색상, 설명 및 병합 정보 표시
- Center Time과 Visible Time Range 기반 탐색
- 시간 범위 변경과 필요한 데이터 요청 Event
- 녹화 구간·Event Hit Test와 선택 결과
- `PlaybackTimelineRateType` 기반 0.25x·0.5x·1x·2x·4x·8x 배속 선택 모델
- 선택 채널, Row 높이, 녹화 Bar, Tick 및 구분선 Theme
- 좌측 채널 Panel과 Entity 이름 표시 선택

Control이 모든 녹화 데이터를 소유하지 않고 현재 보이는 시간 범위를 기준으로 데이터를 요청할 수 있어, 장기간 녹화 기록과 다채널 Review 화면에도 적용할 수 있습니다.

`IsThumbnailPreviewEnabled`를 켜면 녹화 구간 클릭으로 미리보기를 열 수 있습니다. 같은 카메라 행에서 좌우 이동하면 미리보기가 갱신되고 드래그·타임라인 이탈·다른 행 이동 시 닫힙니다. `ThumbnailPreviewChanged`에서 전달된 Entity와 시간으로 이미지를 요청하고 UI 스레드에서 `ThumbnailSource`에 결과를 지정합니다. `ThumbnailRequest`에는 애플리케이션의 요청 상태를 보관해 오래된 결과를 제외할 수 있습니다. 영상 조회와 디코딩은 애플리케이션이 담당하며 Control이 직접 영상을 가져오지 않습니다. 다음 이미지 대기 중에는 기존 이미지를 유지하고 미리보기가 닫히면 요청 상태를 정리합니다.

### 2D맵 편집 및 표시

`Opnx2DMapControl`은 `Controls/Opnx2DMapControl` 아래에 독립적으로 구성하며 GIS 좌표·지도 공급자·CEF·DevExpress를 사용하지 않습니다. 장치 아이콘과 `Map2DItem.DataKey`의 의미는 애플리케이션이 지정합니다.

- 배경 이미지, 커서 기준 줌, 이동, 전체 보기와 100% 보기
- 사각형·타원·직선·다각형·SVG 경로·내장 이미지·문자·폴리라인
- 이동·리사이즈·회전·쌓임 순서·잠금·채우기·외곽선·투명도·글꼴과 Undo/Redo
- 점 지정 폴리라인: Enter/더블클릭 완료, Esc 취소, Backspace로 마지막 꼭짓점 제거
- `ItemClick`, `ItemDoubleClick`, `SelectionChanged`, `DocumentChanged`, `ViewChanged`, `DrawingModeChanged`
- `IsBlinking` / `SetItemBlinking`과 읽기 전용 표시용 `DisplayScale`; 이 임시 효과는 저장하지 않음
- 이미지 데이터를 내장하는 JSON 저장과 Viewport·도면 바탕색을 각각 지정하는 Dependency Property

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

예제는 `System.IO`, `System.Windows`, `OPNX.UI.WPF.Controls`를 사용하며 상위 XAML View에 `xmlns:x` 선언이 필요합니다. SVG 지원 범위는 경로 데이터이며 SVG 문서·스크립트 실행기가 아닙니다. 글꼴은 Family 이름으로 참조하므로 대상 시스템에 설치되어 있어야 합니다. DB 저장·파일 전송·장치 조회·알람·팝업은 애플리케이션이 담당합니다.

영문 UI와 OPNX 창·버튼 및 자체 생성 데모 도면을 사용하는 `2DMap` 샘플은 [실행 안내](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#2dmap-실행)를 확인하세요.

## 주요 컴포넌트

| 컴포넌트 | 역할 |
| --- | --- |
| `OpnxMultiView` | 영상 Cell Layout, 선택, 확대, 동기화, Thumbnail 및 Drag-and-drop |
| `OpnxImage` | Direct3D/D3DImage 영상 Surface와 원격 세션 호환 Buffer 경로 |
| `OpnxImageViewer` | `OpnxImage`를 사용하는 영상 표시·상호작용 Viewer |
| `Opnx2DMapControl` | SkiaSharp 기반 도면 표시·편집, 도형·이미지·문자·폴리라인과 JSON 문서 |
| `OpnxPlaybackTimeline` | 다채널 녹화 구간, Event, 선택, 시간 이동, Style 및 Playback Review |

## 보조 운영 컨트롤

OPNX.UI.WPF는 영상 Surface만 제공하는 Library가 아닙니다. 로그인, 장치·사용자 관리, 설정, 로그 검색, 재생 제어와 상태 표시까지 동일한 Theme 계약으로 구성할 수 있는 Control Set을 함께 제공합니다. 기본적인 NVR/VMS 클라이언트는 별도의 상용 WPF Control 제품군 없이 OPNX.UI.WPF를 중심으로 구성할 수 있습니다.

| 영역 | 제공 컨트롤 |
| --- | --- |
| 영상 표시 | `OpnxImage`, `OpnxImageViewer`, `OpnxMultiView`, `OpnxPlaybackTimeline` |
| 데이터 표시 | `OpnxTreeListView`, `OpnxPagingControl` |
| 텍스트·값 입력 | `OpnxTextBox`, `OpnxPasswordBox`, `OpnxNumericBox`, `OpnxIpTextBox` |
| 날짜·시간·선택 | `OpnxComboBox`, `OpnxCheckBox`, `OpnxRadioButton`, `OpnxDatePicker`, `OpnxTimePicker`, `OpnxDateRangeSelector`, `OpnxStepSelector` |
| 명령 | `OpnxButton`, `OpnxToggleButton`, `OpnxArcButton`, `OpnxRoundRectButton` |
| 화면 구성 | `OpnxNavigator`, `OpnxTabControl`, `OpnxTabItem`, `OpnxTitlebar` |
| 상태 표시 | `OpnxRadialProgressBar` |
| 알림·트레이 | `OpnxNotification`, `OpnxNotificationService`, `OpnxNotifyIcon` |
| 작업표시줄 | `Infrastructure.WindowTaskbar` |
| 공통 기반 | `Controls.Primitives`, Drag-and-drop 및 Selection Building Block |

`OpnxTreeListView`는 부모·자식 관계를 표현하는 Tree 모드와 일반 목록을 위한 Flat 모드를 제공하며, `RowSizingMode="FitViewport"`와 `FitRowCount`를 사용하면 고정된 페이지 항목 수가 현재 Viewport를 채우도록 Row 높이를 계산할 수 있습니다. 해상도가 커질 때 생기는 과도한 공백과 작은 화면에서 불필요하게 나타나는 Scroll을 줄이는 데 사용할 수 있습니다.

`SearchText`는 표시 Column을 기준으로 기본 검색을 수행하고, `Filter`에는 애플리케이션 Predicate를 바인딩할 수 있습니다. 검색이나 원본 Collection 변경으로 Tree를 다시 구성할 때 기존 확장 상태를 복원하며 진행 중인 편집도 안전하게 완료합니다. `ColumnHeaderSpacing`은 Header와 첫 Row 사이의 간격을, `RowSpacing`은 Row 사이의 간격을 각각 제어합니다.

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

`OpnxPagingControl`은 외부 ViewModel의 `SelectedPageNumber`와 `MaxPageNumber`를 유지하면서 페이지 번호와 Next·Prev 상태를 관리합니다. 일반·선택·비활성 페이지와 이동 버튼의 Background, Foreground 및 MouseOver·Pressed Opacity를 각각 Theme으로 지정할 수 있습니다.

`OpnxComboBox`는 본문과 DropDown Panel의 Background·Border 및 상태 색상을 독립적으로 설정할 수 있어 Checkable Filter 같은 밀도 높은 검색 UI에 적용할 수 있습니다. `PlaceholderTextMargin`과 별도로 `TextMargin`을 제공하므로 선택된 일반 Text의 내부 여백도 조정할 수 있습니다. `OpnxRadialProgressBar`는 별도 애플리케이션 로직 없이 Determinate와 Indeterminate 진행 상태를 표현하며 Splash, Wait Overlay 및 장시간 작업 표시에 사용할 수 있습니다.

`OpnxNavigatorItem`은 `IsBadgeVisible`, `BadgeBrush`, `BadgeSize`, 정렬과 Margin으로 미읽음·상태 Badge를 표시할 수 있습니다.

### 알림, 트레이와 시간 입력

`OpnxNotificationService`는 WPF Content를 표시하는 데스크톱 팝업을 관리합니다. 최대 표시 개수, 표시 시간, 화면·위치, 간격과 MouseOver 시 일시 정지를 설정할 수 있습니다. Windows 시스템 Toast와는 별도의 WPF 알림 창입니다.

`OpnxNotifyIcon`은 트레이 아이콘, 열기·종료 메뉴와 창 숨김·복원을 제공합니다. `OpnxNotifyIconOptions`로 메뉴 표시와 Theme을 조정하며 사용 종료 시 Dispose합니다. `Infrastructure.WindowTaskbar`는 창의 Application ID 지정과 작업표시줄 Flash를 제공합니다.

`OpnxTimePicker`는 `TimeSpan` 기반 `SelectedTime`과 `Minimum`·`Maximum` 범위를 제공합니다. `OpnxDatePicker`는 `DisplayFormat`, `CalendarButtonVisibility`로 날짜 표시를 구성합니다. `OpnxRadioButton`도 공통 Theme을 사용하는 선택 컨트롤에 포함됩니다.

`OpnxDatePicker.CalendarButtonMargin`으로 일반·compact 모드의 달력 아이콘 여백을 지정할 수 있습니다. `null`은 컨트롤 기본 여백을 사용합니다.

ComboBox는 본문과 DropDown 선택 Background를 독립적으로 제어하고 `DropDownItemForeground`, `DropDownItemSelectedForeground`로 항목의 일반·선택 문자색을 지정할 수 있습니다. 현재 소스의 FFmpeg 바인딩은 `9.0.1.1`이며 실행 시 네이티브 라이브러리의 ABI와 아키텍처를 맞춰야 합니다.

## 설계 방향

- VMS/NVR 같은 밀도 높은 운영 UI를 대상으로 합니다.
- 공개 동작은 특정 화면이 아니라 여러 제품에서 재사용할 수 있어야 합니다.
- 애플리케이션 고유 로직을 중복하지 않고 OPNX.Lib와 통합합니다.
- 향후 다른 .NET UI 계층을 추가할 수 있지만 현재 구현체는 `OPNX.UI.WPF`뿐입니다.
- 샘플과 통합 계약이 성숙하는 동안 공개 API는 Preview 단계로 유지됩니다.

## 현재 상태

OPNX.UI는 활발히 개발 중입니다. 현재 패키지는 안정된 Production UI SDK가 아니라 평가, 통합 테스트, 연구, 비상업적 실험 및 초기 피드백을 위한 Preview 라이브러리입니다.

## NuGet 패키지 및 빌드

```powershell
dotnet add package OPNX.UI.WPF --prerelease
dotnet build OPNX.UI.slnx -c Debug
dotnet pack .\src\OPNX.UI.WPF\OPNX.UI.WPF.csproj -c Release -p:Platform=x64
```

요구 사항은 .NET 10 SDK와 WPF를 지원하는 Windows 개발 환경입니다. 대상 Framework는 `net10.0-windows7.0`이며 이 이름만으로 .NET 런타임과 네이티브 의존성이 모든 Windows 버전을 지원한다는 의미는 아닙니다.

Release는 최적화 빌드 구성이며 버전의 `-preview` 접미사는 패키지를 사전 릴리스로 유지합니다. 패키지 날짜 기본값은 로컬 빌드 날짜입니다. 패키징 버전을 고정하려면 `-p:PreviewDate=yyyyMMdd -p:PreviewRevision=1`에 실제 날짜를 지정하고, 같은 날짜에 다른 패키지를 게시할 때는 Revision을 올립니다. UI의 Revision은 Lib 패키지의 Revision과 별개입니다.

기본 `OpnxLibVersion`은 NuGet.org에 게시된 `0.1.0-preview.20261215.1`입니다. 패키지 모드에서는 이 공개 Lib 버전을 복원합니다. 다른 검증 버전은 `-p:OpnxLibVersion=<version>`으로 지정하되 복원·빌드·패키징에 같은 값을 사용하십시오. 복원된 의존성 그래프와 생성한 UI 패키지를 확인해야 하며, Dev 솔루션 빌드만으로는 NuGet 사용 경로를 검증하지 못합니다.

```powershell
dotnet restore OPNX.UI.slnx -p:Configuration=Debug -p:RestoreAdditionalProjectSources="<local-package-directory>"
dotnet build OPNX.UI.slnx -c Debug --no-restore
```

패키징 후에는 두 README, `LICENSE.txt`, `LICENSE.ko.txt`, `THIRD-PARTY-NOTICES.md`와 참조한 서드파티 라이선스 파일이 포함됐는지 확인합니다. README 이미지는 동일 문서를 NuGet 패키지에 포함할 수 있도록 공개 GitHub 절대 URL을 사용합니다. 참조한 이미지와 README를 함께 커밋·푸시하고 각 공개 이미지 URL을 확인한 뒤, 게시 전에 NuGet Gallery에서 패키지 README 미리보기를 확인하세요. 새 이미지는 푸시 전까지 해당 URL에서 사용할 수 없으며 Gallery 표시는 아직 검증하지 않았습니다.

- `OPNX.UI.slnx`는 설정된 OPNX.Lib NuGet 패키지를 사용합니다.
- `OPNX.UI.Dev.slnx`는 여러 저장소를 함께 개발할 때 형제 OPNX.Lib 소스 프로젝트를 사용합니다.

## 소스와 배포 패키지의 기능 범위

이 문서의 기능은 현재 저장소 소스를 기준으로 하며 공개 NuGet의 API·의존성은 버전별로 다를 수 있습니다. 샘플의 기본 핀은 [Directory.Build.props](https://github.com/OPNXLabs/opnx-samples/blob/master/Directory.Build.props)에서 확인하세요. 기본 핀의 존재가 공개 피드 복원이나 최신 기능 실행 검증을 의미하지는 않습니다. 현재 소스 모드와 실제 게시 패키지 모드는 별도로 검증해야 하며 샘플이 SDK 전체 기능을 보여주지는 않습니다.

## 샘플 및 문서

`2DMap`을 포함한 8개 NuGet 기반 예제는 [OPNX Samples](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md)에서 확인할 수 있습니다. 비공개 OPNX.V 프로젝트는 필요하지 않습니다.

| 샘플 | 확인할 기능 |
| --- | --- |
| [`RtspViewer`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#rtsp-viewer-실행) | RTSP 수신·FFmpeg 디코딩·MultiView 배치·줌·캡처·영상 창 분리 |
| [`WebRtcViewer`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#webrtc-viewer-실행) | H.264 RTSP→WebRTC 중계·WebView2/브라우저 재생·수신 통계 |
| [`PlaybackTimeline`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#playback-timeline-실행) | 모의 다채널 녹화·이벤트·시간 탐색·선택·표시 설정 |
| [`ControlGallery`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#control-gallery-실행) | WPF 입력·선택·날짜/시간·트리/목록 검색·페이징·알림·트레이 |
| [`SystemMonitoring`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#system-monitoring-실행) | 실시간 CPU·메모리·현재 프로세스·네트워크·디스크 용량·지원 GPU 지표 |
| [`2DMap`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#2dmap-실행) | 도면 편집·도형·이미지·문자·폴리라인·JSON·Undo/Redo·깜빡임 |
| [`ProtocolChat`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#protocol-chat-실행) | TCP·Named Pipe·SharedMemory 공통 채팅·요청응답·시간 초과·취소 |
| [`EntityStore`](https://github.com/OPNXLabs/opnx-samples/blob/master/README.ko.md#entitystore-실행) | 인메모리 CRUD·불변 변경 정보·속성 알림·추적 객체 동일성 |

기존 다섯 WPF 샘플은 OPNX.UI 공통 스타일과 OPNX.V Dark / Graphite / Light 테마, Blue / Teal / Amber 강조색을 사용합니다. WebRtcViewer의 영상 재생은 WebView2의 HTML `<video>`가 담당하며, ProtocolChat과 EntityStore는 콘솔 예제입니다. RtspViewer는 호환되는 FFmpeg 네이티브 DLL이 필요하고 WebRtcViewer는 WebView2 Runtime과 H.264 소스가 필요합니다. PlaybackTimeline은 모의 데이터 UI이며 실제 녹화 영상은 재생하지 않습니다.

## 평가와 코드 활용 범위

- 개인 학습, 연구, 테스트와 비상업적 평가에 사용할 수 있습니다.
- 기업 내부의 비운영 평가, PoC와 기술 검토도 라이선스에 따라 별도 서면 허가 없이 가능합니다.
- 실제 운영, 고객 대상 서비스, 상용 제품·OEM 통합과 재배포에는 사전 서면 허가가 필요합니다.
- 평가용 코드 수정 권한이 상용 제품에 코드를 포함하거나 수정본을 재배포할 권한까지 부여하지는 않습니다.
- OPNX 소유 코드와 의존성의 라이선스는 각각 적용됩니다. 최종 조건은 저장소의 영문 라이선스를 확인하세요.

## 영상 연동과 맞춤 개발

OPNX는 고객의 기존 시스템과 운영 흐름에 영상을 연결하는 맞춤 개발을 함께합니다. 범위를 좁힌 유료 PoC로 기술 적용 가능성을 확인한 뒤, 결과에 따라 본 개발·연동·OEM 공급·공동개발 범위를 합의합니다.

| 프로젝트 요구 | 상담할 적용 범위 |
| --- | --- |
| VMS/NVR 또는 기존 관제 시스템 | 장치 연결, 라이브 표시, 녹화·검색과 운영 UI 연동 |
| RTSP/WebRTC 스트리밍 | 데스크톱·브라우저 전달, 시그널링과 배포 환경 |
| AI·센서 이벤트 | 외부 이벤트의 장치·시각 매핑, 알람과 영상 확인 흐름 연결 |
| 기상 데이터·도로 위험 이벤트 | 데이터 소스 연동, 이벤트 매핑과 개발·실증 협업 |

객체 탐지, 블랙아이스 감지, 기상 연계 도로 위험 처리는 프로젝트 적용 또는 개발·실증 협업의 예시입니다. 완료된 현장 실적, 인증, 검증된 안전 성능이나 현재 일반 공급 중인 OPNX 기능을 의미하지 않습니다.

### 유료 PoC에서 실제 공급까지

1. 기존 시스템, 영상·데이터 인터페이스, 운영 시나리오와 배포 제약을 확인합니다.
2. 착수 전에 좁은 범위의 유료 PoC, 입력 자료, 결과물과 합격 기준을 합의합니다.
3. 검증 결과를 바탕으로 구현·공급·소스 권한·지원·상업적 사용 허가를 서면으로 정합니다.

프로젝트 상담은 **opnx@opnx.kr** 또는 [OPNX 공식 홈페이지](https://www.opnx.kr/)로 문의해 주세요. 연동할 시스템, 필요한 입력·출력과 시연할 업무 흐름 한 가지를 알려주시면 좋습니다. 첫 문의에는 인증 정보나 비공개 영상을 보내지 마세요.

공개 SDK 코드와 샘플은 기술 평가의 시작점입니다. 내부 비운영 평가와 유료 고객 프로젝트는 구분되며, 공개 라이선스가 운영·고객 대상 사용·상용 통합·재배포 권한을 부여하지는 않습니다. 프로젝트에 적합한 경우 SDK 단독 라이선스도 별도로 상담할 수 있습니다.

## 라이선스 및 지원

기존 시스템에 필요한 영상 연동, 범위를 정한 유료 PoC, 맞춤 개발, OEM 공급 또는 공동개발을 상담할 수 있습니다. 개발 결과물, 사용·배포 허가, 소스 제공·수정 권한과 지원 범위는 별도 서면 합의로 정합니다. 문의나 PoC 상담 자체가 이러한 권한을 부여하지는 않습니다.

- 공식 홈페이지: [OPNX](https://www.opnx.kr/)
- 프로젝트 문의: **opnx@opnx.kr**

공개된 OPNX 코드는 source-available이며 오픈소스 라이선스가 아닙니다. 공개 라이선스 조건 안에서 학습·평가·연구·테스트·비상업적 사용과 상업 조직의 내부 비운영 평가·PoC·기술 검토를 허용합니다. 운영·고객 대상 사용·수익 창출 사용·재배포·서브라이선스·상업 제품 또는 서비스 포함을 허용하지는 않습니다. 상업적 사용과 재배포에는 사전 서면 허가가 필요합니다. 최종 조건은 영문 라이선스가 우선하며 의존성과 제3자 고지는 별도로 적용됩니다.

[LICENSE.txt](https://github.com/OPNXLabs/opnx-ui/blob/master/LICENSE.txt) · [LICENSE.ko.txt](https://github.com/OPNXLabs/opnx-ui/blob/master/LICENSE.ko.txt) · [THIRD-PARTY-NOTICES.md](https://github.com/OPNXLabs/opnx-ui/blob/master/THIRD-PARTY-NOTICES.md)

- 보안: [SECURITY.ko.md](https://github.com/OPNXLabs/opnx-ui/blob/master/SECURITY.ko.md)
- 기여: [CONTRIBUTING.ko.md](https://github.com/OPNXLabs/opnx-ui/blob/master/CONTRIBUTING.ko.md)

## 관련 프로젝트

- [OPNX Samples](https://github.com/OPNXLabs/opnx-samples) — OPNX.Lib 및 OPNX.UI 실행 예제
- `OPNX.Lib` — Network, Media, Streaming, Data 및 System 인프라
- `OPNX.V` — OPNX.Lib와 OPNX.UI 기반 영상 플랫폼 애플리케이션

---

> **“강하고 담대하라. 두려워하지 말며 놀라지 말라.”**
>
> — 여호수아 1:9
