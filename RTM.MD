# Requirement Traceability Matrix (RTM)

This matrix maps the stable requirements in the Game Design Document to the implementation and automated verification evidence.

| Requirement ID | Estado | Comportamiento requerido | Evidencia de implementación | Evidencia de verificación |
|---|---|---|---|---|
| AGB-FR-001 | Implementado y probado | Contiene varias habitaciones interconectadas. | `Room.cs`, `Room.Connect()` | `RoomConnectionTests.cs`, `PlayerTests.cs` |
| AGB-FR-002 | Implementado y probado | Muestra la descripción y los objetos visibles al entrar o ejecutar LOOK. | `Program.ShowRoom()` | `RoomTests.cs`, `DoorTests.cs`, `TreasureChestTests.cs` |
| AGB-FR-003 | Implementado y probado | Permite movimiento por una salida disponible y bloquea puertas cerradas. | `Player.TryMove()`, `GoCommand.cs`, `Door.cs` | `PlayerTests.cs`, `DoorTests.cs` |
| AGB-FR-004 | Implementado y probado | Conserva la habitación actual y explica movimientos inválidos o bloqueados. | `Player.TryMove()`, `GoCommand.Execute()` | `PlayerTests.cs`, `DoorTests.cs` |
| AGB-FR-005 | Implementado y probado | Oculta habitaciones oscuras y usa fuentes activas de luz. | `Program.HasLight()`, `Lamp.cs`, `Room.IsLit` | `LampTests.cs`, `GrueCommandTests.cs`, `RoomTests.cs` |
| AGB-FR-006 | Implementado y probado | Interrumpe comandos reconocidos bien formados con el Grue antes de efectos normales. | Validación y bloque Grue en `Program.Main()` | `GrueCommandTests.cs` |
| AGB-FR-007 | Implementado y probado | La lámpara se lleva para usarla y alterna ON/OFF iluminando su ubicación. | `Lamp.cs`, `Lamp.TryUse()`, `UseCommand.cs` | `LampTests.cs`, `ItemUseTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-008 | Implementado y probado | Las habitaciones pueden contener cero o más objetos coleccionables. | `Room._items`, `Room.PlaceItem()` | `ItemTests.cs`, `RoomTests.cs`, `TakeTests.cs` |
| AGB-FR-009 | Implementado y probado | Permite TAKE de un objeto coleccionable del cuarto actual. | `Player.TryTake()`, `TakeCommand.cs` | `TakeTests.cs`, `TreasureChestTests.cs` |
| AGB-FR-010 | Implementado y probado | Permite inventario múltiple y muestra los objetos llevados. | `Player.Inventory`, `InventoryCommand.cs` | `TakeTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-011 | Implementado y probado | Permite DROP y persiste el objeto en la habitación actual. | `Player.TryDrop()`, `DropCommand.cs` | `TakeTests.cs`, `LampTests.cs` |
| AGB-FR-012 | Implementado y probado | Permite USE en objetos llevados con comportamiento utilizable. | `Item.TryUse()`, `UseCommand.cs` | `ItemUseTests.cs`, `LampTests.cs` |
| AGB-FR-013 | Implementado y probado | Aplica comportamiento distinto a lámpara, poción y arma. | `Lamp.cs`, `Potion.cs`, `Weapon.cs` | `ItemUseTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-014 | Implementado y probado | El cofre comienza bloqueado y existen puertas bloqueada y cerrada sin llave. | `Door.cs`, `TreasureChest.cs`, configuración en `Program.cs` | `DoorTests.cs`, `TreasureChestTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-015 | Implementado y probado | OPEN verifica por identidad la llave compatible y no la consume. | `Door.TryOpen()`, `TreasureChest.TryOpen()` | `DoorTests.cs`, `TreasureChestTests.cs` |
| AGB-FR-016 | Implementado y probado | OPEN cambia objetos desbloqueados a abiertos y rechaza repetición abierta. | `Door.TryOpen()`, `TreasureChest.TryOpen()` | `DoorTests.cs`, `TreasureChestTests.cs` |
| AGB-FR-017 | Implementado y probado | INTERACT activa la palanca una vez y habilita su pasaje. | `Lever.cs`, `Lever.TryInteract()`, `InteractCommand.cs` | `LeverTests.cs`, `InteractableTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-018 | Implementado y probado | Las habitaciones pueden contener criaturas. | `Room._goblins`, `Room.PlaceGoblin()` | `GoblinTests.cs` |
| AGB-FR-019 | Implementado y probado | Goblin responde y protege una salida específica. | `Goblin.cs`, `Goblin.TryBlockPassage()` | `GoblinTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-020 | Implementado y probado | El Goblin herir de Healthy a Wounded y luego a Defeated; su derrota libera la salida. | `Player.ReceiveGoblinAttack()`, `Goblin.TryDefeat()` | `GoblinTests.cs`, `ItemUseTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-021 | Implementado y probado | Existe un cofre cerrado con el tesoro contenido. | `TreasureChest.cs`, configuración en `Inner Hall` | `TreasureChestTests.cs` |
| AGB-FR-022 | Implementado y probado | El tesoro queda disponible únicamente después de abrir el cofre. | `TreasureChest.TryOpen()`, `Room.PlaceItem()` | `TreasureChestTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-023 | Implementado y probado | TAKE TREASURE establece victoria mediante identidad del objeto designado. | `Player.Carries(treasure)`, comprobación en `Program.Main()` | `TreasureChestTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-024 | Implementado y probado | Grue y segundo ataque del Goblin terminan el juego con Defeated. | `Player.Defeat()`, `PlayerHealth`, `Goblin.TryBlockPassage()` | `GoblinTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-025 | Implementado y probado | QUIT termina normalmente y permanece seguro en oscuridad. | Rama `QUIT` en `Program.Main()` | `GrueCommandTests.cs`, `InputTests.cs` |
| AGB-RULE-001 | Implementado y probado | Los objetos tienen una ubicación válida: cuarto, inventario o contenedor permitido. | `Room.Items`, `Player.Inventory`, `TreasureChest.ContainedTreasure` | `ItemTests.cs`, `TakeTests.cs`, `TreasureChestTests.cs` |
| AGB-RULE-002 | Implementado y probado | TAKE y DROP transferir objetos entre cuarto e inventario. | `Player.TryTake()`, `Player.TryDrop()` | `TakeTests.cs`, `LampTests.cs` |
| AGB-RULE-003 | Implementado y probado | Las llaves, puertas, Goblin derrotado y pasajes persisten como estado del mundo. | Propiedades privadas y referencias compartidas en `Room`, `Door`, `Lever`, `Goblin` | `DoorTests.cs`, `LeverTests.cs`, `GoblinTests.cs`, `GrueCommandTests.cs` |
| AGB-RULE-004 | Implementado y probado | Rechaza acciones no aplicables al objeto seleccionado sin cambiar estado. | Interfaces y comprobaciones `Try...` | `InteractableTests.cs`, `ItemUseTests.cs`, `DoorTests.cs` |
| AGB-RULE-005 | Implementado y probado | Objetos con una acción compartida producen respuestas distintas. | Implementaciones polimórficas de `IOpenable`, `IInteractable` e `Item.TryUse()` | `DoorTests.cs`, `TreasureChestTests.cs`, `ItemUseTests.cs`, `LeverTests.cs` |
| AGB-NFR-001 | Implementado y probado | Interfaz jugable basada en texto. | Consola en `Program.Main()` y clases de comandos | Ejecución manual y pruebas de consola |
| AGB-NFR-002 | Implementado y probado | Los comandos muestran resultados suficientes y el Grue indica derrota claramente. | Mensajes en comandos y `Program.Main()` | `GrueCommandTests.cs`, todas las pruebas de comandos |
| AGB-NFR-003 | Implementado y probado | Verbos desconocidos, argumentos malformados y objetivos inválidos no producen fallos inesperados. | `FindCommand()`, `HasValidArguments()`, búsquedas con resultados nulos | `InputTests.cs`, `GrueCommandTests.cs` |
| AGB-NFR-004 | Implementado y probado | Provee rutas repetibles para demostrar los escenarios base. | Configuración fija en `Program.cs` | 92 pruebas automatizadas, rutas manuales documentadas |
| AGB-NFR-005 | Implementado y probado | El repositorio contiene solución, proyecto, pruebas y comandos reproducibles. | `AdventureGame.slnx`, `.csproj`, `README.MD` | `dotnet build`, `dotnet test`, `dotnet run` |
| AGB-NFR-006 | Implementado y probado | Los encuentros con Grue tienen narración contextual sin revelar objetos ni aplicar efectos. | `ICommand.DescribeInterruptedAttempt()` y bloque de interrupción | `GrueCommandTests.cs` |
