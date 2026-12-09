using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace ARDiabetes
{
    /// <summary>
    /// Todas las pantallas de la app, construidas por código con anclaje por fracciones
    /// (responsivo portrait/landscape). 1) INICIO 2) BIENVENIDA (carrusel) 3) PERFIL 4) MENÚ
    /// 5A/5B/5C) Temas → Detalle → Experiencia AR de cada libro. 5D) Escaneo genérico (cualquier página).
    ///
    /// Repartida en varios archivos parciales por responsabilidad (ver también
    /// AppBootstrap.BookContent/.UICore/.Screens.*/.AR/.Juegos/.Refs.cs) — este archivo solo
    /// tiene los campos y el ciclo de vida (Start/Update/BuildAll).
    /// </summary>
    public partial class AppBootstrap : MonoBehaviour
    {
        public int[] vistas;
        public static bool PreviewVertical;
        public static int destino = -1;
        public static readonly string[] EscenasPorPanel =
        {
            "01_Inicio", "01_Inicio", "01_Inicio", "02_Menu",
            "03_Libros", "03_Libros", "03_Libros", "03_Libros", "03_Libros", "03_Libros",
            "03_Libros", "03_Libros", "03_Libros", "03_Libros", "05_Progreso",
            "06_Configuracion", "06_Configuracion", "04_Juegos", "04_Juegos", "04_Juegos",
            "04_Juegos", "05_Progreso", "05_Progreso", "02_Menu"
        };
        static readonly string[] NombresPanel =
        {
            "Inicio", "Bienvenida", "Perfil", "Menu", "Fisiologico_Temas", "Fisiologico_Detalle",
            "Fisiologico_AR", "Nutricional_Temas", "Nutricional_Detalle", "Nutricional_AR",
            "Clinico_Temas", "Clinico_Detalle", "Clinico_AR", "Escaneo_Generico", "Progreso",
            "Configuracion", "Ayuda", "Juegos", "Quiz_Fisiologico", "Quiz_Nutricional",
            "Quiz_Clinico", "Insignias", "Coleccion", "Mundos"
        };
        [Header("Sprites (asignados por ProjectSetup)")]
        public Sprite spLogo;
        public Sprite spWelcome, spPancreasPersonaje, figKit, figCamera, figCheck, figX;
        public Sprite[] figTemas; // íconos de los 12 temas, en orden de libro
        public Sprite spIconFisio, spIconNutri, spIconClinico, spIconScan, spIconJuegos, spIconProgreso;
        public Sprite spStar;
        public Sprite robotCoral, robotVerde, robotAzul, robotMorado, robotNaranja, robotRosa;
        [Header("Ilustraciones del cliente (Imagenes/Diseño/Recursos)")]
        public Sprite[] bustos; // verde, azul, coral: mismo orden que Personajes
        public Sprite[] cabezas; // solo la cabeza de cada robot, mismo orden que Personajes
        public Sprite recFondoInicio, recComenzar, recSiguiente, recOmitir;
        public Sprite[] recBienvenida;
        public Sprite recExplorar, recExploraAhora, recIntroMundos, recEscanear, recJuegos;
        public Sprite[] recMundos;  // fisiológico, nutricional, clínico
        public Sprite[] recFlechas; // coral, verde, azul, naranja, rosa
        public Sprite figScan, figGame, figChevron, figStar, figBack, figBook, figPlay;
        public Sprite figInfo, figWarning, figSpeaker, figPause, figStop;
        public Sprite figHome, figChart, figSettings, figHelp;
        public Sprite spPancreas;
        public GameObject pancreasModel, platoModel, glucoModel;
        public GameObject[] nutriModelos; // un modelo animado por tema del libro Nutricional
        public Texture2D[] nutriPaletas;  // paleta de color de cada uno (mismo orden)
        public GameObject[] fisioModelos; // libro Fisiológico: modelo animado por tema (null = páncreas)
        public Sprite[] fisioIlustraciones; // ilustración DESCUBRE por tema (null = la de siempre)
        public Sprite[] nutriIlustraciones; // ilustración del detalle de los 3 temas del Nutricional (24 nov)
        public Texture2D[] markersFisioExtra; // Image Targets del cliente, sumados a los marcadores impresos
        public GameObject[] clinModelos;      // libro Clínico: modelo animado por tema (null = glucómetro)
        public Texture2D[] markersClinicoExtra, markersNutriExtra; // Image Targets del cliente de esos libros
        public AudioClip[] fisioNarracion;    // narraciones nuevas del libro Fisiológico (por tema original)
        public AudioClip[] clinNarracion;     // narraciones del cliente del libro Clínico (null = la de siempre)
        public AudioClip[] nutriNarracion;    // narraciones del texto del cliente de los 3 temas del Nutricional
        public Material materialTransparente; // Standard Fade, para piezas semitransparentes de los modelos
        public TMP_FontAsset font;

        [Header("Iconos UI")]
        public Sprite icInfo, icAudio, icRotate, icClose, icCamera, icChart, icQuestion, icDrop, icGear, icHome, icBook, icPancreas, icProfile;
        public Sprite icPlate, icBread, icApple, icClock, icSyringe, icAlert, icCalendar;
        [Header("Audio narración (12: 4 por libro)")]
        public AudioClip[] narracion;
        public AudioClip[] vocesQuiz; // nombre de archivo = md5 del texto hablado
        public AudioClip[] ayudaClips; // 0 bienvenida, 1-4 preguntas, 5 consejos
        AudioSource audioSrc;
        [Header("Música de fondo")]
        public AudioClip musicaFondo;
        AudioSource bgAudioSrc;
        [Header("Efectos de sonido (8 dic)")]
        public AudioClip sfxClick, sfxRobot, sfxMision, sfxEstrellas, sfxCorrecta, sfxIncorrecta;
        [Header("Juegos del libro Nutricional (8 dic)")]
        public Sprite[] juegosClin;        // minijuegos del Clínico (9 dic): ver JuegoClin en BookContent
        public Sprite[] juegosNutri;       // 20 imágenes de opción: pregunta*4 + opción, en el orden del PDF
        public Sprite juegosNutriLonchera; // ilustración de la pregunta 5
        [Header("Juegos del libro Fisiológico (8 dic)")]
        public Sprite[] juegosFisio; // mismo orden que en ProjectSetup: arrastrar (3), parejas (6 + dorso), ordenar (3)
        [Header("Marcadores AR (QR) — 4 por libro, Fisiológico/Nutricional/Clínico")]
        public Texture2D[] markersFisio, markersNutri, markersClinico;

        Canvas canvas;
        RectTransform root;
        RectTransform globalBg;
        Image flashOverlay;
        RectTransform pInicio, pBienvenida, pPerfil, pMenu, pMundos, pScanAR, pProgreso, pConfig, pAyuda, pJuegos, pInsignias, pColeccion;
        List<string> pendingStartMsgs; // avisos de bonus (p.ej. racha de 7 días) detectados antes de tener UI armada
        RectTransform photoViewer;
        RawImage photoViewerImg;
        RectTransform rewardBox;
        TMP_Text rewardText;
        Coroutine rewardCo;
        RectTransform[] bookTemas = new RectTransform[3];
        RectTransform[] bookDetalle = new RectTransform[3];
        RectTransform[] bookAR = new RectTransform[3];
        RectTransform[] bookQuiz = new RectTransform[3];
        RectTransform[] panels;
        HashSet<RectTransform> arPanels = new HashSet<RectTransform>();
        HashSet<RectTransform> detallePanels = new HashSet<RectTransform>();
        Dictionary<RectTransform, int> stubs = new Dictionary<RectTransform, int>();
        int shown;
        int previewIndex = -1;
        bool builtLandscape;
        bool captureStarted;
        static readonly HashSet<int> capturados = new HashSet<int>();
        static int quizBook, quizQ, quizScore;
        int quizEstrellasInicio;
        Dictionary<string, AudioClip> vocesPorNombre;

        TMP_Text starLabel, toast, holaText, nivelText;
        Image nivelFill;
        ScrollRect menuScroll;

        // --- Libros (5A/5B/5C) ---
        BookDef[] books;
        ModelViewer[] modelViewers = new ModelViewer[3];

        // "Actuales": se reasignan al entrar a cada pantalla de Detalle/AR (índice 0-2 = libro, 3 = escaneo genérico)
        ModelViewer modelViewer;
        ARController arController;
        RawImage arRaw;
        Image arBg;
        TMP_Text arHintText;
        Camera mainCam;
        static int currentBook, currentTopic;
        static bool streakTouched;
        bool isGenericScan;
        TMP_Text detTitle, detDesc, arTitle, arToast;
        Image detImg, detBand;
        // Texto de info del tema actual: ya no es una tarjeta 2D (ver ARController.BuildInfoPanel,
        // que la ancla en el espacio 3D junto al modelo). Se guarda solo como respaldo para el
        // toast del botón "i" cuando todavía no se escaneó ningún marcador real.
        string currentArInfoText;

        bool Land => !PreviewVertical && Screen.width > Screen.height;
        static RectTransform R(Component c) => (RectTransform)c.transform;

        Sprite[] Personajes => new[] { robotVerde, robotAzul, robotCoral };

        // Antes había 6 personajes (verde, azul, coral, morado, naranja, rosa); los 3 que se fueron
        // pasan al más parecido de los que quedan.
        static int PersonajeVigente(int i) => i == 3 ? 1 : i == 4 || i == 5 ? 2 : Mathf.Clamp(i, 0, 2);

        Sprite PersonajeElegido()
        {
            var elegido = Personajes[PersonajeVigente(AppState.Character)];
            return elegido != null ? elegido : robotVerde;
        }

        // Cabeza del robot elegido como avatar (si falta el recurso, el robot entero).
        Sprite CabezaElegida()
        {
            int i = PersonajeVigente(AppState.Character);
            var cabeza = cabezas != null && i < cabezas.Length ? cabezas[i] : null;
            return cabeza != null ? cabeza : PersonajeElegido();
        }

        void Awake()
        {
            if (!Application.isPlaying) return;
            foreach (var sceneRoot in gameObject.scene.GetRootGameObjects())
            {
                var bakedCanvas = sceneRoot.GetComponent<Canvas>();
                if (bakedCanvas != null) Destroy(bakedCanvas.gameObject);
            }
        }

        void Start()
        {
            if (font != null) UIKit.Font = font;
            if (materialTransparente != null) ModelViewer.MaterialTransparente = materialTransparente;
            audioSrc = gameObject.AddComponent<AudioSource>();
            audioSrc.playOnAwake = false;
            Sfx.Click = sfxClick; Sfx.Robot = sfxRobot; Sfx.Mision = sfxMision;
            Sfx.Estrellas = sfxEstrellas; Sfx.Correcta = sfxCorrecta; Sfx.Incorrecta = sfxIncorrecta;
            // Cama musical de fondo, separada de audioSrc (narración) para que pausar/reanudar una
            // no afecte a la otra. Un solo AudioSource para toda la app (no por pantalla): arranca
            // una vez y sigue sonando en loop mientras se navega, igual que en cualquier app similar.
            var music = GameObject.Find("ARDiabetes Background Music");
            if (music == null)
            {
                music = new GameObject("ARDiabetes Background Music");
                DontDestroyOnLoad(music);
                bgAudioSrc = music.AddComponent<AudioSource>();
                bgAudioSrc.playOnAwake = false;
                bgAudioSrc.loop = true;
                bgAudioSrc.volume = 0.35f;
                bgAudioSrc.spatialBlend = 0f;
            }
            else bgAudioSrc = music.GetComponent<AudioSource>();
            if (musicaFondo != null)
            {
                bgAudioSrc.clip = musicaFondo;
                if (!AppState.Muted && !bgAudioSrc.isPlaying) bgAudioSrc.Play();
            }
            mainCam = Camera.main;
            // Se guarda para recién mostrar el toast cuando exista UI (ver InitialBuild): acá el
            // Canvas todavía no se construyó, así que ShowReward no tendría dónde pintarlo.
            if (!streakTouched)
            {
                streakTouched = true;
                pendingStartMsgs = AppState.TouchDailyStreak();
            }
            BuildBooks();

            bool includesAr = IncludesAny(4, 13);
            if (includesAr)
                for (int b = 0; b < 3; b++)
                    if (books[b].Model != null) modelViewers[b] = ModelViewer.Create(books[b].Model, books[b].ModelTint, b);

            // Un único rig de AR (ARSession/cámara) para toda la app: crear uno por libro causaba que
            // ARCore devolviera "camera was passed NULL" al tener varias sesiones nativas compitiendo
            // (AR Foundation solo soporta un ARSession activo por proceso). Se registran los marcadores
            // de los 3 libros de una vez; SetScope() restringe cuáles puede detectar cada pantalla.
            var scanEntries = new List<MarkerEntry>();
            for (int b = 0; b < 3; b++)
            {
                if (books[b].Markers == null) continue;
                for (int i = 0; i < books[b].Markers.Length; i++)
                {
                    string title = i < books[b].TopicTitle.Length ? books[b].TopicTitle[i] : books[b].Title;
                    // El marcador impreso y, si hay, el Image Target del cliente abren el mismo tema.
                    foreach (var m in new[] { books[b].Markers[i], books[b].MarkerExtraFor(i) })
                    {
                        if (m == null) continue;
                        scanEntries.Add(new MarkerEntry { Marker = m, Model = books[b].ModelFor(i), Paleta = books[b].PaletaFor(i), Tint = books[b].ModelTint, Title = title, Book = b, Topic = i });
                    }
                }
            }
            if (includesAr && !EnDemo) // en la demo de escritorio se usa el visor 3D
            {
                arController = ARController.CreateMulti(scanEntries.ToArray());
                if (arController != null)
                {
                    arController.OnState = ARStateChanged;
                    arController.OnMarkerTitle = t => { if (arTitle != null) arTitle.text = t; };
                    arController.OnMarkerSeen = (b, t) =>
                    {
                        var msgs = AppState.MarkMarkerScanned(b, t);
                        if (msgs.Count > 0) ShowReward(string.Join("\n", msgs));
                    };
                }
            }
            // El texto de info ahora vive anclado en el espacio 3D junto al modelo (no como
            // tarjeta 2D encima de la pantalla) — ARController lo arma solo, pidiendo acá el
            // texto real (se resuelve en el momento, no se
            // precalcula una vez).
            if (arController != null) arController.GetInfoText = (b, t) => books[b].InfoAR(t);

            StartCoroutine(InitialBuild());
        }

        // En un arranque en frío en Android, Screen.width/height a veces reportan un valor
        // transitorio (de la orientación "por defecto") durante los primeros frames, antes de
        // asentarse en el tamaño real de la ventana. Construir de inmediato con ese valor deja
        // toda la UI armada con las fracciones de la orientación equivocada — se ve "desplazada"
        // hasta el próximo cambio real de orientación (que dispara un BuildAll correcto en
        // Update). Se espera a que el tamaño quede igual en 2 frames seguidos antes de construir.
        IEnumerator InitialBuild()
        {
            int w = Screen.width, h = Screen.height;
            for (int i = 0; i < 10; i++)
            {
                yield return null;
                if (Screen.width == w && Screen.height == h) break;
                w = Screen.width; h = Screen.height;
            }
            BuildAll();
            if (pendingStartMsgs != null && pendingStartMsgs.Count > 0)
                ShowReward(string.Join("\n", pendingStartMsgs));
            IniciarDemoSiCorresponde();
            if (Environment.GetEnvironmentVariable("ARCAP") == "1" && !captureStarted)
            {
                captureStarted = true;
                StartCoroutine(AutoCapture());
            }
        }

        void Update()
        {
            // No reconstruir la UI mientras se está en una Experiencia AR: un giro/tilt de la mano
            // dispara un cambio Land/Portrait que recreaba el Canvas (incluido el fondo global,
            // que vuelve a quedar visible/opaco) tapando el feed real de la cámara a mitad de sesión.
            bool onAr = panels != null && shown >= 0 && shown < panels.Length && arPanels.Contains(panels[shown]);
            if (canvas != null && Land != builtLandscape && !onAr) BuildAll();
            ActualizarMusica(onAr);
        }

        // Pedido del cliente (9 dic): en la Experiencia AR la música se pausa (y retoma donde iba
        // al salir), y mientras suena una voz (explicación, ayuda, quiz) baja casi a cero para que
        // la narración se escuche clara.
        const float VolMusica = 0.35f, VolMusicaConVoz = 0.06f;
        void ActualizarMusica(bool onAr)
        {
            if (bgAudioSrc == null || bgAudioSrc.clip == null) return;
            if (onAr || AppState.Muted)
            {
                if (bgAudioSrc.isPlaying) bgAudioSrc.Pause();
                return;
            }
            if (!bgAudioSrc.isPlaying)
            {
                if (bgAudioSrc.time > 0f) bgAudioSrc.UnPause(); else bgAudioSrc.Play();
            }
            float meta = audioSrc != null && audioSrc.isPlaying ? VolMusicaConVoz : VolMusica;
            bgAudioSrc.volume = Mathf.MoveTowards(bgAudioSrc.volume, meta, Time.unscaledDeltaTime * 1.5f);
        }

        void BuildAll()
        {
            UIKit.TextScale = AppState.FontScale;
            if (canvas != null) Destroy(canvas.gameObject);
            builtLandscape = Land;
            arPanels.Clear(); detallePanels.Clear();
            BuildCanvas();
            stubs.Clear();
            pInicio = Pantalla(0, BuildInicio);
            pBienvenida = Pantalla(1, BuildBienvenida);
            pPerfil = Pantalla(2, BuildPerfil);
            pMenu = Pantalla(3, BuildMenu);
            for (int b = 0; b < 3; b++)
            {
                int bi = b;
                bookTemas[b] = Pantalla(4 + b * 3, () => BuildLibroTemas(bi));
                bookDetalle[b] = Pantalla(5 + b * 3, () => BuildLibroDetalle(bi));
                bookAR[b] = Pantalla(6 + b * 3, () => BuildLibroAR(bi));
                if (!IsStub(bookDetalle[b])) detallePanels.Add(bookDetalle[b]);
                if (!IsStub(bookAR[b])) arPanels.Add(bookAR[b]);
            }
            pScanAR = Pantalla(13, BuildScanAR);
            if (!IsStub(pScanAR)) arPanels.Add(pScanAR);
            pProgreso = Pantalla(14, BuildProgreso);
            pConfig = Pantalla(15, BuildConfig);
            pAyuda = Pantalla(16, BuildAyuda);
            pJuegos = Pantalla(17, BuildJuegos);
            for (int b = 0; b < 3; b++)
            {
                int bi = b;
                bookQuiz[b] = Pantalla(18 + b, () => BuildQuiz(bi));
            }
            pInsignias = Pantalla(21, BuildInsignias);
            pColeccion = Pantalla(22, BuildColeccion);
            pMundos = Pantalla(23, BuildMundos);
            panels = new RectTransform[] { pInicio, pBienvenida, pPerfil, pMenu,
                bookTemas[0], bookDetalle[0], bookAR[0],
                bookTemas[1], bookDetalle[1], bookAR[1],
                bookTemas[2], bookDetalle[2], bookAR[2],
                pScanAR, pProgreso, pConfig, pAyuda,
                pJuegos, bookQuiz[0], bookQuiz[1], bookQuiz[2], pInsignias, pColeccion, pMundos };
            for (int i = 0; i < panels.Length; i++)
                if (panels[i] != null) panels[i].name = NombresPanel[i];
            int target = previewIndex >= 0 ? previewIndex :
                destino >= 0 ? destino : (Incluye(shown) ? shown : FirstVista());
            previewIndex = -1;
            destino = -1;
            ShowOnly(panels[Mathf.Clamp(target, 0, panels.Length - 1)], false);
        }

        RectTransform Pantalla(int indice, Func<RectTransform> build)
        {
            if (Incluye(indice)) return build();
            var stub = UIKit.Node("Stub_" + indice.ToString("00") + "_" + EscenasPorPanel[indice], root);
            stub.gameObject.SetActive(false);
            stubs[stub] = indice;
            return stub;
        }

        bool IsStub(RectTransform panel) => panel != null && stubs.ContainsKey(panel);
        bool Incluye(int indice) => vistas == null || vistas.Length == 0 || Array.IndexOf(vistas, indice) >= 0;
        int FirstVista() => vistas != null && vistas.Length > 0 ? vistas[0] : 0;
        bool IncludesAny(int first, int last)
        {
            if (vistas == null || vistas.Length == 0) return true;
            foreach (var i in vistas) if (i >= first && i <= last) return true;
            return false;
        }

        // ---- Preview en el editor (ver las vistas sin darle Play) ----
        public void EditorPreview(int index)
        {
            EditorClearPreview();
            if (font != null) UIKit.Font = font;
            if (books == null) BuildBooks(); // en modo edición Start() no corre
            currentBook = 0; currentTopic = 1;
            previewIndex = Mathf.Max(0, index);
            BuildAll();
        }

        public void EditorClearPreview()
        {
            canvas = null;
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (var go in scene.GetRootGameObjects())
                if (go != null && go.GetComponent<Canvas>() != null)
                    DestroyImmediate(go);
        }
    }
}
