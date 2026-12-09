using UnityEngine;

namespace ARDiabetes
{
    /// <summary>
    /// Efectos de sonido del cliente (8 dic). Un solo AudioSource, aparte de la música y de la
    /// narración: cada efecto corta al anterior, así el click de un botón no se encima con el
    /// sonido propio de esa acción (elegir robot, responder). Respeta el silencio de Configuración.
    /// </summary>
    public static class Sfx
    {
        public static AudioClip Click, Robot, Mision, Estrellas, Correcta, Incorrecta;
        static AudioSource src;

        public static void Play(AudioClip clip)
        {
            if (clip == null || AppState.Muted) return;
            if (src == null)
            {
                var go = new GameObject("ARDiabetes Sfx");
                Object.DontDestroyOnLoad(go);
                src = go.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.spatialBlend = 0f;
            }
            src.Stop();
            src.clip = clip;
            src.Play();
        }

        public static void PlayClick() => Play(Click);
    }
}
