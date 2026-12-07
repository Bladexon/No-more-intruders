# No More Intruders — contexto del proyecto

Este archivo le da a Claude Code el contexto completo del proyecto. Léelo entero antes de proponer o escribir código.

## 1. Cómo trabajar con Alan

- **Idioma:** responde siempre en español. Comentarios en el código y mensajes de commit también en español.
- **Quién es:** Alan es el programador de un equipo universitario de 4 personas. Los demás hacen el arte (pixel art en Aseprite), el diseño y los documentos. Alan sabe programar, pero está aprendiendo Unity y C# a fondo: explica brevemente el porqué de cada decisión y lo que hace el código nuevo.
- **Pasos pequeños:** propone y construye en pasos cortos que Alan pueda probar en Unity antes de seguir.
- **El editor de Unity:** no puedes verlo. Cuando algo se configure en el editor (Inspector, Package Manager, Tile Palette, Sprite Editor, prefabs, capas, Build Profiles), da instrucciones exactas, paso a paso, con los nombres de los menús.
- **Pregunta antes de:** instalar o quitar paquetes, cambiar Project Settings, borrar o mover assets que no creaste tú, o tocar escenas y prefabs del equipo.
- **Git:** no hagas commit ni push a menos que Alan lo pida. El equipo trabaja en ramas (branches), no directamente en `main`.
- **Prioridad:** primero terminar el juego, después pulirlo. Si algo complica el alcance, dilo y propón la versión más simple que funcione.

## 2. El proyecto

- **Qué es:** proyecto de otra materia de la carrera (TFE Desarrollo de Videojuegos), del mismo equipo que hace "Crónicas del destierro". Son proyectos separados.
- **Requisito de la materia:** un juego para **móviles** con el que se pueda **aprender sobre el cuerpo humano**. El **pixel art** es parte de las especificaciones.
- **Género:** Tower Defense 2D con vista desde arriba, mapas en cuadrícula hechos con Tilemaps.
- **Tema:** el sistema inmune defiende el cuerpo. Las defensas están inspiradas en células y mecanismos del sistema inmune; los enemigos son patógenos reales.
- **Plataforma:** Android (celular). Controles táctiles.

## 3. Flujo del juego

**Acción (mecánicas en orden)**
1. Iniciar el nivel: el mapa del cuerpo (por ejemplo, un vaso sanguíneo) con el camino por donde entran los invasores y las casillas libres para defensas.
2. Recibir energía: la moneda del juego. Se empieza con una cantidad fija.
3. Elegir una defensa del menú. Cada una está inspirada en una célula o mecanismo del sistema inmune y tiene su propio costo y forma de atacar.
4. Colocar la defensa: tocar una casilla libre de la cuadrícula.
5. Aprender: la primera vez que se coloca cada defensa aparece una tarjeta breve que explica su función real en el cuerpo humano. Es la parte educativa que pide la materia.
6. Iniciar la oleada: los invasores salen del punto de entrada y avanzan por el camino.
7. Atacar: cada defensa detecta a los invasores dentro de su rango y los ataca sola.
8. Eliminar invasores: al perder toda su vida desaparecen y dan energía.
9. Mejorar o vender defensas entre oleadas.
10. Siguiente oleada, cada vez más difícil, hasta la última.

**Obstáculo**
- Invasores basados en patógenos reales. Hasta ahora hay sprites de: *Pseudomonas aeruginosa*, ébola, neumonía, priones y estreptococos (segmentos de estreptococo). Cada uno tendrá su propia vida, velocidad y comportamiento; **los valores todavía no están definidos**, pregúntale a Alan.
- Oleadas cada vez más difíciles.
- Energía limitada y espacio limitado (solo se construye en casillas libres junto al camino).

**Victoria y derrota**
- Victoria: sobrevivir a todas las oleadas del nivel con la salud del cuerpo por encima de cero.
- Derrota: cada invasor que llega al final del camino le quita salud al cuerpo. Si llega a cero, se pierde el nivel.

