# Configuración inicial, movimiento y límites

## 1. Entorno y estructura
Unity 6.6 (6000.6.8f1), plantilla URP Empty, C#, Windows. Escena GameScene; cámara ortográfica de tamaño 5, fondo #080A19 y formato de prueba 16:9. Se eliminaron Directional Light y Global Volume. Se organizaron las carpetas Images, Scripts, Prefabs, Scenes, Audio, Animations, Materials, Particles y UI.

## 2. Nave del jugador
Se importó el paquete 2D Sprite y el recurso playerShip1_red de Kenney. Sprite único, 100 píxeles por unidad, pivote central. Player se situó en (-6,0,0); PlayerVisual es su hijo, con posición local cero, rotación Z de -90 grados y material Sprite-Unlit-Default. La nave apunta hacia la derecha.

## 3. Movimiento
PlayerController.cs se asignó al objeto Player. Utiliza Keyboard.current del nuevo Input System; WASD y flechas generan un vector de dirección normalizado. La velocidad inicial es 5 unidades/s. La posición se actualiza multiplicando por Time.deltaTime.

## 4. Límites de pantalla
La semialtura visible es Camera.orthographicSize y la semianchura es el producto de esta por Camera.aspect. Se resta el margen de spriteRenderer.bounds.extents y se restringen las coordenadas con Mathf.Clamp. Así se mantiene visible la nave completa.

## 5. Incidencias y pruebas
Se detectaron errores CS0229 y CS0121 por dos clases PlayerController en Assets/Scripts y Assets/UI. Se eliminó la copia de UI y se asignó el script correcto. También se corrigió la posición local de PlayerVisual. El usuario confirmó movimiento correcto y que la nave no sale de pantalla.

## 6. Evidencias pendientes de incorporar
Capturas reales del Inspector de Player y PlayerVisual, código de PlayerController y vista Game. No se incluyen capturas inventadas ni se afirma haber probado una compilación independiente.

# Fondo procedural y efecto parallax

