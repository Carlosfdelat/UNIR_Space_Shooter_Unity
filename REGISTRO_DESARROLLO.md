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

Próximo hito: disparo doble con dos SpawnPoint, prefab de proyectil, barra espaciadora, cadencia configurable y eliminación fuera de pantalla. Pendientes posteriores: enemigos, oleadas, colisiones, HUD, mejoras, jefe, menús, audio, compilación y publicación. Son propuestas, no funcionalidades realizadas.