**Defensas:** el equipo ya tiene diseños, pero todavía **no tienen nombres ni estadísticas**. No inventes nombres en el código: usa nombres genéricos (por ejemplo `TowerData`) y que los datos vivan en ScriptableObjects que el equipo pueda editar.

**Nota de contenido educativo:** como el juego enseña sobre el cuerpo humano, la información debe ser correcta. Por ejemplo: "neumonía" es una enfermedad, no un patógeno (la causa más común es *Streptococcus pneumoniae*, el neumococo), y un prión no es un ser vivo, sino una proteína mal plegada. Si escribes textos para el juego, mantén ese cuidado.

## 4. Datos técnicos

- **Unity:** 6000.3.23f1 (Unity 6.3 LTS). Todo el equipo usa exactamente esta versión. No actualices la versión del proyecto.
- **Plantilla:** Universal 2D (URP con Renderer 2D). Assets de render en `Assets/Settings/` (`UniversalRP.asset`, `Renderer2D.asset`).
- **Entrada:** Input System 1.20, con `Assets/Settings/InputSystem_Actions.inputactions`. Usa el Input System (toques con `EnhancedTouch` o acciones de puntero), no el `Input` antiguo. En el editor se puede probar con el mouse.
- **Arte:** pixel art dibujado en **Aseprite**. El paquete Aseprite Importer (`com.unity.2d.aseprite`) está instalado y permite importar los `.aseprite` directamente, con capas y animaciones. El compañero de arte ya creó los tilesets.
- **Mapas:** Tilemaps (`com.unity.2d.tilemap` y `com.unity.2d.tilemap.extras`).
- **IDE:** Visual Studio Code.
- **Repositorio:** GitHub, `Bladexon/No-more-intruders` (cuenta de Alan). `.gitignore` y `.gitattributes` oficiales de Unity, con macros de Git LFS. Los `.meta` siempre se suben. Dos personas no deben editar la misma escena al mismo tiempo.

### Reglas del pixel art (importantes)

- En cada sprite: **Filter Mode = Point (no filter)** y **Compression = None**.
- Todos los sprites con el **mismo Pixels Per Unit**.
- **Pixel Perfect Camera** en la cámara principal, configurada con ese PPU y la resolución de referencia.
- **Decidido:** casillas de **32×32 px**, **PPU 32** (1 casilla = 1 unidad de Unity), resolución de referencia **640×360** y pantalla **horizontal**. Se eligió 32 porque el tileset del equipo ya está hecho a ese tamaño.
- `Assets/_Project/Scripts/Editor/PixelArtImportSettings.cs` aplica solo Point, sin compresión y PPU 32 a toda imagen dentro de `Assets/_Project/Art/`. Para cortar una hoja de sprites: Sprite Mode = Multiple > Apply > Sprite Editor > Slice.

### Paquetes

Necesarios: URP, Input System, 2D Sprite, 2D Tilemap, Tilemap Extras, Aseprite Importer, Unity UI (uGUI), Timeline (opcional).

Se pueden quitar (pregunta antes): 2D Animation (animación con huesos; el pixel art se anima cuadro por cuadro), SpriteShape, PSD Importer, Visual Scripting, Multiplayer Center, Version Control / Collab Proxy, AI Assistant y AI Inference.

Restos de la plantilla que se pueden borrar (pregunta antes): `Assets/Scenes/SampleScene.unity` y la plantilla de escena de `Assets/Settings/Scenes/`.

**Pendiente:** confirmar que la plataforma activa ya sea Android (File > Build Profiles > Android > Switch Platform) y que esté instalado el módulo Android Build Support en Unity Hub.

## 5. Alcance de programación

### Obligatorio (mínimo para entregar)

