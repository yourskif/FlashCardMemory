FlashCardMemory

FlashCardMemory is an application for learning foreign words using the method of spaced repetition.
The project is built with a multi-layer architecture and includes several client interfaces (WinForms, Web, Console) that all share the same business logic.

The primary application that satisfies the project requirements (technical assignment) is FlashCardMemory.WinForms.

Architecture

The project is structured according to clear separation-of-responsibility principles:

+------------------------------+
|         Presentation         |
| (WinForms, Web, Console UI) |
+-------------+----------------+
              |
              v
+------------------------------+
|        Domain Layer          |
| (TrainingService, Card,      |
|  User, logic and rules)      |
+-------------+----------------+
              |
              v
+------------------------------+
|     Persistence Layer        |
| (EF Core, SQLite, DbContext) |
+------------------------------+

Layer descriptions

Presentation (UI)
Contains all client interfaces: WinForms (main), Web (additional), and Console (demo).
All UI layers consume the same domain logic.

Domain
A standalone business-logic library that implements spaced repetition: 12 boxes, intervals, error handling, “hard words”, and next-card selection.

Persistence
A data-access layer built with EF Core + SQLite (flashcards.db).

Roles and differences between FlashCardMemory projects
Domain

Independent business-logic library (TrainingService, Card, User).
Does not depend on UI or database.

FlashCardMemory.Persistence

EF Core + SQLite, database mappings, FlashcardsDbContext, and initial seeding.

FlashCardMemory.WinForms (main application according to the assignment)

Windows Desktop UI. Implements:

spaced-repetition training (word → show definition → know / don’t know)

box and interval logic

“hard words” detection

admin panel (CRUD for cards and users)

JSON import

full status view of vocabulary (Box, ErrorCount, IsHard, NextShowTime)

This is the project that produces an executable and is published as a GitHub Release.

FlashCardMemory.Web

Additional ASP.NET Core MVC UI that mirrors WinForms functionality in a web environment.
Shows that the architecture supports multiple client interfaces.

FlashCardMemory.Console

A demo console client that demonstrates domain logic without a graphical interface.

FlashCardMemory (legacy)

The original prototype from early development.
Kept for historical reasons.

FlashCardMemory.Tests

Unit tests verifying core logic of TrainingService:

box transitions

incorrect answer handling

setting IsHard

interval generation

next-card selection

AllCardsFinished logic

Release (Windows Application)

A prepared, ready-to-run Windows build is available under GitHub → Releases.

After downloading and extracting the ZIP:

Run:

FlashCardMemory.WinForms.exe


The application will automatically create a SQLite database file:

flashcards.db


in the same directory.

Global administrator

To enter Admin Mode:

login: admin
password: admin123


The administrator can:

create users

add and edit cards

view full card status (box, errors, hard words)

import vocabulary from JSON

Test vocabulary (JSON)

A sample vocabulary file is included:

cards_ua.json


It can be imported via WinForms Admin Panel:

Admin → Import Cards

Training logic

Training consists of:

Showing a word

Showing the definition

Choosing “know” or “don’t know”

Fully implemented spaced-repetition rules:

12 boxes (0–11)

predefined intervals

next-card selection:

overdue cards (Box 1–11),

from them — card with the highest Box,

if none — new cards (Box 0)

“hard words” after more than 10 errors (IsHard)

training completes when all cards are in Box 11 or marked as hard (AllCardsFinished)

Running WinForms

Download the ZIP Release.

Extract it.

Run:

FlashCardMemory.WinForms.exe


Log in as administrator:

admin / admin123


Create users.

Import cards_ua.json or add your own cards.

Start training.

Repository structure
Domain/
FlashCardMemory.Persistence/
FlashCardMemory.WinForms/
FlashCardMemory.Web/
FlashCardMemory.Console/
FlashCardMemory/
FlashCardMemory.Tests/
README.md