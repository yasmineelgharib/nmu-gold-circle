# Smart Gam'eya Management System — NMU GOLD CIRCLE (C# WinForms)

A vibrant, **Purple, Glittery & Shiny** C# WinForms (.NET 8) desktop application for **NMU GOLD CIRCLE**, powered by five clean, comment-free core data structures:

1. **Circular Linked List (`CircularLinkedList<T>`)** — Stores all 8 NMU GOLD CIRCLE members in exact rotation order starting with **Abdelfattah Ibrahim (Turn 1 — Teaching Assistant / المعيد ✨)** through **Bassel Abdelmaqsoud (Turn 8 — Final Turn in Cycle)**.
2. **Max-Heap Priority Queue (`EmergencyPriorityQueue`)** — Prioritizes verified emergency payouts by urgency score (1–10) without breaking group accounting or rotation order.
3. **Dual-Index Dictionary (`MemberLookupDirectory`)** — `O(1)` lookup by Member ID or Phone Number.
4. **LIFO Undo Stack (`UndoStack`)** — Records reversible admin actions (`Stack<ActionLog>`) for safe undo.
5. **FIFO Waitlist Queue (`WaitlistQueue`)** — Manages new applicants (`Queue<Applicant>`) when the group is at capacity.

## High-DPI & Animations

- `Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)` in `Program.cs` and `AutoScaleMode = AutoScaleMode.Dpi` on `MainForm`.
- Custom `AnimatedPurpleButton` with hover lift, press-down bounce, glossy top sheen, and gold sparkle flash.
- **Sparkle Celebration ✨** animation triggered manually or automatically when advancing a payout cycle or granting an emergency payout.

## How to Run in Visual Studio

1. Open `SmartGameyaWinForms.csproj` in **Visual Studio 2022** (Windows) and press **F5**, or:
```bash
cd SmartGameyaWinForms
dotnet run
```
