# Revit API Student Projects Portfolio

> 7 graduation-ready Revit plugin projects for beginner API developers  
> Scope: 1 month per project | Stack: C# / WPF / Revit API 2024+

---

## Project 1: Room Finisher

### Description

A Revit plugin that reads all rooms in the active model and displays them in a WPF DataGrid where students can bulk-edit room finishing parameters (wall finish, floor finish, ceiling finish, ceiling height, base finish) across dozens of rooms at once. Instead of opening each room's properties one by one, students fill an entire schedule in a spreadsheet-like interface and push all changes back to Revit in a single click.

### Business Value

- **Time saved:** A typical graduation project has 40-80 rooms. Filling finish schedules manually takes 2-4 hours. This tool reduces it to 15-20 minutes.
- **Error reduction:** Manual entry leads to typos and inconsistencies (e.g., "Ceramic Tile" vs "ceramic tile" vs "Ceramic"). The plugin enforces consistent values through dropdown selections.
- **Professional output:** Architecture firms spend significant time on finish schedules for construction documents. This tool mimics what firms pay for in commercial BIM management software.
- **Reusable templates:** Students can save a finish template from one project and apply it to another, useful when multiple students work on similar building types.

### Features

1. **Room Scanner** — Reads all rooms from the model using `FilteredElementCollector`, grouped by level
2. **Editable DataGrid** — Displays rooms in a WPF DataGrid with inline editing for:
   - Wall Finish
   - Floor Finish
   - Ceiling Finish
   - Ceiling Height
   - Base/Skirting Finish
3. **Dropdown Value Lists** — Pre-populated dropdowns with common finishes (Ceramic Tile, Marble, Paint, Gypsum Board, etc.) plus custom entry
4. **Level Filter** — Filter rooms by level to work floor-by-floor
5. **Bulk Apply** — Select multiple rooms and apply the same finish to all at once
6. **Template Save/Load** — Export current finish assignments to JSON, import and apply to a different project
7. **Write to Revit** — Push all changes back to Revit room parameters in a single transaction
8. **Change Highlighting** — Modified cells highlighted in yellow before committing
9. **Search & Filter** — Search rooms by name, number, or department
10. **Undo Support** — Revert changes before committing to Revit

---

## Project 2: Sheet Machine

### Description

A Revit plugin that automates the creation of drawing sheets and placement of views. Students select views from a categorized checklist (floor plans, sections, elevations, 3D views), choose a title block family, define a naming/numbering convention, and the plugin generates all sheets with views placed and centered automatically. Optionally batch-exports all sheets to PDF.

### Business Value

- **Time saved:** Creating 20-40 sheets manually (create sheet, name it, number it, drag view, align view) takes 3-5 hours. This tool does it in under 5 minutes.
- **Consistency:** All sheets follow the same numbering convention, title block, and view placement logic. No misaligned views or forgotten sheets.
- **Last-minute changes:** When professors request re-ordering or renumbering sheets before submission, students can regenerate the entire sheet set instead of manually renaming 30+ sheets.
- **Industry relevance:** Large architecture firms use similar automation. Students learn a workflow they will encounter professionally.

### Features

1. **View Browser** — Lists all views in the project, categorized by type:
   - Floor Plans
   - Ceiling Plans
   - Sections
   - Elevations
   - 3D Views
   - Schedules
   - Drafting Views
2. **Multi-Select Checklist** — Check/uncheck views to include on sheets
3. **Title Block Selector** — Dropdown of all title block families loaded in the project
4. **Auto-Numbering** — Configurable numbering rules:
   - Prefix by discipline (A-001, A-002 for Architectural)
   - Sequential numbering
   - Custom format string
5. **Sheet Naming** — Auto-generate sheet names from view names or custom naming template
6. **View Placement** — Automatically place each view centered on its sheet
7. **Multi-View Sheets** — Option to place multiple small views on a single sheet (e.g., 4 detail views per sheet)
8. **Batch PDF Export** — Export all generated sheets to PDF in one click with configurable output folder
9. **Preview List** — Shows a preview table of what will be created before executing
10. **Sheet Deletion** — Option to clear previously auto-generated sheets before regenerating

---

## Project 3: Smart Tagger

### Description

A Revit plugin that batch-tags elements across one or multiple views with intelligent placement control. Unlike Revit's native "Tag All Not Tagged" command (which tags one category at a time in the active view with no placement options), Smart Tagger lets students select multiple categories, configure tag position offsets, choose orientation, filter which elements to tag, and execute across multiple views simultaneously.

