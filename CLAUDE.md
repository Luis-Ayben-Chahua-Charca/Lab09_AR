# Lab 09 – Realidad Aumentada con Vuforia (DSJ 2026B, UNSA)

Guía para el agente que me ayude con este laboratorio. Léela completa antes de hacer algo y actualiza la sección **Estado** al terminar cada sesión.

## Contexto
- Curso: Desarrollo de Software para Juegos (DSJ), UNSA, semestre 2026B. Docentes: José Alfredo Sulla Torres, Roxana Limache Calatayud.
- Práctica **individual**. Entrega: **viernes 27/11/2026**. El PDF dice 24/11, pero es la copia del profesor y no se actualizó la fecha para mi grupo.
- Enunciado: `CONT3_2026B_DSJ_LAB09_Realidad_Aumentada.pdf` (18 págs.). Lab anterior: Lab 08 Flocking (`D:\dev\Lab08_Flocking`).
- Herramientas: Unity 6, Vuforia Engine, Android Build Support, paquete `SolarSystem.unitypackage` (está en esta carpeta) y un celular Android.
- Objetivo: construir la app "Solar". Al apuntar la cámara a la imagen SolarSystem aparece un planeta en RA, y los botones Previo/Siguiente cambian de planeta en ciclo.

## Reglas de trabajo
1. **Primero la base del enunciado tal cual**, después verificar, y solo al final extras o informe. No agregues mejoras que no te pida.
2. Commits en **Conventional Commits** (`feat:`, `fix:`, `chore:`, `docs:`...), **sin** líneas `Co-Authored-By` ni ninguna atribución a Claude o a una IA. No hagas commit ni push sin que te lo pida.
3. Responde en español.
4. **Lo hago yo, no el agente:** crear la cuenta de Vuforia, aceptar términos, generar la licencia, instalar módulos en Unity Hub, todo lo que se hace en la GUI de Unity (clics en Inspector/Hierarchy) y tomar las capturas. El agente me guía paso a paso, escribe scripts y archivos y revisa los assets/YAML del proyecto para verificar lo que hice.
5. No edites archivos de `Library/`, `Temp/`, `Logs/`, `obj/` ni `UserSettings/`. Evita editar `.unity`/`.prefab`/`.asset` a mano salvo que sea un cambio trivial y yo lo apruebe; mejor dime qué tocar en el editor.
6. La license key de Vuforia queda guardada en `Assets/Resources/VuforiaConfiguration.asset`. No la pegues en el informe ni en el chat, y avísame si el repo remoto es público.

## Estructura esperada
```
D:\dev\Lab09_RealidadAumentada\
├── CLAUDE.md                  ← este archivo (repo git en esta carpeta raíz)
├── plan.md                    ← traspaso: cómo terminar el lab en otra máquina
├── SolarSystem.unitypackage   ← paquete de ejemplo del docente
├── Informe\Capturas\          ← capturas numeradas (CAPTURA_01.png ...)
└── Solar\                     ← proyecto Unity (con su .gitignore de Unity)
    └── Assets\
        ├── Scripts\MultiTargetVuforia.cs
        ├── Scenes\
        └── (SolarSystem, ImageTarget, Resources de Vuforia...)
```

## Plan por fases (marcar [x] al completar)

### Fase 0 – Preparación (yo)
- [x] Unity Hub: módulo **Android Build Support** + OpenJDK + Android SDK & NDK en la versión de Unity 6 que uso.
- [x] Cuenta en developer.vuforia.com; descargar `add-vuforia-package` (developer.vuforia.com/downloads/sdk).
- [x] Plan & Licenses > **Generate Basic License** > copiar la key.
- [x] Celular: Opciones de desarrollador + Depuración USB.

### Fase 1 – Proyecto Solar (pasos 1–5)
- [x] Proyecto 3D nuevo llamado **Solar** dentro de esta carpeta. Plantilla recomendada: **3D (Built-In Render Pipeline)**, para evitar materiales rosados. Si se usa URP, pasar por el Render Pipeline Converter en la Fase 3.
- [x] `git init` + `.gitignore` de Unity (el agente puede crearlo).
- [x] Eliminar la Main Camera.
- [x] File > Build Profiles > Android > **Switch Platform**.
- [x] Player Settings > Other Settings > Graphics APIs: **quitar Vulkan** (desmarcar Auto Graphics API si hace falta y dejar OpenGLES3).
- [x] Minimum API Level = **Android 6.0 'Marshmallow' (API 23)**.
- Verificación: `ProjectSettings/ProjectSettings.asset` → `AndroidMinSdkVersion: 23` y Vulkan fuera de `m_BuildTargetGraphicsAPIs` para Android.

