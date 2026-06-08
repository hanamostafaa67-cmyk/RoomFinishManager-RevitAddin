# Submission Notes - RoomFinish Manager

## What Was Implemented

RoomFinish Manager is a Revit 2025 WPF add-in that scans placed rooms, displays them in an editable room finish table, applies finish templates, provides AI-assisted recommendations, exports reports, and writes approved finish values back to Revit room parameters.

Implemented parts include:

- Revit external command that opens the WPF window
- Revit external application that adds a ribbon tab, panel, and push button
- Room scanning with `FilteredElementCollector`
- Editable WPF DataGrid for room finish data
- Level, status, and room type filters
- Built-in finish templates
- Custom template save and reload
- AI Recommendation Preview using Gemini when available
- Local fallback assistant for stable demos
- Apply AI suggestion to checked or selected rooms
- Apply to Revit with transaction-based parameter writing
- CSV export
- TXT summary export
- Dashboard cards and compact distribution charts

## What Is Working

- Scan Rooms works for placed rooms with area greater than zero.
- Finish fields can be edited directly in the table.
- Room Type can be changed from a ComboBox.
- Built-in and custom templates can be applied to checked or selected rooms.
- AI suggestions can be generated, previewed, applied to the table, or saved as templates.
- Apply to Revit writes finish values successfully to room parameters.
- Ceiling Height supports text and numeric/length parameters.
- Blank Ceiling Height values are skipped without warnings.
- CSV and summary exports work with the current visible/filtered table.
- Ribbon launch works from `NGU Tools > Room Tools > RoomFinish Manager`.

## Main Demo Workflow

1. Open Revit 2025 and load a model with placed rooms.
2. Go to `NGU Tools`.
3. Click `RoomFinish Manager`.
4. Click Scan Rooms.
5. Filter by level, status, or room type.
6. Check one or more room rows.
7. Apply a finish template or generate an AI suggestion.
8. Review the table values.
9. Export CSV or summary report if desired.
10. Click Apply to Revit.
11. Open or refresh a Revit room schedule to confirm the values.

## AI Fallback Note

Gemini API is used when available. If quota, API key, internet, or JSON parsing fails, a local fallback assistant keeps the demo stable. The fallback reads the instruction text and suggests practical finish sets for kitchens, bathrooms, offices, lobbies, and general rooms.

AI suggestions only update the preview or table. They never write directly to Revit. Revit is updated only when the user clicks Apply to Revit.

## Known Limitation

The plugin writes finish data to Revit room parameters for schedules and documentation. It does not physically apply materials to walls, floors, or ceilings yet.

## Suggested Jury Demo Steps

1. Show the Revit ribbon button under `NGU Tools`.
2. Open RoomFinish Manager.
3. Click Scan Rooms and show the table filling with rooms.
4. Use the level/status/room type filters.
5. Check a bathroom or kitchen room.
6. Apply a built-in template and show the table updating.
7. Generate an AI suggestion and show the preview first.
8. Apply the AI suggestion to checked rooms and explain that it still does not modify Revit yet.
9. Export CSV or Summary.
10. Click Apply to Revit and show the success message.
11. Confirm the values in Revit room parameters or a schedule.

## Files and Folders to Submit

Submit these project files and folders:

- `README.md`
- `SUBMISSION_NOTES.md`
- `RoomFinishManager.addin.example`
- `.gitignore`
- `RoomFinishManager/RoomFinishManager.slnx`
- `RoomFinishManager/RoomFinishManager/RoomFinishManager.csproj`
- `RoomFinishManager/RoomFinishManager/App.cs`
- `RoomFinishManager/RoomFinishManager/Commands/`
- `RoomFinishManager/RoomFinishManager/Models/`
- `RoomFinishManager/RoomFinishManager/Services/`
- `RoomFinishManager/RoomFinishManager/ViewModels/`
- `RoomFinishManager/RoomFinishManager/Views/`

Do not submit `bin/`, `obj/`, `.vs/`, or local build/cache files.