### Business Value

- **Goes beyond native Revit:** The built-in "Tag All Not Tagged" offers no placement control, no multi-view support, and no element filtering. Students demonstrate they can improve on native Revit functionality.
- **Time saved:** Tagging all doors, windows, rooms, and walls across 10 floor plans takes 30-60 minutes manually. This tool does it in under 2 minutes.
- **Presentation quality:** Configurable offsets prevent tags from overlapping elements or each other, producing cleaner drawings without manual adjustment.
- **Annotation completeness:** Professors deduct marks for untagged elements. This tool ensures nothing is missed.

### Features

1. **Multi-Category Selection** — Tag multiple categories in one operation:
   - Doors
   - Windows
   - Rooms
   - Walls
   - Furniture
   - Columns
2. **Tag Family Selector** — Pick which tag family to use per category from loaded families
3. **Placement Options** — Configure tag position relative to element:
   - Center
   - Above
   - Below
   - Left / Right
   - Custom X/Y offset
4. **Tag Orientation** — Horizontal, vertical, or auto-rotate to match element orientation
5. **Multi-View Batch** — Select multiple views from a checklist, tag all in one operation
6. **Skip Already Tagged** — Detect and skip elements that already have tags to avoid duplicates
7. **Element Filter** — Filter which elements to tag by:
   - Parameter value (e.g., only tag exterior doors)
   - Phase
   - Workset
8. **Leader Line Option** — Toggle leader lines on/off with configurable length
9. **Preview Count** — Show how many elements will be tagged per category before executing
10. **Tag Report** — Summary after execution: X doors tagged, Y windows tagged, Z skipped

---

## Project 4: Section Generator

### Description

A Revit plugin that streamlines section view creation. Students pick two points on a floor plan, and the plugin creates a properly oriented building section with automatic naming, configurable crop region, and far clip distance. Supports creating multiple sections in sequence and optionally placing them on sheets. Replaces the multi-step manual process of drawing section lines, adjusting crop regions, renaming views, and setting depth.

### Business Value

- **Workflow simplification:** Creating a section in Revit natively requires 5 separate steps (select tool, draw line, open view, adjust crop, rename). This plugin reduces it to 2 clicks + automatic configuration.
- **Consistent naming:** Sections auto-named following a convention (Section A-A, Section B-B, etc.) ensuring drawing standards compliance.
- **Graduation project speed:** Students typically need 6-12 sections for their project. Setting up each one properly takes 5-10 minutes manually. This tool creates all 12 in under 5 minutes.
- **Design exploration:** Quick section creation encourages students to explore more cuts through their building, improving design understanding.

### Features

1. **Interactive Point Picking** — Click two points on a floor plan to define the section line
2. **Auto-Orientation** — Section automatically faces the correct direction based on pick order
3. **Flip Direction** — One-click button to flip which side the section looks from
4. **Auto-Naming** — Sequential naming: Section A-A, Section B-B, etc. with configurable prefix
5. **Crop Region Control** — Adjustable:
   - View depth (far clip offset)
   - Height above and below cut plane
   - Width extension beyond picked points
6. **Detail Level Selector** — Set the view detail level (Coarse, Medium, Fine)
7. **Scale Selector** — Set the view scale (1:50, 1:100, 1:200, etc.)
8. **Batch Mode** — Create multiple sections in sequence without reopening the tool
9. **Place on Sheet** — Optionally select an existing sheet and auto-place the section view
10. **Section Index** — WPF list showing all sections created in the current session with click-to-open

---

## Project 5: Model Checker

### Description

A Revit plugin that audits the BIM model for common quality issues and produces an interactive error report. Checks for unplaced rooms, rooms with zero area, untagged elements, missing parameter values, duplicate room names/numbers, and other common student mistakes. Results appear in a categorized list where clicking any item zooms to the problem element in Revit.

### Business Value

- **Grade protection:** Professors evaluate model quality as part of the graduation project grade. Common penalties include missing room tags, unbounded rooms, and incomplete schedules. This tool catches issues before submission.
- **Self-review tool:** Students can audit their own work without waiting for professor feedback, enabling iterative improvement.
- **Professional practice:** BIM coordination in firms relies on model checking tools (Navisworks, Solibri). Students learn the concept of automated quality gates.
- **Error pattern learning:** The tool doesn't just find errors — it helps students understand what constitutes a well-structured BIM model.