### Fase 2 – Vuforia (pasos 6–16)
- [x] Assets > Import Package > Custom Package > `add-vuforia-package`; aceptar Update si lo pide.
- [x] Hierarchy > clic derecho > Vuforia Engine > **AR Camera**.
- [x] ARCamera > **Open Vuforia Engine configuration** > pegar la key en **App License Key**.
- [x] **Desactivar Include ARCore Library**.
- [x] Prueba temprana: Play en el editor con la webcam (debe verse la imagen de la cámara).
- Verificación: `Packages/manifest.json` incluye `com.ptc.vuforia.engine`, y existe `Assets/Resources/VuforiaConfiguration.asset` con la key no vacía (no mostrarla).

### Fase 3 – Contenido (pasos 18–22)
- [x] Importar `SolarSystem.unitypackage`.
- [x] Hierarchy > Vuforia Engine > **ImageTarget**; arrastrar la imagen `SolarSystem` (carpeta ImageTarget) al campo **Image** del Image Target Behaviour.
- [x] Arrastrar todos los prefabs de planetas (Sun … Neptune) como **hijos del ImageTarget**.
- [x] Seleccionarlos todos: **Position Y = 0.08** y **desactivarlos**.
- [x] Si salen rosados: Window > Rendering > Render Pipeline Converter (convertir materiales).

### Fase 4 – UI y script (pasos 23–39)
- [x] UI > Button (crea Canvas + EventSystem). Canvas en **Screen Space – Overlay**, no dentro del ImageTarget.
- [x] `ButtonPrevio`: anclaje **Bottom Center**, texto "Previo", fuente 25. Duplicar (Ctrl+D) → `ButtonSiguiente`, texto "Siguiente", movido al lado.
- [x] Si el proyecto usa solo el Input System, en el EventSystem pulsar "Replace with InputSystemUIInputModule". Si Vuforia da errores de input, Player Settings > Active Input Handling = **Both**.
- [x] Crear `Assets/Scripts/MultiTargetVuforia.cs` (el agente lo escribe, ver abajo). **Ojo:** el enunciado nombra el archivo `MultiTargetsVuforia` (con s), pero la clase es `MultiTargetVuforia`. El archivo debe llamarse igual que la clase o Unity no deja agregarlo.
- [x] Agregar el script al **ImageTarget**; **Start Model = Earth**; activar Earth.
- [x] ButtonPrevio > On Click > + > ImageTarget > `MultiTargetVuforia.ChangeARModel` = **-1**.
- [x] ButtonSiguiente > On Click > + > ImageTarget > `MultiTargetVuforia.ChangeARModel` = **1**.
- [x] Play: apuntar la webcam a la imagen SolarSystem (impresa o en otra pantalla) y probar que los botones ciclan Sun ↔ Neptune.

