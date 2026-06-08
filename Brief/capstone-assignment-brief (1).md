# Capstone Project: Revit Plugin Development

**Course:** Revit Plugins Development  
**Type:** Individual Assignment  
**Deliverable:** Full Working Plugin + Documentation

---

## Objective

Design, research, and develop a Revit plugin that automates a **repetitive task** or solves a **BIM workflow problem** commonly faced by architects, structural engineers, or MEP professionals. You must demonstrate business value, technical competence, and user-centered design.

---

## Project Phases

### Phase 1: Research & Problem Discovery

Identify a real pain point in Revit workflows. Your research must cover:

1. **Problem Statement** — What repetitive task or manual workflow are you automating? Describe the current process step-by-step and explain why it is painful (time, errors, inconsistency).

2. **Target User** — Who benefits? (Architect, structural engineer, MEP coordinator, BIM manager, etc.) What is their typical workflow?

3. **Market Research** — Are there existing tools (commercial plugins, pyRevit scripts, Dynamo workflows) that solve this? What are their limitations? How will yours be different or better?

4. **Business Value** — Quantify the impact:
   - How much time does the manual process take per occurrence?
   - How often is it performed (per project, per day, per phase)?
   - What is the estimated time savings with your plugin?
   - What errors or rework does it eliminate?

### Phase 2: Feature Definition & Planning

1. **Feature List** — Define your plugin's features split into:
   - **Core Features (Must-Have):** The minimum set that delivers value. You must implement all of these.
   - **Nice-to-Have Features:** Enhancements you will implement if time allows.
   - **Future Features (Out of Scope):** Ideas you considered but deliberately excluded from this version, with reasoning.

2. **User Workflow** — Describe the end-to-end user experience:
   - How does the user launch the plugin?
   - What inputs/settings does the user configure?
   - What does the plugin do?
   - What is the output/result?

3. **Technical Approach** — Outline your implementation plan:
   - Which Revit API classes and methods will you use?
   - What is your project structure (commands, models, views, viewmodels, services)?
   - What are the key technical challenges you anticipate?

### Phase 3: Implementation

Build the plugin using the course project template (WPF, MVVM, .NET 4.8). Your plugin must:

- Follow the MVVM pattern taught in class
- Include a WPF user interface
- Use Revit transactions correctly
- Handle errors gracefully (no unhandled crashes)
- Work on at least one sample Revit model

### Phase 4: Demonstration & Documentation

- Live demo and marketing Video of the plugin on a Revit model 
- Brief documentation covering: installation, usage, and known limitations

---



## Technical Requirements

- **Framework:** .NET Framework 4.8, C#, WPF
- **Pattern:** MVVM (ViewModels, Views, Models, Services)
- **Revit Version:** 2022 / 2023 / 2024
- **Template:** Use the course project template (`NGU.RevitPlugin` solution structure)
- **Source Control:** Git repository with meaningful commit history

---

## Academic Integrity

- All code must be your own work. You may use AI tools (GitHub Copilot, ChatGPT, Claude) as learning aids, but you must understand and be able to explain every line of code you submit.
- Cite any external resources, tutorials, or code snippets you referenced.
- Copying another student's plugin idea or code is not permitted.
