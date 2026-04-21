Stopwatch Application (C# Windows Forms)

Overview:

This project is a Stopwatch Application built using C# and Windows Forms.
It demonstrates event-driven programming, timer handling, and file operations in a desktop application.

The stopwatch supports tracking time in HH:MM:SS:MS format, along with additional features like lap recording and saving results.

Features:

* Start / Stop functionality
* Reset timer to initial state
* Real-time time tracking (Hours : Minutes : Seconds : Milliseconds)
* Lap recording using ListBox
* Save lap times to a text file (`laps.txt`)

Technologies Used:

* C#
* .NET Windows Forms
* Visual Studio

How It Works:

* A `Timer` control triggers updates at regular intervals.
* Time is tracked using variables for hours, minutes, seconds, and milliseconds.
* The UI is updated dynamically using event handlers.
* Lap times are stored in a `ListBox`.
* Data is saved using file handling (`System.IO`).

Key Concepts Used:

* Event-driven programming
* Windows Forms controls (Button, Label, ListBox, Timer)
* Conditional logic
* String formatting (`D2`, `D3`)
* File handling in C#

Sample Output:

00:01:12:45
00:01:15:10
00:01:20:78

Output File:

* `laps.txt` → Stores all recorded lap times

Learning Outcomes:

* Understanding of Windows Forms UI development
* Working with timers and real-time updates
* Handling user interactions through events
* Implementing basic file operations


Author:

Developed as part of C# learning and practice.
