# Plan para terminar el Lab 09 – Realidad Aumentada con Vuforia

Documento de traspaso para el agente (o la persona) que continúe el laboratorio en otra máquina.
Leer también [CLAUDE.md](CLAUDE.md): tiene las reglas de trabajo, el plan por fases con casillas y el historial en **Estado**.

- Curso: Desarrollo de Software para Juegos (DSJ), UNSA, 2026B. Práctica **individual**.
- Entrega: **viernes 27/11/2026** (el PDF dice 24/11; no aplica a este grupo).
- Estado al 27/11/2026: la app base "Solar" funciona en el editor. La extensión (Wiki AR de Tupac Amaru) está a medio armar. Faltan la escena Menu, el APK y el informe.

---

## 1. Reglas que hay que respetar

1. Responder en **español**.
2. Commits en **Conventional Commits** (`feat:`, `fix:`, `chore:`, `docs:`…) **sin** `Co-Authored-By` ni ninguna mención a una IA. No hacer commit ni push sin que el usuario lo pida.
3. El usuario hace todo lo de la GUI de Unity (Inspector, Hierarchy, Build) y las capturas. El agente guía paso a paso, escribe scripts y archivos, y **verifica leyendo el YAML** de escenas y assets.
4. No editar `Library/`, `Temp/`, `Logs/`, `obj/`, `UserSettings/`. No editar `.unity`/`.prefab`/`.asset` a mano salvo cambio trivial aprobado.
5. La license key de Vuforia **no** está en el repo (es público). Nunca pegarla en chat, informe ni commits.

---

## 2. Puesta en marcha en la máquina nueva

El repo **no incluye** el SDK de Vuforia (138 MB, supera el límite de GitHub y no es redistribuible) ni la configuración con la key.

1. **Unity Hub**: instalar **Unity 6000.6.2f1** con **Android Build Support** (OpenJDK + Android SDK & NDK).
2. Clonar: `git clone https://github.com/Luis-Ayben-Chahua-Charca/Lab09_AR.git`.
3. **Vuforia 11.4.4**: descargar `add-vuforia-package-11-4-4.unitypackage` desde https://developer.vuforia.com/downloads/sdk (iniciar sesión).
4. Abrir `Solar/` en Unity Hub. Es normal que la primera vez falle la resolución de `com.ptc.vuforia.engine` (el manifest apunta a `file:com.ptc.vuforia.engine-11.4.4.tgz`, que no está). Entrar en Safe Mode si lo pide o ignorar y seguir.
5. Assets > Import Package > Custom Package > el `add-vuforia-package-11-4-4.unitypackage`. Su script `Assets/Editor/Migration/AddVuforiaEnginePackage.cs` copia el `.tgz` a `Solar/Packages/` y lo registra. Esperar a que compile.
6. **License key**: Vuforia crea `Assets/Resources/VuforiaConfiguration.asset` vacío (está en `.gitignore`). Abrir cualquier escena AR > seleccionar **ARCamera** > **Open Vuforia Engine configuration** > pegar la key (developer.vuforia.com > Plan & Licenses > la licencia Basic ya creada) y dejar **Include ARCore Library desactivado**.
7. Verificar: Play en `Solar.unity` muestra la webcam. Si se ve negro, la PC puede estar entregando una cámara virtual: en la laptop original fue "EShare Virtual Camera" (se deshabilitó en el Administrador de dispositivos).
8. Si faltan las fuentes de TextMesh Pro, Window > TextMeshPro > Import TMP Essential Resources (ya están en `Assets/TextMesh Pro`).

Imágenes para probar el tracking (mostrarlas en el celular o en otro monitor, brillo alto, sin reflejos, de frente a 20–40 cm):
- `Solar/Assets/Solar System/ImageTargets/SolarSystem.jpg` → escena Solar.
- `Solar/Assets/TupacAmaru/ImageTargets/PortadaTupacAmaru.jpg` → escena TupacAmaru.

---

## 3. Estructura del repositorio

