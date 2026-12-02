
#### 2. Crear `RTM.MD` (Requirement Traceability Matrix)
Crea un archivo llamado exactamente **`RTM.MD`** en la raíz y pega esto (esto mapea lo que el profesor pidió en la Lección 00):

```markdown
# Requirement Traceability Matrix (RTM)

La siguiente matriz demuestra cómo los requisitos funcionales especificados en el *Game Bible* (GDD) han sido implementados en el código fuente y verificados a través de pruebas automatizadas.

| Requirement ID | Required Behavior | Implementation (Source File/Class) | Verification (Test / Evidence) |
| :--- | :--- | :--- | :--- |
| AGB-FR-001, FR-002 | Habitaciones interconectadas y descripción visible. | `Room.cs`, `Connect()`, `Program.ShowRoom()` | `RoomTests.cs`, `PlayerTests.cs` |
| AGB-FR-003, FR-004 | Movimiento válido e inválido (bloqueado). | `Player.TryMove()`, `GoCommand.cs` | `PlayerTests.cs`, `DoorTests.cs` |
| AGB-FR-005, FR-006 | Habitaciones oscuras ocultan cosas y el Grue mata. | `Program.HasLight()`, Bloque Grue en `Program.cs` | `GrueCommandTests.cs` |
| AGB-FR-007 | La lámpara ilumina (encendida/apagada). | `Lamp.cs`, `Lamp.TryUse()`, `UseCommand.cs` | `LampTests.cs` |
| AGB-FR-008 a FR-011 | Colección de ítems, TAKE, INVENTORY, DROP. | `Item.cs`, `Player.TryTake()`, `Player.TryDrop()` | `TakeTests.cs`, `ItemTests.cs` |
| AGB-FR-012, FR-013 | Diferentes comportamientos de los ítems con USE. | `Item.TryUse()` (virtual), `Potion.cs`, `Weapon.cs` | `ItemUseTests.cs` |
| AGB-FR-014, FR-015, FR-016 | Puertas cerradas, llaves compatibles, abrir puertas. | `Door.cs`, `OpenCommand.cs`, `Room.FindOpenable()` | `DoorTests.cs` |
| AGB-FR-017 | La palanca habilita un pasaje previamente inaccesible. | `Lever.cs`, `InteractCommand.cs` | `LeverTests.cs` |
| AGB-FR-018, FR-019, FR-020 | Criaturas (Goblin), guardia de salida, heridas/muerte. | `Goblin.cs`, `Player.ReceiveGoblinAttack()` | `GoblinTests.cs` |
| AGB-FR-021, FR-022, FR-023 | Cofre del tesoro bloqueado, libera tesoro, victoria final. | `TreasureChest.cs`, Lógica de victoria en `Program.cs` | `TreasureChestTests.cs`, `GrueCommandTests.cs` |
| AGB-FR-024, FR-025 | Fin del juego por derrota y por comando QUIT. | Chequeo `IsDefeated` y `QUIT` en `Program.cs` | `GrueCommandTests.cs` |
| AGB-NFR-001 a 005 | Interfaz de texto robusta, determinista, que compila. | `Program.cs` (patrón Command), `AdventureGame.csproj` | Pruebas unitarias automatizadas. |