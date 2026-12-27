# Costa Salvaje — vertical slice Unity 6

Este proyecto contiene una base funcional de sistemas para un sandbox criminal open-world. No es un juego AAA completo ni incluye el modelo de ciudad, el personaje del jugador, animaciones, audio, combates completos, misiones extensas ni contenido fotogramétrico.

## Contenido implementado

- `EventBus`, `GameClock` y `LocalizationService` con textos `es-419`.
- `GameBootstrap` para crear y conectar los servicios en Play Mode.
- `WantedSystem` con evidencia, calor, 1–5 estrellas, descripción del sospechoso, zonas calientes y degradación.
- Reportes por testigo, alarma `CrimeAlarm` y CCTV `CctvCamera`.
- `PoliceDirector` con unidades de patrulla, tácticas y aéreas como estados despachados.
- `NPCManager` y `NPCBrain` con personalidades, rutinas, percepción, reacciones y LOD básico.
- `PlayerController` modular mediante `IPlayerCharacterAdapter`; no crea ningún modelo de jugador.
- `VehicleManager`, `VehicleController`, `MissionManager` y `EconomyManager` básicos.
- `WorldStreamer` basado en escenas aditivas para chunks.
- HUD en español mediante IMGUI.
- ScriptableObjects y escena `Assets/Scenes/Main.unity`.

## Abrir y ejecutar

1. Abre la carpeta del proyecto con Unity 6 LTS.
2. Deja la escena `Assets/Scenes/Main.unity` como escena activa.
3. En Project Settings > Player > Active Input Handling, usa `Input Manager (Old)` o `Both`, porque el controller usa la API legacy de Unity.
4. Pulsa Play.

Controles de demostración:

- `WASD`: movimiento.
- Ratón: cámara.
- Gamepad: movimiento y cámara con los ejes configurados en `ProjectSettings/InputManager.asset`.
- `C`: comete un delito y permite que los NPC que lo ven lo reporten.
- `X`: activa la alarma de demostración.
- `V`: simula una grabación CCTV.
- `R`: reinicia el wanted system.

El jugador inicial es una raíz vacía con `PlayerController`, sin modelo, nombre, género ni apariencia.

## Ciudad incluida

- `Assets/Models/City/joao_pessoa_1km.fbx`: área de **1000 × 1000 metros** de Tambaú, João Pessoa.
- Generada desde datos abiertos de OpenStreetMap con **urban:EXPORT**; no es photogrammetry.
- Incluye 201 edificios, 4 km de calles, terreno y agua.
- `Assets/Scenes/City.unity`: vista aérea de la ciudad completa.
- `Assets/Scenes/Main.unity`: ciudad integrada; el jugador inicia en `(0, 25, -450)`.

## Integrar tu personaje

1. Crea un prefab con tu personaje y su Animator.
2. Agrega `PlayerCharacterAdapter` o implementa `IPlayerCharacterAdapter` en otro componente.
3. Asigna el Animator en el adaptador. El adaptador usa el parámetro float `Speed` si existe y reproduce estados de animator por nombre si están presentes.
4. Coloca el prefab bajo la raíz que tenga `PlayerController`, o asigna el adaptador mediante `PlayerController.Configure`.
5. Asigna ese `PlayerController` al campo `playerController` de `GameBootstrap` si ya no quieres que se cree la raíz vacía.

## Integrar la ciudad

El sistema de streaming espera escenas aditivas registradas como `WorldChunkDefinition`. La malla fotogramétrica no está incluida. Para integrarla:

1. Importa y optimiza la malla en chunks.
2. Crea simplified collision y NavMesh aparte de la malla de render.
3. Crea escenas aditivas para los chunks.
4. Añábalas a Build Settings.
5. Crea un `WorldChunkDefinition` por chunk con `sceneName`, `center`, `loadDistance` y `unloadDistance`.
6. Asigna el array `worldChunks` en `GameBootstrap`.

## Validación realizada

- 31 scripts C# creados y validados sintácticamente.
- Compilación semántica C# con stubs locales de Unity: 0 errores.
- Harness funcional con stubs: `PASS: 21 assertions` para EventBus, GameClock, WantedSystem, PoliceDirector, EconomyManager y MissionManager.
- 7 ScriptableObjects creados con GUID estables.
- Escena principal y referencias GUID creadas y verificadas.
- Sintaxis YAML de assets, InputManager y escena verificada.

La compilación en Unity Editor y Play Mode todavía no se han verificado en Unity 6. Al abrir el proyecto, confirma la compilación de Unity y ejecuta `Assets/Scenes/Main.unity`.