```
Lab09_AR/
├── CLAUDE.md          ← reglas + plan por fases + historial (Estado)
├── plan.md            ← este archivo
├── .gitignore         ← raíz: excluye *.unitypackage, PDFs y temporales de Office
└── Solar/             ← proyecto Unity 6 (Built-In RP), plataforma Android
    ├── .gitignore     ← Unity + Packages/*.tgz + VuforiaConfiguration.asset + QCAR/
    ├── Packages/manifest.json
    ├── ProjectSettings/
    └── Assets/
        ├── Scenes/Solar.unity        ← app del enunciado (terminada)
        ├── Scenes/TupacAmaru.unity   ← Wiki AR (a medio armar)
        ├── Scripts/MultiTargetVuforia.cs  ← script del enunciado
        ├── Scripts/CambiarEscena.cs       ← carga escenas por nombre (menú)
        ├── Scripts/WikiAR.cs              ← wiki AR por categorías con leyenda
        ├── Solar System/                  ← paquete del docente (planetas, ImageTargets)
        ├── TupacAmaru/                    ← modelos, idle, paleta, portada, JSON
        ├── Editor/Migration/              ← script de Vuforia que instala el paquete
        └── TextMesh Pro/
```

No están en el repo: el PDF del enunciado (`CONT3_2026B_DSJ_LAB09_Realidad_Aumentada.pdf`, lo tiene el usuario), `SolarSystem.unitypackage` (ya importado en `Assets/Solar System`) y el SDK de Vuforia.

---

## 4. Lo que ya está hecho y verificado

| Fase | Resultado verificado en archivos |
|---|---|
| 1. Proyecto | Unity 6000.6.2f1, Built-In RP. Android activo. Graphics API solo **OpenGLES3** (Auto Graphics API off, Vulkan fuera). `AndroidMinSdkVersion: 26`. **Desviación:** el PDF pide API 23, pero Unity 6.6 no ofrece menos de 26. Anotarlo en el informe. |
| 2. Vuforia | Vuforia 11.4.4. ARCamera en la escena. Key cargada (en la máquina original). `autoImportArcore: 0`. Webcam funciona en Play. |
| 3. Contenido | ImageTarget con `SolarSystem` (0.2 × 0.143 m). 9 planetas hijos en orden **Sun, Mercury, Venus, Earth, Mars, Jupiter, Saturn, Uranus, Neptune**, todos en (0, 0.08, 0), escala del prefab. |
| 4. UI + script | Canvas Screen Space – Overlay. `ButtonPrevio`/`ButtonSiguiente` Bottom Center, fuente 25. EventSystem con `InputSystemUIInputModule`. `MultiTargetVuforia` en el ImageTarget, Start Model = Earth (Earth activo, resto inactivo). On Click: -1 / +1. **El usuario confirmó que funciona en Play con la imagen.** |

Datos útiles:
- El archivo del script se llama `MultiTargetVuforia.cs` (sin la "s" del PDF) porque debe coincidir con la clase.
- Que los Mesh Renderer aparezcan apagados en Play **es normal**: `DefaultObserverEventHandler` de Vuforia apaga Renderer/Collider/Canvas de los hijos del ImageTarget hasta que el target está TRACKED. Si no aparece nada, el problema es la detección de la imagen, no la escena. En la Console se ve `Target status: <nombre> TRACKED -- NORMAL` cuando detecta.

---

## 5. Pendiente

### 5.1 Terminar la escena TupacAmaru (Ejercicios 1 y 2)

Idea (acordada con el usuario): una **wiki del juego en RA**. Al apuntar a la portada del juego aparece un modelo; botones **Unidades/Edificios** cambian de categoría, **Previo/Siguiente** recorren los modelos en ciclo (misma mecánica del lab) y un panel muestra la ficha. Usa modelos propios del proyecto del usuario *Tupac Amaru II 1780* y su animación **idle**: cubre "probar otros assets animados" (Ej. 1) y "RA vinculada a su proyecto" (Ej. 2).

