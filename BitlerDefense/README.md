# Bitler Defense

Proyecto 03 – Tower Defense

Equipo: JunJie, Christian, Nuria

## Cómo jugar

**La escena de inicio del juego es `Assets/Scenes/Start.unity`** (menú principal).
Desde ahí se va a `LevelSelector`, donde se elige uno de los tres niveles. Desde cualquier nivel (pausa o pantalla final) se vuelve a `LevelSelector`.

```
Start --> LevelSelector --> LevelJunjie / LevelNuria / LevelChristian --> LevelSelector
```

Los enemigos recorren el camino del tilemap hasta la base. Hay que colocar torretas en las casillas libres para que no lleguen.
Se gana al acabar todas las waves con todos los enemigos muertos y se pierde si la vida de la base llega a 0.

### Controles (ratón)

| Acción | Qué hace |
|---|---|
| Clic en una casilla libre | Abre el menú para colocar una torreta (4 tipos) |
| Clic en una torreta | Abre el menú para subir de nivel (muestra el precio) o quitarla |
| Botón de pausa | Pausa el juego (continuar / salir al selector de niveles) |

No se puede construir sobre el camino ni en las casillas del borde de la cámara.

## Requisitos mínimos

| Requisito | Dónde |
|---|---|
| Mensajería con Observers | `EnemyController.OnDeath` → `WaveManager` (contador de vivos). `WaveManager.OnWaveComplete` → `GameManager` (autoguardado), `WaveManager.OnLevelComplete` y `BaseBehaviour.OnBaseDestroyed` → `GameManager.LevelEnd`. `TurretPlacementManager.OnMinePlaceOrUpgrade` → `GameManager` (dinero de las minas). `GameManager.OnMoneyChange` / `OnGameSaveLoad` / `OnGameEnd`, `WaveManager.OnWaveChanged` y `TurretPlacementManager.OnNotify` → `UIManager` |
| Scriptable Objects | `Assets/Scripts/SOscripts/`: `SOConstruction` (torretas: sprites por nivel, tipo, daño, cooldown, precio), `SOAtack` (proyectiles: velocidad, sprite, animación) y `SOEnemigos` (tipo, vida, velocidad, daño a la base, dirección inicial). Assets en `Assets/Prefab/Turrets`, `Assets/Prefab/Atacks` y `Assets/Prefab/Enemys` |
| Control de ratón en UI y casillas | `TurretPlacementManager`: Input System (`InputActionReference` de posición y clic), `ScreenToWorldPoint` + `Tilemap.WorldToCell` para saber la casilla, `EventSystem.IsPointerOverGameObject` para no construir debajo de la UI. Botones de los menús de colocar / mejorar / quitar (Canvas en World Space sobre la casilla) |
| Tilemap con uso de casillas y capas | Cada nivel tiene **3 Tilemaps** en el mismo Grid: `Ground` (suelo), `Path` (camino) y `Blocks` (obstáculos). El camino está pintado con un **RuleTile** (`Assets/Assets/TileMap/RuleTile.asset`) que instancia un `Node` en cada casilla; `NodeBehaviour` usa `HasTile` en las 4 casillas vecinas para saber hacia dónde se puede ir. `TurretPlacementManager.IsBlocked` usa `HasTile` en `Path` y en las capas de `_blockedTilemaps` (`Blocks`) para no construir encima, y `GetCellCenterWorld` para centrar las torretas |
| UI actualizada por avisos | `UIManager`: dinero, wave actual / total, textos de guardado y cargado, avisos ("Insufficient funds!", límite de torretas) y menú de fin. No usa `Update`, solo responde a eventos |
| Guardado y carga de partida | `Assets/Scripts/Data/`: `SaveData` (torretas con tipo, nivel y posición, vida de la base, dinero y wave) y `DataSaveLoad` (JSON con `JsonUtility`, un archivo por nivel `saveData<Nivel>.json`; en el editor en la carpeta del proyecto y en el build en `Application.persistentDataPath`). Se guarda automáticamente al acabar cada wave, se carga al entrar al nivel si existe y se borra al ganar o perder (`GameManager`) |
| Corrutinas | `WaveManager.Spawn` (cuenta atrás de 10 s, spawn con cooldown, espera a que mueran todos antes de la siguiente wave), `GameManager.AddMoney` (dinero cada 3 s), `ConstructionBehaviour.ShootCoroutine` y `LaserShoot`, `UIManager.TypeText` (texto letra a letra) y `ShowNotify` |
| Lógica y estructura | Managers separados (`GameManager`, `WaveManager`, `TurretPlacementManager`, `UIManager`, `ScreenManager`, `AtackPool`), prefab `Managers&UI` compartido por los tres niveles y un `WaveManager` propio en cada nivel con sus waves |

