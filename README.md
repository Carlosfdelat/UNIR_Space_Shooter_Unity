# UNIR Space Shooter Unity

Proyecto académico de Carlos Fernández de la Torre — Máster en Diseño y Desarrollo de Videojuegos, UNIR.

Shooter horizontal 2D desarrollado con Unity 6.6, URP y C#. Estado actual: movimiento WASD/flechas, límites de cámara, fondo procedural con tres capas de parallax y disparo doble continuo.

## Ejecutar
Clonar https://github.com/Carlosfdelat/UNIR_Space_Shooter_Unity, abrir la carpeta con Unity Hub usando la versión 6000.6.8f1, abrir Assets/Scenes/GameScene.unity y pulsar Play. La compilación independiente está pendiente de verificar.

## Documentación
Consultar REGISTRO_DESARROLLO.md y LICENSE_ASSETS.md. El disparo doble está verificado en el editor (7/7 pruebas). Los enemigos y las colisiones están pendientes. Último commit funcional: `eef3a42`.

## Controles
- WASD o flechas: movimiento.
- Espacio mantenido: disparo doble (intervalo nominal de 0,2 s).

## Arquitectura actual
- `PlayerController.cs`: movimiento y límites.
- `StarfieldController.cs`: estrellas procedurales y parallax.
- `PlayerShooting.cs`: generación de proyectiles desde dos puntos.
- `Projectile.cs`: movimiento físico y eliminación automática.
- `Assets/Prefabs/PlayerProjectile.prefab`: plantilla reutilizable.