Estado actual de `Assets/Scenes/TupacAmaru.unity` (leído del YAML):
- [x] ImageTarget con la imagen `PortadaTupacAmaru`.
- [x] Hijos `Unidades` → `unit_comunero_a_01` (escala 0.1) y `Edificios` → `bld_deposito_01`, `bld_herreria_01`, `bld_chacra_01` (0.05), `bld_obraje_01` (todos 0.1). Todos inactivos.
- [x] Material `Assets/TupacAmaru/Materials/mat_paleta.mat` (Standard + `tex_palette_256`). Existen además `poncho.mat` y `sombrero.mat` (sin uso por ahora).
- [x] `Assets/TupacAmaru/Animations/AC_ComuneroIdle.controller` con el clip `idle`.
- [ ] **Asignar `AC_ComuneroIdle`** al Animator de `unit_comunero_a_01` (hoy no está referenciado en la escena).
- [ ] **Agregar `WikiAR` al ImageTarget** (aún no está) y llenar: Categorias = [Unidades, Edificios]; Datos Wiki = `TupacAmaru/Wiki/wiki_tupac_amaru.json`; Material Paleta = `mat_paleta`; Texto Titulo, Texto Descripcion, Panel Leyenda (ver abajo). Confirmar que el ImageTarget **ya no** tiene `MultiTargetVuforia`.
- [ ] **Re-cablear Previo/Siguiente**: hoy apuntan a `MultiTargetVuforia.ChangeARModel`; cambiar a `WikiAR.ChangeARModel` con -1 / 1.
- [ ] Botones nuevos **Unidades** y **Edificios** → `WikiAR.MostrarCategoria` con 0 / 1.
- [ ] Agregar `CambiarEscena` al Canvas y botón **Menú** → `CambiarEscena.Cargar` con `Menu`.
- [ ] `PanelLeyenda` (UI > Panel, anclado arriba, ~30 % de alto, semitransparente) con dos TMP: `Titulo` (~36) y `Descripcion` (~24, wrapping).
- [ ] (Opcional) En `DefaultObserverEventHandler` del ImageTarget: On Target Found → `WikiAR.MostrarLeyenda` ✔; On Target Lost → `WikiAR.MostrarLeyenda` ☐.
- [ ] Probar: la ficha cambia con cada modelo; el comunero respira en idle; los edificios no salen rosados ni grises.

Cómo funciona `WikiAR.cs` (para explicar en el informe):
- Los hijos directos del ImageTarget son categorías; los hijos de cada categoría son los modelos.
- `MostrarCategoria(c)` activa solo la categoría `c` y su primer modelo.
- `ChangeARModel(±1)` hace el mismo ciclo que el script del enunciado, dentro de la categoría.
- La leyenda se busca en `wiki_tupac_amaru.json` por el **nombre del GameObject** (por eso no se renombran los modelos). Ampliar la wiki = agregar un modelo hijo + una entrada en el JSON, sin tocar código.
- Si `materialPaleta` está asignado, lo aplica a todos los renderers de las categorías (los FBX vienen sin material porque en el juego usan URP).

Fuente de los textos del JSON: documentos de diseño del repo del juego (`03_Balance_y_Economia.md` §4.1 y §7, `07_Biblia_de_Arte.md` §6.2, `05_Biblia_de_Lore.md` §5.4). Créditos de los modelos: Amaru GameDevs (Calcina Flores, Chahua Charca), proyecto *Tupac Amaru II 1780*.

### 5.2 Escena Menu y navegación

- [ ] File > New Scene > **Basic (Built-in)** → guardar `Assets/Scenes/Menu.unity`. Main Camera normal (sin Vuforia).
- [ ] Canvas con título TMP y botones **Sistema Solar** → `CambiarEscena.Cargar("Solar")` y **Tupac Amaru II 1780** → `CambiarEscena.Cargar("TupacAmaru")`. `CambiarEscena` en el Canvas. Si el EventSystem pide, "Replace with InputSystemUIInputModule".
- [ ] En `Solar.unity`: `CambiarEscena` en el Canvas + botón **Menú** → `Cargar("Menu")`. No tocar nada más de esa escena (es la base del enunciado).
- [ ] File > Build Profiles > Scene List: **Menu (0)**, **Solar (1)**, **TupacAmaru (2)**. Hoy solo está `Solar.unity`.
- [ ] Verificación por YAML: `ProjectSettings/EditorBuildSettings.asset` con las 3 rutas en ese orden; los `m_StringArgument` de los On Click coinciden con los nombres de escena.

### 5.3 APK (pasos 40–41 del PDF)