## Extras implementados

### IA y movimiento de los enemigos
- `NodeBehaviour` + `EnemyController`: los enemigos andan solos con `linearVelocity`. Al entrar en un nodo reciben la siguiente dirección (aleatoria entre las posibles, sin dar media vuelta) y giran cuando llegan al centro, usando el producto escalar (`Vector2.Dot`) para no pasarse aunque vayan desviados. Al girar se recolocan en el centro del nodo.
- 4 tipos de enemigo (`SOEnemigos`): Lobo (normal), Oso (tanque), Tortuga (rápido) y Birle (**Phantom**: solo le hace daño la bomba; las torretas no le apuntan y los proyectiles lo atraviesan).
- El sprite se voltea según vaya a izquierda o derecha (`EnemyController.ChangeDirection`).

### Pools (sin `ObjectPool` de Unity, con listas propias)
- **Enemigos** — `SpawnerEnemy`: crea 25 enemigos en `Awake` (antes de que empiece el nivel) y los reutiliza activándolos y desactivándolos; un enemigo libre es uno desactivado (`activeSelf`). Si no queda ninguno libre, crea uno más. `EnemyController.Inicializar` resetea su estado (vida, dirección, collider, sprite) y `EnemyController.Deactivate` lo devuelve al pool al acabar la animación de muerte.
- **Proyectiles y explosiones** — `AtackPool` (en el prefab `Managers&UI`): 30 ataques reutilizables. `AtackBehaviour.Init` resetea el estado y se suscribe a `OnDeath` de su objetivo, para no perseguir a un enemigo que ya ha muerto y se ha reutilizado en otro sitio; `Release` lo devuelve al pool.
- **Láser** — cada torreta láser crea su láser una sola vez y lo activa y desactiva al cambiar de objetivo (`ConstructionBehaviour.LaserShoot`).

### Físicas
- Layers `Base`, `Bullet`, `Enemy`, `Node` y `Construction` con la **Layer Collision Matrix** configurada (por ejemplo, los enemigos no chocan entre ellos).
- Triggers de rango en las torretas (`ConstructionBehaviour.OnTriggerEnter2D/Exit2D`).
- Láser con `Physics2D.RaycastAll` filtrado por la layer `Enemy`: daña a todos los enemigos que atraviesa (`ConstructionBehaviour.LaserShoot`).
- Al morir, el enemigo desactiva su collider y las torretas lo sacan de su lista automáticamente.

### Torretas
- 4 tipos (`SOConstruction`): **Proyectil** (persigue al enemigo), **Láser** (rayo continuo que se estira hasta el objetivo), **Bomba** (daño en área a todos los enemigos en rango) y **Mina** (genera dinero).
- 3 niveles por torreta: cambia el sprite y el daño se multiplica por el nivel (`ConstructionBehaviour.AddLevel`). Las minas dan más dinero según su nivel (`GameManager.MinePlacedOrUpgraded`).
- Límite de torretas por tipo (`TurretPlacementManager.GetLimit`).
- Las torretas giran hacia el enemigo al que atacan (`ConstructionBehaviour.Spin`).

### Animaciones
- Enemigos: animaciones según la vida (`FullHP`, `Fase2`, `FaseTerminal`, `Dead`) en `EnemyController.Damaged`.
- Ataques: proyectil, láser, explosión de la bomba y moneda de la mina (`Assets/Prefab/Atacks/Animations`).

### Base
- Barra de vida encima de la base que se vacía hacia un lado (`BaseBehaviour`, prefab `Base`). Cada enemigo quita tanta vida como su `Damage`.

### Menús
- `Start` (menú principal), `LevelSelector` (tres niveles), menú de pausa y pantalla de victoria o derrota (`UIManager`). Salir funciona en el editor y en el build (`ScreenManager.Exit` con `#if UNITY_EDITOR`).

### Tres niveles
- `LevelJunjie`, `LevelNuria` y `LevelChristian`, cada uno con su camino y sus waves.

## Créditos

- Desarrollo: JunJie, Christian y Nuria.
- Con ayuda de **Claude** para los sprites de los enemigos y de las construcciones, y este super README.
