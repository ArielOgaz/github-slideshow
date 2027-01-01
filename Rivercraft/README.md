# Rivercraft

Prototipo para un jugador: limpia un tramo inspirado en el Mapocho y graba el trabajo para conseguir likes.

## Jugar

1. Abre esta carpeta (`Rivercraft`) desde Unity Hub.
2. Elige el menú **Rivercraft > Crear escena**.
3. Presiona **Play**.

Para generar un ejecutable, usa **Rivercraft > Compilar para Windows**. Queda en `Build/Windows`.

## Código

- `Assets/Scripts/Core`: reglas del juego en C# puro, sin Unity.
- `Assets/Scripts/Game`: escena, movimiento, cámaras e interfaz.
- `CoreTests`: pruebas de las reglas. Se ejecutan con `dotnet run --project CoreTests`.