### Fase 4b – Ejercicios 1 y 2: Wiki AR de Tupac Amaru II 1780 (pedido por el usuario)
Reemplaza a Quaternius: los modelos y la animación idle propios cubren "otros assets animados" (Ej. 1) y "RA vinculada a su proyecto" (Ej. 2).
- Escenas: `Menu` (Camera normal + Canvas, sin Vuforia) → `Solar` (SampleScene renombrada, + botón Menú) y `TupacAmaru` (copia de Solar).
- Assets copiados de `D:\dev\tupac-amaru-ii-1780` con sus `.meta` a `Solar/Assets/TupacAmaru/`: `unit_comunero_a_01`, `bld_chacra_01`, `bld_deposito_01`, `bld_herreria_01`, `bld_obraje_01`, `anim_humano_idle_01` (Humanoid, clip `idle`, loop) y `tex_palette_256.png`. Los FBX no traen material (en el juego es URP): usar un material **Standard** con la paleta.
- Scripts (agente): `Assets/Scripts/CambiarEscena.cs` (`Cargar(string)`), `Assets/Scripts/WikiAR.cs` (categorías Unidades/Edificios, `ChangeARModel(int)`, `MostrarCategoria(int)`, `MostrarLeyenda(bool)`, leyenda desde JSON por nombre del modelo). Datos: `Assets/TupacAmaru/Wiki/wiki_tupac_amaru.json`.
- Jerarquía en TupacAmaru: `ImageTarget` (imagen portada) → `Unidades` → `unit_comunero_a_01`; `Edificios` → `bld_chacra_01`, `bld_deposito_01`, `bld_herreria_01`, `bld_obraje_01`. Canvas: Unidades, Edificios, Previo, Siguiente, Menú, PanelLeyenda (Titulo, Descripcion).
- [x] Portada: `Assets/TupacAmaru/ImageTargets/PortadaTupacAmaru.jpg` (1024x1536, convertida de WebP a JPG por el agente).
- [x] Escenas armadas y probadas (Menu, Solar, TupacAmaru). [ ] Capturas.

### Fase 5 – APK (pasos 40–41)
- [ ] File > Build and Run con el celular conectado por USB (o Build y luego instalar el APK a mano). Guardar el APK en `Solar/Builds/`, que va en el `.gitignore`.
- [ ] Probar en el celular el tracking, los botones y el ciclo de planetas.

### Fase 6 – Informe
- [ ] Capturas: Build Profiles/Player Settings, configuración de Vuforia (con la key tapada), Hierarchy con el ImageTarget y los planetas, Inspector del script con Start Model, On Click de ambos botones, Play con webcam, app en el celular.
- [x] Borrador en `Informe/Informe_Lab09.md` (ignorado por git; se copia a Google Docs). Secciones: datos, objetivos, marco conceptual (RA, Vuforia, alternativas ARCore/ARKit/Wikitude), desarrollo paso a paso con `[CAPTURA n]`, explicación del script, observaciones y limitaciones (luz, distancia, ángulo, calidad/contraste del target, marca de agua de la licencia Basic, rendimiento), conclusiones.
- [ ] **Corrección (sesión 12):** el PDF **sí trae** III. Ejercicios (1. probar otros assets animados en la App; 2. integrar RA a su proyecto; 3. informe al aula virtual), IV. Cuestionario (¿Qué es RA?; ¿Cómo integrar RA a apps de videojuegos?) y V. Referencias (Wijesooriya 2023, Mastering AR Development with Unity; video youtube.com/watch?v=IjNUBcEDwk0). Criterios: configurar Unity 6/Vuforia/Android, implementar y validar el Image Target, registrar pruebas, documentar.