### Features

1. **Room Checks:**
   - Unplaced rooms (not in model)
   - Rooms with zero area (unbounded)
   - Duplicate room names
   - Duplicate room numbers
   - Rooms missing department parameter
2. **Element Tag Checks:**
   - Untagged doors in plan views
   - Untagged windows in plan views
   - Untagged rooms (missing room tags)
3. **Parameter Completeness Checks:**
   - Doors missing fire rating parameter
   - Walls missing assembly description
   - Rooms missing finish parameters (wall/floor/ceiling)
4. **Geometry Checks:**
   - Walls shorter than minimum threshold
   - Overlapping rooms
   - Rooms on wrong level
5. **Click-to-Zoom Navigation** — Click any error in the list, Revit zooms to and highlights the element
6. **Severity Levels** — Errors categorized as:
   - Critical (will cause schedule/export issues)
   - Warning (may affect documentation quality)
   - Info (suggestions for improvement)
7. **Error Grouping** — Group by category (Rooms, Doors, Windows, Walls) or by severity
8. **Re-Check Button** — Re-run checks after fixing issues to verify resolution
9. **Summary Dashboard** — Total errors, warnings, and info items with progress bar showing model health score
10. **Export Report** — Generate an HTML report with error details, element IDs, and screenshots for professor review

---

## Project 6: Quick Renderer

### Description

A Revit plugin that batch-exports 3D views as high-quality images with configurable visual styles, resolution, and sun position. Students select multiple 3D views from a list, choose export settings, and generate all images at once. Includes a sun position slider that adjusts shadow casting by time of day, helping students pick the most photogenic lighting for their presentation boards.

### Business Value

- **Batch automation:** Revit's native image export works one view at a time. Exporting 10 perspective views with specific settings takes 20-30 minutes manually. This tool does it in 2 minutes.
- **Presentation quality:** Students can experiment with multiple sun positions and visual styles to find the best rendering for each view, then export all finals in one batch.
- **No additional software cost:** Unlike Enscape, V-Ray, or Lumion (all paid), this tool uses Revit's built-in rendering engine and export capabilities — free for students.
- **Consistent output:** All images exported with the same resolution, format, and naming convention, ready for presentation board layout.

### Features

1. **3D View List** — Display all 3D views (perspective and isometric) with thumbnail previews
2. **Multi-Select** — Check multiple views for batch export
3. **Resolution Presets** — Common sizes:
   - HD (1920x1080)
   - 2K (2560x1440)
   - 4K (3840x2160)
   - Custom width x height
4. **Visual Style Selector** — Per-view or global:
   - Realistic
   - Shaded
   - Consistent Colors
   - Hidden Line
   - Wireframe
5. **Image Format** — PNG, JPEG (with quality slider), BMP, TIFF
6. **Sun Position Slider** — Adjust time of day (6:00 AM to 8:00 PM) to control shadow direction and length
7. **Date Selector** — Pick date to control sun angle (summer vs winter shadows)
8. **Output Folder** — Browse for destination folder with auto-naming by view name
9. **Naming Convention** — Configurable: `{ViewName}_{Resolution}_{Style}.png`
10. **Export Progress** — Progress bar showing current view being exported with estimated time remaining

---

## Project 7: VR Exporter

### Description

A Revit plugin that exports the current 3D view as a web-ready VR experience. The plugin extracts model geometry, converts it to glTF/GLB format, generates a self-contained HTML file using A-Frame (open-source WebVR framework), and opens it in the default browser. Students and professors can immediately explore the graduation project in VR using any headset (Meta Quest, HTC Vive) or navigate in 3D on desktop/mobile — no additional software installation needed.

### Business Value

- **Wow factor for graduation:** Students present their projects in VR directly in the browser. Professors and jury members put on a headset and walk through the building. No other student tool offers this.
- **Zero cost:** Uses entirely free and open-source tools (A-Frame, SharpGLTF). No Enscape, Twinmotion, or Unity license needed.
- **Shareable:** The output is a single HTML file + GLB model. Students can email it, put it on a USB drive, host it on GitHub Pages, or share a QR code for mobile viewing.
- **Cross-platform:** Works on any device with a browser — VR headsets, laptops, tablets, phones. No app installation required.
- **Industry trend:** Web-based model viewers (Speckle, BIM360, Arkio) are becoming standard in architecture firms. Students learn the concept of model-to-web pipelines.

