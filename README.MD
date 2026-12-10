# Adventure Game - COMP2400 OOP Project

Un juego de aventuras basado en texto desarrollado en C# como proyecto final para el curso de Programación Orientada a Objetos (COMP2400). 

## Requisitos Previos
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (o superior)
- Git
- Un editor de código como Visual Studio Code o Visual Studio

## Instrucciones de Compilación y Ejecución

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/DavG2501/AdventureGame.git
   cd AdventureGame
   ```

2. **Restaurar las dependencias:**
   ```bash
   dotnet restore AdventureGame.slnx
   ```

3. **Compilar la solución:**
   ```bash
   dotnet build AdventureGame.slnx
   ```

4. **Ejecutar las pruebas:**
   ```bash
   dotnet test tests/AdventureGame.Tests/AdventureGame.Tests.csproj
   ```

5. **Ejecutar el juego:**
   ```bash
   dotnet run --project src/AdventureGame/AdventureGame.csproj
   ```

## Comandos del juego

| Comando | Uso |
|---|---|
| Movimiento | `GO NORTH`, `GO SOUTH`, `GO EAST`, `GO WEST` |
| Examinar | `LOOK` |
| Recoger | `TAKE <nombre>` |
| Soltar | `DROP <nombre>` |
| Inventario | `INVENTORY` |
| Usar | `USE <objeto>` o `USE <objeto> ON <objetivo>` |
| Abrir | `OPEN <objeto>` |
| Interactuar | `INTERACT <objeto>` |
| Mapa | `MAP` |
| Terminar | `QUIT` |

Los comandos no distinguen entre mayúsculas y minúsculas.

## Ruta reproducible de victoria

1. Muévete hacia la galería y explora sus objetos.
2. Recoge la lámpara y enciéndela.
3. Cruza hacia el archivo, recoge la llave de hierro y activa la lámpara.
4. Regresa a la galería, abre la puerta de hierro y entra al almacén.
5. Recoge el arma e interactúa con la palanca.
6. Muévete hacia el taller, derrota al Goblin con el arma y abre la puerta del Salón Interior.
7. Entra al Salón Interior, recoge la llave del cofre y abre el cofre del tesoro.
8. Ejecuta `TAKE TREASURE` para ganar.