## 1. Objetivo
Crear sensación de desplazamiento horizontal continuo sin depender de una textura uniforme. El fondo de cámara permanece oscuro (#080A19) y las estrellas se desplazan hacia la izquierda, detrás de la nave.

## 2. Configuración
Objeto vacío Starfield con transformación identidad y componente StarfieldController.cs. Se generan 260 estrellas distribuidas en tres capas. Cada estrella tiene SpriteRenderer y carece de collider. Se emplean órdenes de dibujo negativos para situarlas detrás de la nave (orden 0).

## 3. Capas
FarStars: 150 estrellas; velocidad 0,3; tamaño 0,015–0,035; orden -90. MediumStars: 80 estrellas; velocidad 0,8; tamaño 0,035–0,065; orden -80. NearStars: 30 estrellas; velocidad 2; tamaño 0,065–0,1; orden -70. Las velocidades individuales varían entre el 85 % y el 115 % del valor de capa.

## 4. Implementación
Se genera una textura RGBA de 32 x 32 con transparencia radial y se crea un sprite compartido. Las posiciones y tamaños iniciales son aleatorios. Los límites se calculan a partir de la cámara ortográfica. En Update se desplaza cada estrella según su velocidad y Time.deltaTime; cuando supera el borde izquierdo se recoloca a la derecha con una altura aleatoria. OnDestroy libera los recursos gráficos creados en ejecución.

## 5. Verificación
El usuario confirmó las 260 estrellas, desplazamiento de derecha a izquierda, tres velocidades, orden detrás de la nave, reciclaje, movimiento del jugador conservado y ausencia de errores en Console durante la prueba. Se observó el fondo en una captura de Game.

## 6. Pendientes
Incorporar captura real de Game y del Inspector de Starfield. Comprobar la compilación final: la búsqueda dinámica de shaders mediante Shader.Find podría requerir ajustes si el shader se excluye del build. No se ha observado ese fallo en el editor.

# Control de versiones

Fecha: 6 de diciembre de 2026. Repositorio: https://github.com/Carlosfdelat/UNIR_Space_Shooter_Unity. Rama main. Commit inicial: `19d71e4` — Initial project: player movement, screen bounds and procedural parallax starfield. Push confirmado; árbol limpio y rama sincronizada con origin/main. Transferencia: 703 objetos, 426,64 KiB. Antes del commit se midieron 649 archivos en Assets, 1,24 MB. Se conservan provisionalmente los recursos gráficos; se revisarán al final. Se configuró .gitignore para excluir carpetas generadas. No se ha confirmado la inclusión de .gitattributes.

## Hito 05 — Disparo doble (06/12/2026)

- Sprite Kenney `laserGreen06`, importado como Sprite 2D, Single, 100 PPU, pivote central; orientación Z -90°, material Sprite-Unlit-Default, orden de dibujo previsto 1.
- `Player/SpawnPoint1` y `Player/SpawnPoint2`: posiciones locales configuradas según la guía (0.1, 0.4, 0) y (0.1, -0.4, 0); no se reajustaron tras la prueba visual.
- `Assets/Prefabs/PlayerProjectile.prefab`: Box Collider 2D con Is Trigger confirmado; Rigidbody 2D Kinematic, Continuous, Interpolate. Se probó primero un objeto en el centro y luego se retiró de la escena al crear el prefab.
- `Projectile.cs`: dirección normalizada, velocidad 12 unidades/s, MovePosition en FixedUpdate, destrucción fuera del viewport ampliado y vida máxima 5 s.
- `PlayerShooting.cs` en Player: referencias al prefab desde Project y a los puntos desde Hierarchy; Input System, Espacio mantenido, intervalo 0.2 s, dos instancias por ráfaga (10 proyectiles/s nominales).
- Incidencia previa: UnityConnectWebRequestException / Token Exchange failed tras inactividad; el usuario confirmó que el juego funcionaba. No se modificó código por esta incidencia; causa exacta no confirmada.
- Pruebas confirmadas por el usuario (7/7):
- Disparo doble simultáneo
- Disparo continuo al mantener Espacio
- Movimiento de la nave mientras dispara
- Proyectiles emitidos conservan su trayectoria al mover la nave
- Al soltar Espacio cesa la generación
- Destrucción al abandonar la pantalla
- Sin errores en Console durante la prueba

Evidencias: capturas reales de selección de láseres, Inspector del proyectil y Game con disparo doble; recogidas en UNIR_Unity_03_Disparo_Doble.pdf. Los scripts del PDF reproducen el código facilitado durante la sesión, sin cotejo directo con los archivos locales.

## Historial Git
- `19d71e4`: proyecto inicial, movimiento y parallax.
- `ba8a94d`: Add initial project documentation and asset credits (3 archivos, 61 inserciones); push confirmado.
- `eef3a42`: Implement dual projectile shooting with configurable fire rate and automatic cleanup (8 archivos, 414 inserciones, 12 eliminaciones); push confirmado, main sincronizada con origin/main, árbol limpio. Advertencias LF/CRLF no bloqueantes.

## Hitos 06–07 — Enemigos y daño (06/12/2026)

- Sprite Kenney enemyGreen1 (93 × 84 px), Sprite 2D Single, 100 PPU, pivote central, Full Rect, Bilinear, sin compresión. Enemy contiene EnemyVisual orientado hacia la izquierda.
- Prefab Enemy: Rigidbody2D cinemático, BoxCollider2D trigger; configuración indicada: Full Kinematic Contacts, Continuous, Interpolate, tamaño 0.84 × 0.93. No se dispone de captura final del Inspector para cotejar todos los valores.
- EnemyMovement.cs: velocidad inicial 3 unidades/s, MovePosition en FixedUpdate hacia la izquierda, destrucción cuando viewport.x < -0.1.
- EnemySpawner.cs: intervalo 2 s, margen horizontal 1, vertical 0.6; posición aleatoria en Y y aparición fuera del borde derecho, calculada a partir de la cámara.
- EnemyHealth.cs: vida inicial configurada en la guía a 2, daño acumulado, protección isDead y destrucción al llegar a cero. Projectile.cs incorpora daño 1 y OnTriggerEnter2D que busca EnemyHealth en el objeto o sus padres y destruye el proyectil al impactar.
- Incidencia: UnassignedReferenceException por referencia enemyPrefab sin asignar. Se indicó asignar Enemy.prefab desde Project al Inspector de EnemySpawner fuera de Play; las pruebas posteriores fueron correctas.
- Pruebas confirmadas por el usuario: movimiento 6/6, generación 7/7, daño 6/6. Total 19/19 en el editor. Captura real de Game con tres enemigos y disparo doble; no demuestra por sí sola el daño acumulado.
- Commit funcional `1f46516`: Implement enemy spawning, movement, collision detection and damage system. 11 archivos, +462/-13; push confirmado, main sincronizada, árbol limpio. Avisos LF/CRLF no bloqueantes.
- Commit documental anterior `3a8dee3`: Document dual projectile shooting implementation and tests; push confirmado.

## Hitos 08–09 — Disparos enemigos y vida (06/12/2026)

- Commit documental previo `0c03786`, push confirmado.
- EnemyProjectile duplicado del prefab aliado, sprite laserRed06, rotación Z 90°, orden 1, collider trigger. Velocidad 6, vida máxima del proyectil 5 s, daño final indicado 10.
- ProjectileFaction (Player/Enemy) y hasHit evitan fuego amigo y daño duplicado; OnTriggerEnter2D selecciona EnemyHealth o PlayerHealth según bando.
- Enemy/SpawnPoint local (-0.5,0,0). EnemyShooting.cs dispara hacia la izquierda con intervalos aleatorios de 1.5 a 3 s, solo con viewport.x entre 0.05 y 0.95.
- PlayerHealth.cs: vida máxima 100, colisión 20, invulnerabilidad prevista 0.5 s, desactivación al morir y mensaje GAME OVER. Rigidbody2D cinemático y collider trigger en Player. Dimensiones del collider sugeridas 0.75 x 0.99, sin cotejo final.
- Pruebas confirmadas: disparos enemigos 9/9, vida 10/10. Invulnerabilidad comprobada ampliando temporalmente el intervalo a 5 s; se indicó restaurar 0.5 s, sin confirmación explícita de ese valor final.
- Evidencia real: Inspector de EnemyProjectile y captura de Game con disparos de ambos bandos. No hay captura de Console para la pérdida de vida; las pruebas se basan en confirmación del usuario.
- Commit funcional `814f50e`: Implement enemy shooting, projectile factions and player health system. 10 archivos, +537/-26; push confirmado, rama main sincronizada y árbol limpio.

## Hito 10 — HUD y sistema de puntuación (06/12/2026)

- HUDCanvas en Screen Space - Overlay; Canvas Scaler en Scale With Screen Size, referencia 1920 × 1080 y Match 0.5. TopBar superior de altura 100.
- HealthSlider no interactivo, rango 0–100, sin tirador; fondo #394151 y relleno #35C875. Se corrigieron los márgenes Left y Right de Fill de -5 a 0. El usuario confirmó el funcionamiento visual del slider.
- HealthLabel, HealthText, ScoreLabel, ScoreText, KillsLabel y KillsText mediante TextMeshPro. Vida a la izquierda, puntuación centrada y eliminados a la derecha.
- GameManager.cs: Singleton de escena inicializado en Awake, Score y Kills con escritura privada, RegisterEnemyKill incrementa ambos contadores; 100 puntos por enemigo por defecto.
- EnemyHealth.cs: TakeDamage(int damage, bool awardPoints = true) y Die(bool awardPoints); isDead protege contra contabilización duplicada. PlayerHealth.cs llama a enemy.TakeDamage(int.MaxValue, false) al colisionar, para no otorgar puntos por esa causa.
- HUDController.cs asociado a HUDCanvas; cinco referencias verificadas visualmente en Inspector: PlayerHealth, HealthSlider, HealthText, ScoreText y KillsText. Actualización por fotograma mediante Update; formatos D6 y D2 para puntuación y eliminados. El HUD permanece activo al desactivar Player.
- Evidencia real de partida: vida 10/100, relleno aproximadamente al 10 %, puntuación 001600 y 16 eliminados; Console muestra Score: 1600 | Kills: 16. El usuario confirmó previamente el registro en Console. La captura acredita la actualización dinámica y la coherencia de los contadores, pero no demuestra por separado todas las pruebas propuestas (colisiones sin puntos, salida de pantalla, muerte y ausencia de errores durante toda la partida).
- Commit funcional `46d118b`: Implement HUD, player health display and enemy scoring system. Push confirmado. Recursos TextMeshPro y metadatos incluidos.
- Commit `5513cd8`: configuración URP. Push confirmado; main sincronizada con origin/main y árbol limpio antes de esta actualización documental.

## Hito 11 — Game Over y reinicio (06/12/2026)

- Commit documental del HUD `1b3479c`, push confirmado. PDF 06 generado.
- GameManager incorpora GameState (Playing, GameOver), IsPlaying y protección del registro de puntos tras finalizar. Awake inicializa contadores, restaura Time.timeScale a 1 y oculta el panel. EndGame congela el tiempo, actualiza los textos finales y muestra el panel. RestartGame restaura la escala temporal y recarga la escena activa mediante SceneManager.
- PlayerHealth.Die desactiva Player y delega en GameManager.EndGame. El HUD permanece activo.
- GameOverPanel bajo HUDCanvas, stretch con margen superior 100; fondo negro al 60 %. ResultCard centrada de 900 × 700, color previsto #151B2E; título rojo, puntuación D6, eliminados D2 y botón verde de 620 × 120. Referencias del panel y textos confirmadas en captura del Inspector. Botón conectado a RestartGame; reinicio verificado.
- GameScene registrada en Scene List; se indicó desactivar SampleScene. La captura disponible muestra ambas activadas antes de ese ajuste; el estado final de la lista no está acreditado por captura.
- Pruebas confirmadas por el usuario: 9/9 de lógica y 13/13 de integración, incluido reinicio repetido, recuperación de vida y contadores, congelación y ausencia de errores rojos. Captura real: HUD 0/100, 000600 y 06; panel final 000600 y 06; Console GAME OVER | Score: 600 | Kills: 6. La captura no acredita por sí sola el reinicio.
- Commit funcional `24df344`: Implement game state management, game over UI and restart functionality. 4 archivos, +1110/-67. Push confirmado, main sincronizada y árbol limpio. Avisos LF/CRLF no bloqueantes.

## Hito 12 — Explosiones (06/12/2026)

- Commit documental previo: `48bf291`, push confirmado.
- EnemyExplosion: duración 0,6 s; vida 0,25–0,6 s; velocidad 2–5; tamaño 0,06–0,18; máximo 100 partículas; ráfaga 40; radio 0,05.
- PlayerExplosion: duración 1,2 s; vida 0,5–1,2 s; velocidad 2,5–7; tamaño 0,10–0,30; máximo 200 partículas; ráfaga 120; radio 0,15.
- Ambos: emisión continua cero, Circle, Simulation Space World, Delta Time Unscaled, Stop Action Destroy, Play On Awake, Always Simulate, material ParticlesUnlit, orden 10. Gradiente amarillo a rojo, alfa decreciente y tamaño decreciente.
- EnemyHealth instancia el prefab al morir, incluso por colisión sin puntos; la salida de pantalla no genera explosión. PlayerHealth instancia antes de desactivar Player y llamar a EndGame. Las partículas continúan durante Time.timeScale = 0.
- Pruebas de enemigo (8/8): explosión por disparos, colores, expansión y desaparición, +100 puntos, colisión sin puntos, salida sin explosión, limpieza de clones, ausencia de errores.
- Pruebas de jugador (8/8): explosión al llegar a cero, mayor tamaño, animación durante congelación, desaparición progresiva, limpieza de clones, resultados correctos, reinicio y ausencia de errores.
- Se eliminó el prefab duplicado de Assets tras verificar que Enemy.prefab referencia el GUID 188b053e319948141bca9041ca63097c y que no se encontraron referencias al duplicado en archivos prefab, unity y asset.
- Commit funcional `6e3044b`: Implement enemy and player particle explosion effects. 8 archivos, +4691/-2; push confirmado y árbol limpio.
- Se descartan partículas de impacto; parpadeo opcional. Se conserva Game Over inmediato. Pruebas confirmadas por el usuario en editor, no en build independiente.

## Hito 12 — Segunda fase: audio y equilibrado (07/12/2026)

- Commit documental previo `7f18dd9`, push confirmado.
- AudioManager.cs: Singleton de escena con AudioSource 2D, PlayOneShot y volumen general SFX inicial 0.7. Reproduce una vez por ráfaga del jugador, por disparo enemigo y por muerte de cada nave. El sonido no depende de la supervivencia de la nave. PowerUp queda preparado, sin integración funcional todavía.
- Recursos OGG de Kenney: laserSmall_000 → PlayerShoot; laserRetro_002 → EnemyShoot; explosionCrunch_001 → EnemyExplosion; explosionCrunch_004 → PlayerExplosion; forceField_000 → PowerUp. Licencia del paquete pendiente de cotejo documental.
- MusicManager independiente: BackgroundMusic.mp3, Play On Awake, Loop, volumen 0.20, Spatial Blend 0. Importación Vorbis, Streaming indicado y funcionamiento posterior confirmado por el usuario. La causa inicial de la interrupción del bucle no se aisló. Título, autor y licencia de la pista descargada pendientes de confirmación.
- Equilibrado iterativo: intervalo de aparición 2 → 0.8 s; intervalo enemigo 1.5–3 → 0.4–0.8 → 0.2–0.5 s. Se propuso reducir cadencia del jugador a 0.35 s, pero el usuario confirmó que no fue necesario: se mantiene 0.2 s. Se propuso reducir escala de volumen enemigo de 0.35 a 0.10; valor final no cotejado directamente en código.
- Pruebas de audio confirmadas (8/8): compilación, disparo jugador, disparo enemigo, explosión enemiga, explosión jugador, continuidad sonora durante Game Over, volumen aceptable y reinicio. Música y jugabilidad posterior confirmadas por el usuario. No se ha probado build independiente.
- Commit funcional `a6f5482`: Add sound effects, background music and rebalance enemy difficulty. 22 archivos, +527/-12; push confirmado, main sincronizada con origin/main y árbol limpio. Advertencias LF/CRLF no bloqueantes.
- Evidencias: capturas reales de MusicManager, importación MP3 y prefab Enemy (fase intermedia 0.4–0.8 s); los valores posteriores se basan en la prueba comunicada por el usuario.

## Continuidad actual

Hito 12 completo en editor. Próximo paso: oleadas y dificultad progresiva, después power-ups, jefe final con FSM, menú, build Windows, itch.io, vídeo y memoria. Commit documental pendiente. Confirmar créditos de audio antes de distribuir.

## 07/12/2026 - Botón de salida

- Incorporación del botón SALIR al panel Game Over.
- Ajuste de posiciones y dimensiones de la interfaz.
- Personalización de los colores del botón.
- Implementación del método ExitGame() en GameManager.
- Compilación condicional mediante UNITY_EDITOR.
- Prueba satisfactoria de reinicio y salida en el editor.
- Pendiente de verificar la salida en el ejecutable.

Commit: 3f0b623