### Features

1. **One-Click Export** — Single button: "View in VR" exports and launches in browser
2. **Geometry Extraction** — Uses Revit `CustomExporter` / `IExportContext` to extract:
   - Mesh geometry (vertices, faces, normals)
   - Material colors and basic textures
   - Element transforms and hierarchy
3. **glTF/GLB Conversion** — Converts extracted geometry to glTF Binary (.glb) using SharpGLTF NuGet package
4. **A-Frame HTML Generation** — Auto-generates a complete HTML file with:
   - A-Frame library loaded from CDN
   - Model embedded as `<a-entity gltf-model>`
   - Sky/environment background
   - WASD + mouse look navigation
   - VR mode button for headset users
5. **Material Mapping** — Maps Revit material appearance (color, transparency) to glTF PBR materials
6. **Sun Position Sync** — Reads Revit `SunAndShadowSettings` and creates matching directional light in A-Frame
7. **Navigation Controls** — Desktop: orbit + pan + zoom. VR: teleport movement + snap turning
8. **Auto-Launch** — Opens generated HTML in default browser immediately after export
9. **QR Code Generator** — If hosted on local server, generates QR code for mobile/headset access
10. **Export Options:**
    - Model detail level (Coarse/Medium/Fine — affects file size)
    - Include/exclude categories (hide furniture, MEP, structure)
    - Texture quality (Low/Medium/High)
    - Ground plane toggle

---

## Appendix: Technology Stack

### Common Across All Projects

| Component | Technology |
|-----------|-----------|
| Language | C# |
| UI Framework | WPF + MVVM |
| Target | Revit 2024 / 2025 Add-in |
| Plugin Entry | `IExternalApplication` (ribbon) + `IExternalCommand` (buttons) |
| Panels | `DockablePaneProvider` for persistent panels |
| Data Binding | `ObservableCollection<T>`, `INotifyPropertyChanged` |
| Commands | `ICommand` / `RelayCommand` |

### Project-Specific Dependencies

| Project | NuGet / Library |
|---------|----------------|
| Room Finisher | Newtonsoft.Json (template save/load) |
| Sheet Machine | None (pure Revit API) |
| Smart Tagger | None (pure Revit API) |
| Section Generator | None (pure Revit API) |
| Model Checker | Newtonsoft.Json (report export) |
| Quick Renderer | None (pure Revit API) |
| VR Exporter | SharpGLTF (glTF conversion) |

### Key Revit API Classes by Project

| Project | Primary API Classes |
|---------|-------------------|
| Room Finisher | `Room`, `Parameter`, `FilteredElementCollector`, `Transaction` |
| Sheet Machine | `ViewSheet`, `Viewport`, `View`, `FamilySymbol`, `PrintManager` |
| Smart Tagger | `IndependentTag`, `Reference`, `BoundingBoxXYZ`, `View` |
| Section Generator | `ViewSection`, `BoundingBoxXYZ`, `Transform`, `UIDocument.Selection` |
| Model Checker | `FilteredElementCollector`, `UIDocument.ShowElements`, `Parameter` |
| Quick Renderer | `ImageExportOptions`, `View3D`, `SunAndShadowSettings`, `DisplayStyle` |
| VR Exporter | `CustomExporter`, `IExportContext`, `RenderNode`, `Material` |

---

## Appendix: Difficulty & Selection Guide

| Project | Difficulty | API Depth | WPF Complexity | Best For Student Who... |
|---------|:---:|:---:|:---:|---|
| Smart Tagger | ★☆☆ | Basic | Simple list + checkboxes | Wants a quick confidence-building win |
| Room Finisher | ★☆☆ | Basic | DataGrid (intermediate) | Is detail-oriented, works on large models |
| Sheet Machine | ★★☆ | Intermediate | ListView + multi-step | Needs to produce many drawing sheets |
| Model Checker | ★★☆ | Intermediate | TreeView + navigation | Cares about model quality and BIM standards |
| Section Generator | ★★☆ | Intermediate | Minimal (mostly API) | Enjoys geometry and 3D math concepts |
| Quick Renderer | ★★☆ | Intermediate | Sliders + preview | Focuses on visual presentation |
| VR Exporter | ★★★ | Advanced | Minimal (mostly API + web) | Wants the most impressive graduation demo |
