# Lab 09 – Realidad Aumentada con Vuforia

App Android de **realidad aumentada** hecha en **Unity 6** con **Vuforia Engine** para el curso *Desarrollo de Software para Juegos* (UNSA, 2026B).

Al apuntar la cámara del celular a una imagen, aparecen modelos 3D sobre ella y se pueden recorrer con botones.

## Contenido de la app

La app abre en un **menú** con dos experiencias:

### 1. Sistema Solar
La práctica del laboratorio. Al apuntar a la imagen **SolarSystem** aparece un planeta sobre ella. Los botones **Previo** y **Siguiente** recorren en ciclo los nueve planetas, del Sol a Neptuno.

### 2. Tupac Amaru II 1780 – Wiki AR
Extensión que integra la RA al videojuego propio *Tupac Amaru II 1780*. Al apuntar a la **portada del juego** aparece un modelo del juego:
- **Unidades / Edificios** cambian de categoría.
- **Previo / Siguiente** recorren los modelos de la categoría.
- Un panel muestra la **ficha** de cada modelo: estadísticas, producción e historia.

Incluye los líderes **Túpac Amaru II**, **Micaela Bastidas** y **Tomasa Tito Condemayta**, el **Comunero** con animación *idle* y cuatro edificios: Chacra, Depósito, Herrería y Obraje. Las fichas se leen de un JSON, así que se pueden agregar modelos sin tocar código.

## Instalar en el celular

**Requisitos:** celular Android **10 o superior** con cámara.

1. Desde el celular, entra a **[Releases](https://github.com/Luis-Ayben-Chahua-Charca/Lab09_AR/releases)** y descarga el archivo `.apk` de la última versión.
2. Ábrelo desde las notificaciones o desde la app **Archivos > Descargas**.
3. Si Android lo bloquea, toca **Configuración** y activa **Permitir de esta fuente** para el navegador o el gestor de archivos. Luego vuelve y toca **Instalar**.
   - Si Google Play Protect muestra un aviso, elige **Instalar de todas formas**: la app no está publicada en Play Store, por eso no la reconoce.
4. Abre **Solar** y **acepta el permiso de cámara**. Si lo rechazaste, la pantalla queda negra: actívalo en Ajustes > Apps > Solar > Permisos > Cámara.

### Imágenes para probar

Muestra la imagen en otra pantalla o imprímela:

| Experiencia | Imagen |
|---|---|
| Sistema Solar | [`SolarSystem.jpg`](Solar/Assets/Solar%20System/ImageTargets/SolarSystem.jpg) |
| Tupac Amaru II 1780 | [`PortadaTupacAmaru.jpg`](Solar/Assets/TupacAmaru/ImageTargets/PortadaTupacAmaru.jpg) |

**Consejos para que la detecte:**
- Usa buena luz y evita reflejos; si la muestras en un monitor, sube el brillo.
- Pon el celular a 20–40 cm, de frente, con la imagen ocupando gran parte del encuadre.
- Si el modelo desaparece, es que se perdió la imagen: vuelve a apuntar.

La marca de agua de Vuforia es normal: la app usa la licencia gratuita (Basic).

## Compilar desde el código

1. Instala **Unity 6000.6.2f1** con **Android Build Support** (OpenJDK, Android SDK y NDK).
2. Clona el repositorio y abre la carpeta `Solar/` en Unity Hub.
3. Descarga **Vuforia Engine 11.4.4** de [developer.vuforia.com](https://developer.vuforia.com/downloads/sdk) e impórtalo con *Assets > Import Package > Custom Package*.
   - El SDK no está en el repositorio porque pesa 138 MB y no es redistribuible.
   - Si Unity no encuentra `com.ptc.vuforia.engine`, copia el `.tgz` de `Assets/Editor/Migration/` a `Solar/Packages/` y reabre el proyecto.
4. Genera una **licencia Basic** en el portal de Vuforia. En la escena, selecciona **ARCamera > Open Vuforia Engine configuration** y pega la key. La configuración con la key no se versiona.
5. Ve a *File > Build Profiles > Android* y pulsa **Build**.
   - La API mínima es **29**, porque Vuforia 11.4 la exige.
   - Graphics API: solo **OpenGLES3**.

## Estructura

```
Solar/                      Proyecto Unity (Built-In Render Pipeline, Android)
└── Assets/
    ├── Scenes/             Menu, Solar, TupacAmaru
    ├── Scripts/
    │   ├── MultiTargetVuforia.cs   Ciclo de modelos del laboratorio
    │   ├── WikiAR.cs               Wiki por categorías con fichas en JSON
    │   └── CambiarEscena.cs        Navegación entre escenas
    ├── Solar System/       Planetas e imagen del docente
    └── TupacAmaru/         Modelos, animación, material, portada y wiki JSON
```

## Créditos

- Alumno: Luis Ayben Chahua Charca.
- Docentes: José Alfredo Sulla Torres y Roxana Limache Calatayud – DSJ, UNSA.
- Paquete *SolarSystem* proporcionado por el curso.
- Modelos y animación de *Tupac Amaru II 1780* por Amaru GameDevs.
- [Vuforia Engine](https://developer.vuforia.com/) de PTC.