1. Estructura del proyecto ordenada (carpetas, escenas, prefabs).
2. Mapa con Tilemaps y un camino definido por waypoints.
3. Invasores que recorren el camino y le quitan salud al cuerpo al llegar al final.
4. Colocar defensas tocando una casilla libre de la cuadrícula, pagando energía.
5. Defensas que detectan invasores en su rango y les disparan.
6. Vida de los invasores, energía al eliminarlos.
7. Oleadas con un generador (spawner).
8. Condición de victoria y de derrota, y la pantalla correspondiente.
9. HUD: energía, salud del cuerpo, número de oleada.
10. Tarjetas educativas la primera vez que se coloca cada defensa.
11. Compilación para Android que funcione en un celular real.

### Si sobra tiempo

Mejorar y vender defensas, varios niveles, menú principal y selección de nivel, efectos de sonido y música, object pooling (reutilizar invasores y proyectiles), animaciones de los invasores.

## 6. Arquitectura sugerida

Esta estructura ya está creada (ver sección 8).

```
Assets/_Project/
  Scenes/       MainMenu, Level01, escenas de prueba por persona
  Scripts/
    Core/       GameManager (estado, victoria/derrota), Energía, SaludDelCuerpo
    Map/        Waypoints, GridPlacement (casilla libre/ocupada con Tilemap)
    Enemies/    Enemy, EnemyMovement, WaveSpawner
    Towers/     Tower, Targeting, Projectile
    Data/       EnemyData, TowerData, WaveData (ScriptableObjects)
    UI/         HUD, TowerMenu, TarjetaEducativa, pantallas de fin
    Input/      Toque y conversión pantalla → casilla
  Prefabs/  Data/  Art/  Audio/
```

- Datos de invasores, defensas y oleadas como ScriptableObjects, para que el equipo los ajuste sin tocar código.
- Para colocar defensas: convertir la posición del toque a coordenadas del mundo y luego a celda con `Tilemap.WorldToCell` / `GridLayout.WorldToCell`; guardar qué casillas están ocupadas.
- Componentes pequeños con una sola responsabilidad.

## 7. Tutoriales de referencia del equipo