## Script (fiel al enunciado, archivo `MultiTargetVuforia.cs`)
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiTargetVuforia : MonoBehaviour
{
    [SerializeField] private GameObject startModel;
    private int modelsCount;
    private int indexCurrentModel;

    void Start()
    {
        modelsCount = transform.childCount;
        indexCurrentModel = startModel.transform.GetSiblingIndex();
    }

    public void ChangeARModel(int index)
    {
        transform.GetChild(indexCurrentModel).gameObject.SetActive(false);
        int newIndex = indexCurrentModel + index;
        if (newIndex < 0)
        {
            newIndex = modelsCount - 1;
        }
        else if (newIndex > modelsCount - 1)
        {
            newIndex = 0;
        }
        GameObject newModel = transform.GetChild(newIndex).gameObject;
        newModel.SetActive(true);
        indexCurrentModel = newModel.transform.GetSiblingIndex();
    }
}
```
Notas: falla con NullReference si `startModel` está vacío, así que asignar Earth antes de dar Play. Cuenta **todos** los hijos del ImageTarget, por lo que no hay que meter otros objetos como hijos (solo los planetas).

## Problemas frecuentes
- Planetas rosados → Render Pipeline Converter o plantilla Built-In.
- Botones que no responden → falta el EventSystem o su módulo no es el del Input System.
- "Can't add script" → el nombre del archivo no coincide con la clase.
- El target no se detecta → poca luz, reflejos en la pantalla o imagen muy pequeña. Probar impresa.
- El build falla → falta el SDK/NDK/JDK del módulo Android, Vulkan sigue activo o el API mínimo es menor a 23.
- Pantalla negra en el celular → permiso de cámara denegado; revisar los permisos de la app.

## Estado
- 2026-11-23: plan definido. La carpeta solo tiene `SolarSystem.unitypackage`; aún no existe el proyecto Solar. Próximo paso: Fase 0 (yo) y luego Fase 1.
- 2026-11-23 (sesión 2): Fase 0 completada por el usuario. La carpeta sigue sin `Solar/`. Próximo paso: Fase 1 (crear el proyecto Solar en Unity Hub).
- 2026-11-23 (sesión 3): Proyecto `Solar` creado (Unity 6000.6.2f1, Built-In RP, sin URP en el manifest). Main Camera ya eliminada. `.gitignore` y `git init` hechos en `Solar/` (sin commits). **Desviación:** Min API = 26 (Android 8.0) en vez de 23, porque Unity 6.6 no ofrece menos; anotarlo en el informe. **Fase 1 completada y verificada:** Android activo, Vulkan fuera (solo OpenGLES3, Auto Graphics API off), SampleScene en Build Profiles. Próximo paso: Fase 2 (Vuforia). Aviso para Fase 4: `activeInputHandler: 1` (solo Input System).
- 2026-11-23 (sesión 4): Vuforia 11.4.4 importado: `com.ptc.vuforia.engine` en manifest (tarball local `Solar/Packages/com.ptc.vuforia.engine-11.4.4.tgz`, 138 MB, ya en `.gitignore` por el límite de 100 MB de GitHub) y resuelto en PackageCache. Aún no existe `Assets/Resources/VuforiaConfiguration.asset`. Próximo paso: AR Camera, licencia, desactivar ARCore (Fase 2).
- 2026-11-23 (sesión 5): la licencia **no** estaba generada (solo se habían aceptado términos de descarga). Se guía al usuario a generarla en el portal de Vuforia (pasos 10–14 del PDF) antes de pegarla en la AR Camera.
- 2026-11-23 (sesión 6): AR Camera en SampleScene, `VuforiaConfiguration.asset` existe con la key no vacía (no mostrada) y `autoImportArcore: 0`. Vuforia inicia sin errores ni warnings (log: 'Starting Vuforia Engine instance...SUCCESS', cámara externa/webcam iniciada). **Pendiente:** el Game view se ve negro en Play; sospecha: Vuforia usa 'EShare Virtual Camera' en vez de 'Integrated Camera' o la webcam está ocupada. Verificar antes de pasar a la Fase 3.
- 2026-11-23 (sesión 7): Fase 2 completada. La pantalla negra era la cámara virtual EShare; al deshabilitarla la webcam integrada se ve bien en Play. Próximo paso: Fase 3 (importar SolarSystem.unitypackage, ImageTarget, planetas).
- 2026-11-27 (sesión 8): Fase 3 verificada en la escena: ImageTarget con imagen SolarSystem (0.2 x 0.143), 9 planetas hijos, Y=0.08, desactivados, sin materiales rosados. **Ojo:** los hijos quedaron en orden alfabético (Earth, Jupiter, Mars, Mercury, Neptune, Saturn, Sun, Uranus, Venus); el script cicla por orden de hermanos, así que conviene reordenarlos en Hierarchy a Sun…Neptune (el PDF, paso 22, asume Sun primero y Neptune último). Script `Assets/Scripts/MultiTargetVuforia.cs` creado por el agente (fiel al enunciado). Próximo paso: Fase 4 (botones, script en ImageTarget, On Click).
- 2026-11-27 (sesión 9): Fase 4 revisada en la escena. OK: Canvas Screen Space-Overlay, ButtonPrevio/ButtonSiguiente (Bottom Center, textos y fuente 25), EventSystem con InputSystemUIInputModule, planetas reordenados Sun…Neptune, script en ImageTarget con Start Model = Earth, On Click -1 / +1 → ImageTarget.ChangeARModel. **Falla (planetas no se ven):** (1) Earth está desactivado; (2) Earth tiene Position (0,0,0) y Scale 1 (el prefab es 0.1, 10× más grande que el target de 0.2 m); (3) los otros 8 tienen Position X=0.64182, Z=0.73064 (fuera del target, deben ser 0). (4) En los dos últimos Play el log solo muestra 'SolarSystem NO_POSE -- NOT_OBSERVED': el target nunca se detectó.
- 2026-11-27 (sesión 10): escena corregida (Earth activo, Scale 0.1, todos en (0, 0.08, 0)). El Mesh Renderer que se apaga en Play es **comportamiento normal** de `DefaultObserverEventHandler` de Vuforia: llama a OnTrackingLost al inicio y apaga Renderer/Collider/Canvas de los hijos hasta que el target pasa a TRACKED/EXTENDED_TRACKED/LIMITED. El log sigue mostrando solo 'SolarSystem NO_POSE -- NOT_OBSERVED' → el problema real es que la webcam no detecta la imagen. Pendiente: lograr detección (imagen grande, brillo, sin reflejos, sin espejo).
- 2026-11-27 (sesión 11): con la webcam tapada y activando el Mesh Renderer a mano en pausa, se ve Earth y Siguiente pasa a Mars → script, orden y botones funcionan. Los renderers apagados son de Vuforia (target no detectado), no de SetActive. Pendiente: probar con la imagen SolarSystem frente a la webcam (o Play Mode Simulator de Vuforia) y luego Fase 5.
- 2026-11-27 (sesión 13): el usuario confirma que todo funciona en Play con la imagen SolarSystem. Ejercicio 1 (otros assets animados): propuesto Mixamo (FBX, astronauta\/personaje con animación en loop) o Quaternius Ultimate Space Kit (CC0), agregado como hijo extra del ImageTarget para que el script lo incluya en el ciclo. Ejercicio 2 (RA en su proyecto): **sí es aplicable**: `D:\dev\tupac-amaru-ii-1780` tiene FBX de unidades (unit_comunero_a_01, unit_base_*) y animaciones humanas (anim_humano_idle_01\/02, anim_humano_walk); sus materiales son URP → en Solar (Built-In) asignar material Standard. Próximo: ejercicios y luego informe.
- 2026-11-27 (sesión 14): diseño de la Wiki AR (Fase 4b) acordado; assets copiados, scripts `CambiarEscena.cs` y `WikiAR.cs` y JSON escritos (aún sin compilar en Unity). Falta: portada para el ImageTarget y armado de escenas por el usuario.
- 2026-11-27 (sesión 15): escrito `plan.md` (traspaso completo). Repo movido a la raíz `Lab09_RealidadAumentada/` (se borró `Solar/.git`, que no tenía commits) y subido a https://github.com/Luis-Ayben-Chahua-Charca/Lab09_AR (**público**). Excluidos: `VuforiaConfiguration.asset` (key), `Packages/*.tgz` y `*.unitypackage` (SDK Vuforia), PDF del enunciado, `QCAR/`. TupacAmaru a medio armar (ver plan.md §5.1); falta escena Menu, APK e informe.
- 2026-11-27 (sesión 16, nueva PC `C:\dev\Lab09_AR`): Vuforia reinstalado (el `.tgz` se copió a mano a `Solar/Packages/` porque el script de migración no corrió; se borró la copia de `Assets/Editor/Migration`). Key cargada, `TRACKED` OK. TupacAmaru terminada: `WikiAR` ahora usa los hijos del ImageTarget si *Categorias* está vacío; Canvas en Scale With Screen Size 1080x1920. Escena Menu creada; Scene List Menu(0), Solar(1), TupacAmaru(2); todo probado en Play. Informe redactado con marcadores `[CAPTURA n]`. Build falló: Vuforia 11.4 exige **Min API 29** (Android 10); cambiar en Player Settings e informe actualizado. Próximo: APK como release de GitHub, prueba en celular, capturas.
- 2026-11-30 (sesión 17): agregados los líderes `unit_tupac_amaru`, `unit_micaela_bastidas` y `unit_tomasa_tito` (FBX + .meta copiados de `C:\dev	upac-amaru-ii-1780`, Rig None, sin animación porque el rig está mal) a `Assets/TupacAmaru/Models/Units/`, con sus fichas en el JSON (datos de 06_Fichas y 03_Balance §5). Falta que el usuario los arrastre a `Unidades` en la escena (escala 0.1, rotación Y 180, inactivos) y los pruebe.
