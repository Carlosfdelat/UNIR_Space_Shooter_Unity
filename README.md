# UNIR Space Shooter Unity

Proyecto académico de Carlos Fernández de la Torre — Máster en Diseño y Desarrollo de Videojuegos, UNIR.

Shooter horizontal 2D desarrollado con Unity 6.6, URP y C#. Estado actual: movimiento WASD/flechas, límites de cámara, fondo procedural con tres capas de parallax y disparo doble continuo, generación aleatoria de enemigos, sistema de daño, disparos enemigos, vida del jugador, HUD dinámico, puntuación, Game Over, reinicio explosiones de enemigos y jugador, efectos sonoros, música ambiental y dificultad enemiga reajustada.

## Ejecutar
Clonar https://github.com/Carlosfdelat/UNIR_Space_Shooter_Unity, abrir la carpeta con Unity Hub usando la versión 6000.6.8f1, abrir Assets/Scenes/GameScene.unity y pulsar Play. La compilación independiente está pendiente de verificar.

## Documentación
Consultar REGISTRO_DESARROLLO.md y LICENSE_ASSETS.md. El disparo doble está verificado en el editor (7/7 pruebas). Movimiento, generación y daño de enemigos verificados (19/19 pruebas). Disparos enemigos y vida del jugador verificados (19/19 pruebas). HUD dinámico verificado durante una partida: vida 10/100, 1600 puntos y 16 enemigos eliminados. Game Over y reinicio: 22/22 comprobaciones confirmadas por el usuario en el editor. Explosiones verificadas (16/16 pruebas, commit `6e3044b`). Audio verificado (8/8 pruebas); música y equilibrado confirmados por el usuario. Último commit funcional: `a6f5482`. Próximo paso: oleadas y dificultad progresiva.

## Controles
- WASD o flechas: movimiento.
- Espacio mantenido: disparo doble (intervalo nominal de 0,2 s).

## Arquitectura actual
- `PlayerController.cs`: movimiento y límites.
- `StarfieldController.cs`: estrellas procedurales y parallax.
- `PlayerShooting.cs`: generación de proyectiles desde dos puntos.
- `Projectile.cs`: movimiento físico, daño según bando y eliminación automática.
- `Assets/Prefabs/PlayerProjectile.prefab`: plantilla reutilizable.

- `EnemyMovement.cs`: movimiento y limpieza de enemigos.
- `EnemySpawner.cs`: generación aleatoria periódica.
- `EnemyHealth.cs`: vida, daño y destrucción.
- `Assets/Prefabs/Enemy.prefab`: plantilla de enemigo.

- `EnemyShooting.cs`: disparos automáticos con intervalos aleatorios.
- `PlayerHealth.cs`: vida, daño, invulnerabilidad y muerte.
- `Assets/Prefabs/EnemyProjectile.prefab`: proyectil hostil.

- `GameManager.cs`: Singleton de escena, puntuación, contador de enemigos abatidos (100 puntos por defecto), estados Playing/GameOver, interfaz final y recarga de escena.
- `HUDController.cs`: actualización de vida, puntuación y eliminados mediante Slider y TextMeshPro.
- `HUDCanvas`: interfaz superior adaptable, resolución de referencia 1920 × 1080.

- `EnemyExplosion.prefab` y `PlayerExplosion.prefab`: partículas radiales, tiempo no escalado y autodestrucción.

## Audio y equilibrado
- `AudioManager.cs`: Singleton de escena, AudioSource 2D y PlayOneShot; cuatro efectos integrados y clip de power-up preparado.
- `MusicManager`: AudioSource independiente, Play On Awake, Loop, volumen 0.20; importación Vorbis con Streaming.
- Aparición de enemigos: 0.8 s; disparo enemigo: 0.2–0.5 s; jugador: 0.2 s, dos proyectiles por ráfaga.
- Efectos Kenney Sci-fi Sounds; verificar licencia del paquete y título, autor y licencia de la pista musical antes de publicar.

- Game Over screen with final score, enemy kill
  count, restart and exit buttons.
- Exit functionality supported in both Unity
  Editor and standalone builds.