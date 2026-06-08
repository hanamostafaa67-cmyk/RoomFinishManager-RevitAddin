# RoomFinish Manager

RoomFinish Manager is a Revit 2025 WPF add-in for auditing rooms, preparing room finish schedules, applying finish templates, using AI-assisted finish suggestions, exporting reports, and writing approved finish values back to Revit room parameters.

## Problem Statement

Room finish schedules are often prepared manually by entering floor, wall, ceiling, base/skirting, and ceiling height values room by room. This process is repetitive, easy to miss, and can create inconsistent documentation. RoomFinish Manager helps users scan placed rooms, review missing data, apply consistent finish standards, and update Revit schedule parameters safely.

## Target Users

- Architecture students preparing project documentation
- Architects creating room finish schedules
- BIM coordinators checking room data consistency
- Revit users who need a faster way to review and update room finish parameters

## Main Features

- Scan placed Revit rooms from the active model
- Display room data in a clean WPF DataGrid
- Edit finish fields directly in the table
- Filter rooms by level, status, and room type
- Mark rooms using checkboxes for targeted template or AI application
- Apply built-in finish templates
- Save and reload custom finish templates
- Review status indicators for OK, Missing Data, and Needs Review
- Launch from a professional Revit ribbon button

## AI Features

- Gemini API integration using `GEMINI_API_KEY` from environment variables
- AI Recommendation Preview before changing the table
- AI suggestions include room type, finish values, ceiling height, and reason
- AI suggestions never write directly to Revit
- The user must manually click Apply to Revit after reviewing the table
- Local fallback assistant keeps the demo stable if Gemini quota, API key, internet, or JSON parsing fails
- Explain Missing Data and Generate Summary Report helper actions

## Revit API Features

- Implements `IExternalCommand` for the main command
- Implements `IExternalApplication` for ribbon startup
- Uses `FilteredElementCollector` with `BuiltInCategory.OST_Rooms`
- Reads placed rooms where area is greater than zero
- Reads and writes room parameters using `LookupParameter`
- Writes finish data inside one Revit `Transaction`
- Safely skips missing or read-only parameters and reports warnings
- Handles numeric ceiling height parameters by converting metric input to Revit internal units

## Export and Report Features

- Export the visible room table to CSV for Excel
- Export a TXT summary report
- Export respects current filters
- Reports include total rooms, visible rooms, status counts, room type counts, level counts, and missing data notes
- Option to open exported files after saving

## Dashboard and Charts

- Summary cards for total rooms, OK rooms, Missing Data, Needs Review, and key room types
- Compact chart area for room type distribution
- Compact chart area for status distribution
- Charts update after scanning, filtering, template application, AI application, and manual room type changes

## Workflow

1. Open a Revit model with placed rooms.
2. Launch RoomFinish Manager from the `NGU Tools` ribbon tab.
3. Click Scan Rooms.
4. Filter by level, status, or room type if needed.
5. Check or select rooms to update.
6. Apply a built-in template, custom template, or AI suggestion.
7. Review the table and edit values manually if needed.
8. Export CSV or summary reports if needed.
9. Click Apply to Revit to write approved values to room parameters.

## Installation

1. Build the project:

```powershell
dotnet build RoomFinishManager\RoomFinishManager\RoomFinishManager.csproj
```

2. Confirm the compiled DLL exists, for example:

```text
RoomFinishManager\RoomFinishManager\bin\Debug\net8.0-windows\RoomFinishManager.dll
```

3. Copy or create the add-in manifest:

```text
%AppData%\Autodesk\Revit\Addins\2025\RoomFinishManager.addin
```

4. Use `RoomFinishManager.addin.example` as a template.

## Updating the .addin File Path

In the `.addin` file, update both `Assembly` entries so they point to the actual DLL path on your machine.

Example:

```xml
<Assembly>C:\Your\Path\RoomFinishManager\RoomFinishManager\bin\Debug\net8.0-windows\RoomFinishManager.dll</Assembly>
```

The `FullClassName` values should remain:

```text
RoomFinishManager.App
RoomFinishManager.Commands.RoomFinishCommand
```

## Launching from the Revit Ribbon

After installing the `.addin` file and restarting Revit 2025:

1. Open Revit.
2. Open a project with rooms.
3. Go to the `NGU Tools` ribbon tab.
4. Open the `Room Tools` panel.
5. Click `RoomFinish Manager`.

The command is also still available from Add-Ins > External Tools if the command manifest entry is kept.

## Step-by-Step Use

1. Click Scan Rooms.
2. Review the room table.
3. Use filters to focus on a level, status, or room type.
4. Check rooms in the Apply column, or select rows in the table.
5. Choose a built-in or custom template and click Apply Template.
6. Or enter an AI instruction and click Generate AI Suggestion.
7. Review the AI Recommendation Preview.
8. Click Apply AI Suggestion to checked/selected rooms.
9. Edit any finish values manually if needed.
10. Export CSV or summary report if needed.
11. Click Apply to Revit.

## Known Limitation

The plugin writes finish data to Revit room parameters for schedules and documentation. It does not physically apply materials to walls, floors, or ceilings yet.

## Future Improvements

- Apply actual Revit materials to model surfaces
- Add project-specific template libraries
- Add stronger duplicate room number checks
- Add import from Excel or CSV
- Add advanced schedule validation
- Add more configurable AI prompts and standards

## Author

RoomFinish Manager was created as a Revit API final project by Hanaa for architecture/BIM workflow automation.
