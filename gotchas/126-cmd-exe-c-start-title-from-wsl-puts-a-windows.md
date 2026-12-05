---
id: G126
title: `cmd.exe /c start "title" …` from WSL puts a "Windows cannot find" box on the screen
always: false
members: []
languages: [all]
---

The quotes round `start`'s window title did not survive the trip from a WSL
shell, so `start` took the title for the program, failed, and showed a modal
"Windows cannot find '<title>'" box on the user's desktop; nothing was
started. `powershell.exe -NoProfile -Command "Start-Process -FilePath
python.exe -ArgumentList … -WorkingDirectory … -WindowStyle Hidden"` started
the same process hidden, with no box. `cmd.exe /c start "" <exe>` (an empty
title) started SolidWorks but did not return to WSL within 450 s. See
[connect/10](../entries/connect/10-driving-from-outside-windows.md#launching-a-hidden-helper-from-wsl-not-cmdexe-start-title).