- Curso principal: "Create a 2D Pixel Art Tower Defense Game in Unity" (Frank's Laboratory para freeCodeCamp): https://youtu.be/dSIVVX0vAsY
- Lógica de Tower Defense (3D, misma lógica): Brackeys, https://github.com/Brackeys/Tower-Defense-Tutorial
- Tilemaps en Unity 6: https://uhiyama-lab.com/en/notes/unity/unity-tilemap-basics/
- Pixel Perfect Camera: https://docs.unity3d.com/Manual/urp/2d-pixelperfect-prep-sprites.html
- Aseprite Importer: https://docs.unity3d.com/Packages/com.unity.2d.aseprite@3.0/manual/index.html
- Toques en móvil: https://learn.unity.com/tutorial/mobile-controls-and-touch-input
- Interfaz para varios tamaños de pantalla: https://learn.unity.com/tutorial/manage-screen-size-and-anchors
- Object pooling: https://learn.unity.com/tutorial/use-object-pooling-to-boost-performance-of-c-scripts-in-unity?version=6.0
- Compilar para Android: https://docs.unity3d.com/Manual/android-BuildProcess.html

## 8. Estado actual del proyecto

Los cimientos de la programación ya funcionan con placeholders (cuadros de colores). Lo siguiente es meter el arte real.

### Cómo probarlo
1. Menú **No More Intruders > Crear nivel de prueba**. Genera la escena `Assets/_Project/Scenes/Prueba_Generada.unity` con mapa, camino, sistemas e interfaz, y la agrega al Build Profile.
2. Play: elegir una defensa abajo a la izquierda, tocar una casilla rosa y darle "Iniciar oleada".
- La herramienta se puede volver a ejecutar: reemplaza la escena, pero **no sobrescribe** los datos que ya existan en `Data/Prueba` (los cambios del equipo se conservan).
- Los placeholders viven en `Art/Placeholders`, `Prefabs/Placeholders` y `Data/Prueba`.

### Nivel con arte
- Menú **No More Intruders > Crear Nivel 01 con arte** (`Editor/ArtLevelBuilder.cs`): crea prefabs en `Prefabs/Invasores`, `Prefabs/Defensas` y `Prefabs/Otros`, datos en `Data/Nivel01` (5 patógenos, 5 defensas, 5 oleadas, valores provisionales) y la escena `Scenes/Nivel01.unity`. Al re-ejecutarlo se regeneran los prefabs, pero no se sobrescriben los datos.
- Las hojas ya están cortadas en cuadrícula: invasores y defensas en celdas de 64×64, `Otros.png` y `Tile fondo.png` en 32×32, con pivote al centro. Nombres: `Prion_fila_columna`, `Defensas_0..4`, `Boton_Play`, `Proyectil_1`, etc. La animación de cada invasor usa la fila 0.
- Tileset: el Rule Tile del equipo está en `Art/Tiles/Tilesetter` y se usa para el camino; `Fondo_0/1` para las casillas construibles.
- `SpriteAnimator` (Core): animación cuadro por cuadro sin Animator.
- `Tower` tiene **Aim Mode**: `Flip` (espejo hacia el objetivo, por defecto, para dibujos de frente), `Rotate` (gira hacia el objetivo, para dibujos vistos desde arriba) o `None`.

### Scripts (`Assets/_Project/Scripts/`)
- **Core:** `GameManager` (estado: preparación, oleada, victoria, derrota; inicia oleadas; reinicia el nivel), `EnergyBank` (energía), `BodyHealth` (salud del cuerpo). Avisan cambios con eventos C#.
- **Map:** `EnemyPath` (los hijos del objeto son los waypoints, en orden), `GridPlacement` (casilla construible = tiene tile en el Tilemap "Construible", no tiene tile en "Camino" y no está ocupada).
- **Enemies:** `Enemy` (vida, energía al morir, daño al cuerpo al llegar; lista estática `Enemy.Active`), `EnemyMovement` (sigue los waypoints), `WaveSpawner` (crea los invasores de un `WaveData` con una corrutina).
- **Towers:** `Tower` (ataca al invasor más avanzado dentro de su rango), `Projectile` (teledirigido, sin física), `TowerPlacer` (cobra energía y coloca la defensa en la casilla).
- **Input:** `PointerInput` (toque o clic con el Input System; ignora toques sobre la interfaz).
- **UI:** `HUD`, `TowerMenu` (un botón por defensa y botón de oleada), `EducationCard` (pausa el juego la primera vez que se coloca cada defensa), `EndScreen` (victoria o derrota y Reintentar). Usan `UnityEngine.UI.Text` por ahora.
- **Data:** `EnemyData`, `TowerData` (incluye el texto de la tarjeta educativa), `WaveData` (grupos de invasores), `LevelData` (energía inicial, salud y oleadas). Todos se crean con clic derecho > Create > No More Intruders.
- **Editor:** `TestLevelBuilder` (el menú de arriba) y `PixelArtImportSettings`.

### Arte del equipo (en `Assets/_Project/Art/`)
- `Enemigos/`: hojas de sprites de *P. aeruginosa*, ébola, neumonía (neumococo), priones y estreptococos. Son pequeños (5–10 px).
- `Defensas/Defensas.png`: 5 diseños de defensas (sin nombres todavía).
- `UI/Otros.png`: botones (play, X, pausa, engrane, flecha), cápsulas y cruz.
- `Fondos/`: tile de fondo y tile base. El tileset completo es un Rule Tile que viene en `Tilemap1.unitypackage` (en la carpeta de arte del equipo, no en el repo); se importa con Assets > Import Package > Custom Package.

### Siguientes pasos
1. Pulir el arte: revisar tamaños de invasores (son pequeños), animaciones extra (otras filas) y diseño del mapa.
2. Contenido: nombres y estadísticas reales, textos educativos revisados y oleadas de un nivel completo.
3. Compilar para Android y probar en un celular.
4. Si sobra tiempo: mejorar/vender, menú principal, sonido, más niveles, object pooling.
