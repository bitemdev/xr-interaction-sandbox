# Roadmap: XR Interaction Sandbox (Proyecto 1)

Objetivo: escena Unity VR con interacciones XR generales y overlay de rendimiento. Sin diseño de juego.

## Por qué no es oneshot

- Las escenas y prefabs de Unity son YAML con GUIDs. Sin el Editor no se pueden montar de forma fiable.
- No puedo ejecutar Play mode, el XR Device Simulator ni el build. La verificación es tuya.
- Los modelos 3D vienen de Blender (paso 1).

## Testing

- Solo pruebas manuales mínimas en el XR Device Simulator, una línea por paso (TEST NOW).
- Sin hardware: no hay prueba de headset, mandos reales ni háptico.

## Paso 0. Proyecto base

- Proyecto Unity 6.5 (6000.5.8f1, no es LTS; decisión: se mantiene esta versión), plantilla URP 3D.
- Instalar: XR Interaction Toolkit 3.5.1, OpenXR Plugin 1.17.0, Input System 1.20.0 (ya presente). XR Plug-in Management 4.5.4 entra como dependencia de OpenXR (4.5.1 falla en 6000.5: requiere `com.unity.modules.vr`). Ya están en `Packages/manifest.json`.
- XR Device Simulator: es un Sample del paquete XR Interaction Toolkit, no un paquete. Importado en `Assets/Samples/XR Interaction Toolkit/3.5.1/` (junto con Starter Assets, sin DemoScene).
- OpenXR activo para Standalone vía `Assets/XR/`. Escena `Assets/Scenes/XRSandbox.unity` en Build Settings.
- Project Settings > XR Plug-in Management: activar OpenXR.
- Escena `XRSandbox` con XR Origin, suelo y luz.
- `.gitignore` de Unity. Sin commits hasta que lo pidas.

TEST NOW: Play con XR Device Simulator. Consola sin errores.

## Paso 1. Modelos de Blender (te los pido yo; hasta que lleguen uso primitivas con las mismas medidas)

Especificaciones:

- Unidades: metros. 1 unidad de Blender = 1 m. Escala aplicada.
- Origen: en el punto de agarre. Para el objeto de encaje, en el eje de la llave.
- Un FBX por objeto, un solo material por objeto. Máximo 2.000 triángulos por objeto.

| Archivo | Nombre en Unity | Medidas aprox. | Masa (en Unity) | Uso |
|---|---|---|---|---|
| `SM_Grab_Light.fbx` | `SM_Grab_Light` | 0.15 x 0.15 x 0.15 m | 0.2 kg | Agarre ligero |
| `SM_Grab_Heavy.fbx` | `SM_Grab_Heavy` | 0.30 x 0.15 x 0.15 m | 5 kg | Agarre pesado |
| `SM_Snap_Key.fbx` | `SM_Snap_Key` | 0.10 m de largo, 0.03 m de grosor | 0.3 kg | Objeto que encaja |
| `SM_Socket_Base.fbx` | `SM_Socket_Base` | 0.20 m de diámetro, 0.02 m de alto | Sin Rigidbody | Socket con marca de la llave |

### Cómo hacerlo en Blender

- **Unidades:** Scene Properties > Units > Unit System: Metric, Unit Scale: 1.0, Length: Meters.
- **Medidas:** selecciona el objeto, pulsa N > pestaña Item > Dimensions. Escribe X, Y, Z en metros.
- **Aplicar escala:** Ctrl+A > All Transforms.
- **Origen:** coloca el 3D cursor en el punto de agarre (Shift+clic derecho), luego Object > Set Origin > Origin to 3D Cursor.
- **Peso:** Blender no tiene campo de masa que llegue a Unity. Se pone en Unity, en el componente Rigidbody > Mass. No hay nada que hacer en Blender.
- **Exportar:** File > Export > FBX (.fbx). Selected Objects, Object Types: Mesh, Apply Transform activado, Forward: -Z, Up: Y, Bake Animation desactivado.

TEST NOW: tras importar, el objeto mide lo indicado frente al XR Origin.

## Paso 2. Objetos agarrables

- Los tres objetos llevan Rigidbody, collider y XR Grab Interactable.
- Ligero: movement type Instantaneous. Pesado: Velocity Tracking, para que se note el peso al seguir la mano.
- La masa es la única diferencia física entre ligero y pesado.
- El retraso visible del pesado sale del suavizado de posición y rotación (Velocity Tracking por sí solo ignora la masa al seguir la mano).
- Modelos en `Assets/Models/`; objetos en `XRSandbox` bajo `Grabbables`, sobre `Work Table`.

TEST NOW: agarrar y soltar el pesado. Debe ir con retraso frente a la mano.

## Paso 3. Socket de encaje

- `SM_Socket_Base` con XR Socket Interactor.
- Un filtro (IXRSelectFilter) acepta solo `SM_Snap_Key` y rechaza los demás objetos.
- Dos componentes separados:
  - `SocketAcceptanceRule`: lógica de aceptación, sin referencias a input XR.
  - `SocketFeedbackVisuals`: color en hover, en rechazo y en éxito.

TEST NOW: acercar la llave al socket y soltarla, debe encajar. Acercar el ligero, debe rechazarse con feedback visual.

## Paso 4. Teletransporte y giro

- TeleportationProvider, XR Ray Interactor en modo arco, suelo como Teleportation Area.
- Giro: snap turn por defecto. Una opción en el inspector cambia a giro continuo.

TEST NOW: teletransportarse con el arco. Cambiar snap turn a continuo y volver a probar.

## Paso 5. Panel UI en world space

- Canvas World Space con un botón (enciende/apaga la luz) y un slider (intensidad de la luz).
- Interacción con XR UI Input Module.

TEST NOW: pulsar el botón y mover el slider. La luz cambia.

## Paso 6. Overlay de rendimiento

- `PerformanceOverlay`: tiempo de frame (ms) y draw calls (ProfilerRecorder, categoría Render).
- Canvas head-locked, pequeño, en la esquina inferior izquierda de la vista. Se activa/desactiva con un botón del controlador izquierdo (InputActionReference).

TEST NOW: alternar el overlay con el botón. Muestra frame time y draw calls.

## Paso 7. Feedback háptico y visual

- Vibración al agarrar y al encajar (SendHapticImpulse en el controlador). Código sin verificar.
- Feedback visual de agarre y encaje obligatorio. Es lo que se verifica.

TEST NOW: agarrar y encajar. Hay respuesta visual.

## Paso 8. Cierre

- README: arquitectura (qué es lógica y qué es input), cómo correrlo en el simulador, lista de interacciones, háptico sin verificar.
- Build Profiles > Windows: OpenXR activo, build standalone.
- Revisar criterios de aceptación: interacciones en el simulador, consola limpia, lógica de socket separada del input.

TEST NOW: el build se genera sin errores. Recorrer la lista de interacciones del README en el simulador.

## Pendiente

- El build arranca sin headset: no lo puedo garantizar. Lo sabrás al probarlo tú.
