using System;
using UnityEngine;
using UnityEngine.UI;

namespace ARDiabetes
{
    /// <summary>Aviso animado de zoom en la pantalla AR: dos dedos que se abren y se cierran sobre el modelo.
    /// Sale una vez cada vez que se abre la pantalla, cuando aparece el modelo, y se va al pellizcar
    /// o después de unas pasadas.</summary>
    class PinchHint : MonoBehaviour
    {
        public Func<bool> ModeloVisible;
        public RectTransform DedoA, DedoB;
        public CanvasGroup Grupo;

        const float Ciclo = 1.4f, Vueltas = 3f, Fundido = .3f;
        const float Cerca = 60f, Lejos = 165f; // separación de cada dedo al centro (unidades del canvas)
        float t = -1f;
        bool hecho;

        void OnEnable() { hecho = false; t = -1f; Mostrar(0f); }

        /// <summary>El usuario ya pellizcó: no hace falta seguir mostrándolo.</summary>
        public void Usado() { if (t >= 0f && !hecho) t = Mathf.Max(t, Ciclo * Vueltas); else hecho = true; }

        void Update()
        {
            if (hecho) return;
            if (t < 0f)
            {
                if (ModeloVisible == null || !ModeloVisible()) return;
                t = 0f;
            }
            t += Time.unscaledDeltaTime;
            float total = Ciclo * Vueltas;
            if (t >= total + Fundido) { hecho = true; Mostrar(0f); return; }

            float alfa = Mathf.Min(Mathf.Clamp01(t / Fundido), 1f - Mathf.Clamp01((t - total) / Fundido));
            // Abre y cierra con pausa en los extremos (coseno suavizado).
            float k = .5f - .5f * Mathf.Cos(Mathf.Min(t, total) / Ciclo * Mathf.PI * 2f);
            k = k * k * (3f - 2f * k);
            float sep = Mathf.Lerp(Cerca, Lejos, k);
            DedoA.anchoredPosition = new Vector2(-sep, -sep) * .7f;
            DedoB.anchoredPosition = new Vector2(sep, sep) * .7f;
            Mostrar(alfa);
        }

        void Mostrar(float alfa)
        {
            if (Grupo == null) return;
            Grupo.alpha = alfa;
            Grupo.gameObject.SetActive(alfa > 0f || (!hecho && t >= 0f));
        }
    }
}
