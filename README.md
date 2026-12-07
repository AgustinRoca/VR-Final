# VR-Final

Trabajo final de Realidad Virtual (ITBA, segundo cuatrimestre de 2021): una cafetería en realidad virtual para Google
Cardboard. El jugador atiende a los clientes, llena tazas y arma bandejas con comida siguiendo una lista de tareas, y
puede usar una radio y palancas del local. Se interactúa con la mirada, mediante una retícula.

## Cómo se juega

- Cada poco más de un minuto entra un cliente, hace la fila y, al llegar al mostrador, pide dos comidas al azar (entre
  cupcakes, donas y torta de chocolate) y un café. El pedido aparece en la lista de tareas y en la pantalla.
- Para armarlo hay que poner un plato en la bandeja de pedidos, las dos comidas sobre el plato (se toman de las bandejas
  de la vitrina, que se reponen al minuto) y al lado una taza llena: se llena dejándola bajo la cafetera y apretando su
  botón, que baja la palanca durante 5 segundos.
- Con el pedido completo, el cliente se va o se sienta a comer dos minutos en una de las tres sillas libres.
- La radio se prende y se apaga mirándola y haciendo clic, pero no suena: su música y las voces de los clientes eran
  audio de YouTube y se sacaron del repositorio. Para devolvérselas hay que asignar clips propios al `AudioSource` de
  `Assets/Objects/radio/radio.prefab` y a las listas de `PlayRandomAudio` de los prefabs de los clientes. De fondo
  pasan autos y sirenas y ladra un perro.

## Requisitos

- Unity 2020.3.16f1 (`TP5/ProjectSettings/ProjectVersion.txt`, o otra 2020.3 LTS) con soporte para Android o iOS.
- [Cardboard XR Plugin](https://github.com/googlevr/cardboard-xr-plugin) v1.9.0. Unity lo descarga solo desde GitHub
  (está declarado en `TP5/Packages/manifest.json`), así que hace falta `git` en el `PATH`.

## Abrir y ejecutar

1. En Unity Hub, "Open" y elegir la carpeta `TP5/`.
2. Abrir la escena `Assets/Scenes/scene.unity` y darle Play. En el editor se mira alrededor manteniendo apretado
   Control izquierdo y moviendo el mouse; el clic izquierdo o la barra espaciadora agarran, sueltan y aprietan lo que
   está bajo la retícula.
3. Para el teléfono: File > Build Settings > Android > Build And Run, y usar el visor Cardboard. Tocar la pantalla (o el
   botón del visor) equivale al clic.

## Estructura

- `TP5/Assets/Scripts/`:
  - `ReticleManager`: la retícula; agarra, suelta y apoya objetos, y aprieta botones.
  - `CustomerManager`, `Peson`: llegada de clientes, su recorrido por el local y las sillas libres.
  - `TrayManager`, `PlateManager`, `ToDoListManager`, `FoodName`: pedidos, lo que hay en la bandeja y en el plato, y la
    lista de tareas.
  - `fillMug`, `fillThisMug`, `LeverManager`: la cafetera.
  - `RadioController`, `SoundManager`, `playSteps`, `moveFromTo` y `Assets/Audio/PlayRandomAudio.cs`: radio, sonidos de
    fondo, pasos y vehículos que pasan.
- `TP5/Assets/Resources/Prefabs/`: vitrina, comidas, tazas, platos y muebles.
- `TP5/Assets/Objects/`, `TP5/Assets/Audio/`, `TP5/Assets/Materials/`: modelos, sonidos y materiales, en su mayoría de
  terceros.
- `TP5/Assets/Plugins/`: Steam Audio (con su integración para FMOD) y Texture Channel Mixer.
- `TP5/Tests/`: pruebas de `FoodName`, fuera de `Assets` para que Unity no las compile.
- `.github/`: CI que compila los scripts propios contra las DLL de UnityEngine 2020.3.16f1 de la imagen del editor de
  [GameCI](https://game.ci), sin abrir Unity (no hace falta licencia), y corre las pruebas. No prueba el juego.

## Estado

Trabajo práctico terminado; no se mantiene.

## Licencia

El código está bajo la [licencia MIT](LICENSE). Los modelos 3D, sonidos y texturas de terceros en `TP5/Assets` mantienen
sus propias licencias; [CREDITS.md](CREDITS.md) dice de dónde salió cada uno y con qué licencia.