- [ ] File > Build Profiles > Android > **Build** (o Build and Run con el celular por USB y depuración USB). Guardar en `Solar/Builds/` (ignorado por git).
- [ ] Instalar en el celular, aceptar el permiso de cámara. Apuntar a las imágenes mostradas en el monitor. Probar Menu → Solar (ciclo de planetas) y Menu → TupacAmaru (categorías, ciclo, leyenda).
- Problemas típicos: build falla por SDK/NDK/JDK faltantes o Vulkan; pantalla negra por permiso de cámara denegado; marca de agua de Vuforia por la licencia Basic (normal).

### 5.4 Informe (Fase 6)

Guardar capturas en `Informe/Capturas/CAPTURA_01.png …` (las toma el usuario). Lista sugerida:
1. Build Profiles con Android activo; Player Settings (Graphics API sin Vulkan, Min API 26).
2. Configuración de Vuforia (**key tapada**) con ARCore desactivado.
3. Hierarchy de Solar con ImageTarget y los 9 planetas.
4. Inspector del ImageTarget: Image Target Behaviour con SolarSystem + `MultiTargetVuforia` con Start Model = Earth.
5. On Click de ButtonPrevio (-1) y ButtonSiguiente (1).
6. Play con webcam mostrando un planeta sobre la imagen (y otro tras Siguiente).
7. Escena Menu. 8. Hierarchy de TupacAmaru. 9. Inspector de `WikiAR`. 10. Play con el comunero en idle y la ficha; un edificio.
11. App en el celular (Solar y TupacAmaru).

Secciones del informe:
1. Datos (curso, docentes José Alfredo Sulla Torres y Roxana Limache Calatayud, alumno, fecha).
2. Objetivos.
3. Marco conceptual: realidad aumentada; Vuforia (Image Targets, ARCamera, licencia Basic); alternativas (ARCore, ARKit, AR Foundation, Wikitude).
4. Desarrollo paso a paso con `[CAPTURA n]` (fases 1–5), incluida la desviación API 26.
5. Explicación de `MultiTargetVuforia` (childCount, GetSiblingIndex, ciclo con índices negativos/overflow).
6. Ejercicios (sección III del PDF):
   - Ej. 1 *Pruebe otros assets animados*: comunero con animación idle (Humanoid, Animator Controller) y edificios del proyecto.
   - Ej. 2 *RA vinculada a su proyecto*: Wiki AR de *Tupac Amaru II 1780* (escena TupacAmaru, `WikiAR.cs`, JSON ampliable, uso educativo con fichas impresas para escolares).
   - Ej. 3 *Informe al aula virtual*: este documento.
7. Cuestionario (sección IV del PDF): ¿Qué es realidad aumentada? · ¿Cómo se puede integrar la RA a las apps de videojuegos?
8. Observaciones y limitaciones: luz, distancia, ángulo, reflejos de pantallas, calidad/contraste del target (la portada vertical tiene mucho detalle), cámara virtual que daba pantalla negra, renderers apagados hasta detectar, marca de agua Basic, rendimiento en el celular, materiales URP vs Built-In.
9. Conclusiones.
10. Referencias (sección V del PDF): Wijesooriya, I. (2023). *Mastering Augmented Reality Development with Unity*. BPB Publications. · https://www.youtube.com/watch?v=IjNUBcEDwk0 · documentación de Vuforia Engine.

Criterios de evaluación del PDF: configurar Unity 6/Vuforia/Android; implementar y validar el Image Target; registrar pruebas y sustentar lo observado; documentar con orden, evidencias y uso responsable de assets.

---

## 6. Cómo verificar sin abrir Unity (para el agente)

- Escenas: parsear el YAML de `Assets/Scenes/*.unity` (GameObjects `--- !u!1`, prefabs `--- !u!1001` con `m_IsActive`/`m_LocalPosition`, MonoBehaviours `--- !u!114`, On Click en `m_OnClick.m_PersistentCalls`).
- Errores de compilación y tracking: `Solar/Logs/Editor.log` (`error CS`, `Exception`, `Target status`).
- Build list: `ProjectSettings/EditorBuildSettings.asset`.
- Android: `ProjectSettings/ProjectSettings.asset` (`AndroidMinSdkVersion`, `m_BuildTargetGraphicsAPIs`).
- Key: comprobar que `VuforiaConfiguration.asset` tenga `vuforiaLicenseKey` no vacío **sin imprimir el valor**.
