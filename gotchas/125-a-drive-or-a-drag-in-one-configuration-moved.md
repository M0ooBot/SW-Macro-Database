---
id: G125
title: A drive or a drag in one configuration moved components in the others
always: false
members: [IAssemblyDoc.AddMate5, IDragOperator.Drag, IComponent2.Transform2]
languages: [all]
---

In an assembly with four configurations and gear mates on in all of them, a
temporary drive mate turned in one configuration and deleted, and drags undone
by `Transform2` puts in one configuration, each left components moved in
**every** configuration, including a gear that the drive did not turn in its
own configuration; a relative angle that had read 236.6°, 287.9°, 236.6° and
91.7° across the four read 287.9° in all of them. Re-putting a recorded frame
for every component in every configuration fixed it, but took two rounds: the
first round's puts in later configurations disturbed earlier ones once. Which
step moved the other configurations was not separated. Record every
configuration's frames before driving or dragging, restore in a loop until a
verify pass is clean. SolidWorks 2024 SP5 (32.5.0). See
[assemblies/17](../entries/assemblies/17-turn-a-mechanism-with-a-temporary-drive.md#putting-every-configuration-back).
