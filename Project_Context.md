\# RoomFinish Manager — Revit API Final Project



\## Project Idea



RoomFinish Manager is a Revit plugin that helps architects and students prepare room finish schedules faster.



The plugin scans all rooms in the active Revit model and displays them in a WPF table. The user can review room names, numbers, levels, areas, and finish fields, then edit or bulk-apply finishes. After reviewing the table, the user clicks Apply to Revit, and the plugin writes the finish values back to Revit room parameters using a Transaction.



\## Problem



Preparing room finish schedules manually is repetitive and time-consuming. In Revit, users often need to enter finishes room by room, such as floor finish, wall finish, ceiling finish, base/skirting finish, and ceiling height. This can create missing values, inconsistent names, and mistakes.



\## Target User



The target users are architecture students, architects, and BIM coordinators who need to prepare room finish schedules for drawings, reports, or project documentation.



\## Core Features



1\. Scan all placed rooms in the active Revit model.

2\. Display rooms in a WPF DataGrid.

3\. Show room number, room name, level, area, room type, floor finish, wall finish, ceiling finish, base finish, ceiling height, and status.

4\. Classify rooms using room name or department.

5\. Detect missing room names, missing room numbers, zero-area rooms, duplicate room numbers, and missing finish values.

6\. Allow searching by room name or room number.

7\. Allow filtering by level.

8\. Allow bulk applying finish templates.

9\. Write finish values back to Revit using one Transaction.

10\. Show a success/error summary.



\## AI Smart Fill Feature



AI is an optional feature, not the main project.



The AI should help convert natural language instructions into finish rules. It should not directly modify Revit.



Example:

User writes:

"Set all bathrooms to ceramic floor, ceramic wall, moisture resistant gypsum ceiling, and 2.7m ceiling height."



The AI converts this into structured finish rules. The plugin previews the result in the table. The user reviews it, then clicks Apply to Revit.



The plugin must still work normally even if AI fails, internet is unavailable, or API quota is exceeded.



\## Suggested Structure



Commands:



\* RoomFinishCommand.cs



Models:



\* RoomFinishItem.cs

\* FinishTemplate.cs

\* FinishRule.cs



Services:



\* RoomCollectorService.cs

\* RoomClassificationService.cs

\* RoomAuditService.cs

\* RoomFinishWriterService.cs

\* GeminiService.cs



ViewModels:



\* RoomFinishViewModel.cs

\* RelayCommand.cs

\* ViewModelBase.cs



Views:



\* RoomFinishWindow.xaml

\* RoomFinishWindow.xaml.cs



\## Implementation Order



1\. Set up the Revit plugin project.

2\. Create a command that opens a WPF window.

3\. Scan Revit rooms.

4\. Display rooms in a DataGrid.

5\. Add room audit and classification.

6\. Add search and level filtering.

7\. Add finish templates.

8\. Add Apply to Revit using Transaction.

9\. Test on a sample model.

10\. Add AI Smart Fill only after the main plugin works.



