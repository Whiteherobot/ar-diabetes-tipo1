using UnityEngine;

namespace ARDiabetes
{
    /// <summary>Contenido de un libro (Fisiológico/Nutricional/Clínico): temas, modelo 3D y marcadores.</summary>
    public class BookDef
    {
        public string Title;
        public Color Accent;
        public Sprite HeroIcon;
        public GameObject Model;
        public GameObject[] TopicModel;   // opcional: modelo propio por tema; si falta, se usa Model
        public Texture2D[] TopicPaleta;   // paleta de color del modelo de cada tema (null = teñir con ModelTint)
        public Color ModelTint;

        bool TieneTema(int topic) =>
            TopicModel != null && topic >= 0 && topic < TopicModel.Length && TopicModel[topic] != null;

        public GameObject ModelFor(int topic) => TieneTema(topic) ? TopicModel[topic] : Model;

        public Texture2D PaletaFor(int topic) =>
            TieneTema(topic) && TopicPaleta != null && topic < TopicPaleta.Length ? TopicPaleta[topic] : null;
        public string[] TopicTitle;
        public string[] TopicSub;
        public Sprite[] TopicIcon;
        public Texture2D[] Markers;
        public Texture2D[] MarkersExtra;      // opcional: 2.º marcador por tema (Image Targets del cliente); ambos sirven
        public Sprite[] TopicIlustracion;     // opcional: ilustración del bloque DESCUBRE de cada tema
        public string[] TopicDescubre;        // opcional: texto del cliente que se suma a la descripción en el detalle
        public string[] TopicInfoAR;          // opcional: texto del botón Información en la pantalla AR (si no, la descripción)

        public string InfoAR(int topic) =>
            TopicInfoAR != null && topic >= 0 && topic < TopicInfoAR.Length && !string.IsNullOrEmpty(TopicInfoAR[topic]) ? TopicInfoAR[topic] : Desc(topic);

        public Texture2D MarkerExtraFor(int topic) =>
            MarkersExtra != null && topic >= 0 && topic < MarkersExtra.Length ? MarkersExtra[topic] : null;
        public Sprite IlustracionFor(int topic) =>
            TopicIlustracion != null && topic >= 0 && topic < TopicIlustracion.Length ? TopicIlustracion[topic] : null;

        /// <summary>Texto del detalle: la descripción del tema y, si hay, el texto del cliente.</summary>
        public string DescDetalle(int topic)
        {
            string extra = TopicDescubre != null && topic < TopicDescubre.Length ? TopicDescubre[topic] : null;
            return string.IsNullOrEmpty(extra) ? Desc(topic) : Desc(topic) + "\n\n" + extra;
        }
        public AudioClip[] Narration;

        // Misma info en 3 niveles de lenguaje. La app usa por ahora un solo nivel (DescPre, 10-12 años);
        // DescKids y DescTeens se conservan por si se retoman.
        public string[] DescKids;
        public string[] DescPre;
        public string[] DescTeens;

        public string Desc(int topic) => DescPre[topic];

        // Juegos y Retos del libro.
        public GameItem[] Quiz;

        /// <summary>Deja solo los temas indicados, en ese orden (índices de los temas originales):
        /// reordena todo lo que va por tema (textos, íconos, modelos, marcadores, audio).</summary>
        public void SoloTemas(params int[] orden)
        {
            T[] P<T>(T[] a) => a == null ? null : System.Array.ConvertAll(orden, i => i < a.Length ? a[i] : default);
            TopicTitle = P(TopicTitle); TopicSub = P(TopicSub); TopicIcon = P(TopicIcon);
            TopicModel = P(TopicModel); TopicPaleta = P(TopicPaleta);
            Markers = P(Markers); MarkersExtra = P(MarkersExtra);
            TopicIlustracion = P(TopicIlustracion); TopicDescubre = P(TopicDescubre); TopicInfoAR = P(TopicInfoAR);
            Narration = P(Narration);
            DescKids = P(DescKids); DescPre = P(DescPre); DescTeens = P(DescTeens);
        }
    }

    /// <summary>Una pregunta de "Juegos y Retos". El tipo se deduce del texto: "Relaciona" muestra
    /// parejas ("A — B"), y "______" es una frase por completar.</summary>
    // Opciones: elegir una respuesta. Las otras tres llevan en Options/Imagenes los elementos en su
    // orden correcto (Parejas: de a dos, 0-1, 2-3, 4-5) y se juegan en AppBootstrap.Actividades.
    public enum TipoJuego { Opciones, Arrastrar, Parejas, Ordenar }

    public class GameItem
    {
        public string Q;
        public string[] Options;
        public int Correct;
        public string Mision, MisionTema; // opcional: «Misión 1» y «Monitoreo de glucosa» cuando el libro tiene varias misiones
        public int NumEnMision, TotalMision; // posición dentro de su misión (1..n) para el contador
        public TipoJuego Tipo;       // Opciones (por defecto) o una de las actividades del Fisiológico (8 dic)
        public string Coach, Solucion; // opcional: texto del entrenador y explicación cuando se falla
        public Sprite ImagenDorso;   // Parejas: reverso de las tarjetas
        public Sprite[] Imagenes;    // opcional: una imagen por opción (juegos del Nutricional); van en grilla de 2×2
        public Sprite ImagenPregunta; // opcional: ilustración dentro de la tarjeta de la pregunta
        public bool EsImagen => Imagenes != null && Imagenes.Length > 0;
        public bool EsRelacion => Q.Contains("Relaciona");
        public bool EsFrase => Q.Contains("______");
    }
}
