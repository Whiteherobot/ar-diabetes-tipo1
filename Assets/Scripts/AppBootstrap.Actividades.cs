using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace ARDiabetes
{
    // Juegos del libro Fisiológico (Recursos Preguntas.zip, 8 dic): arrastrar al recorrido,
    // encontrar parejas y ordenar la secuencia. Cada uno se arma en QuizRefs.Actividad, debajo de la
    // tarjeta de la pregunta, y al resolverse usa la misma retroalimentación del quiz.
    public partial class AppBootstrap
    {
        static readonly Color BordeNeutro = UIKit.Hex("D5E0E9"), CasillaFondo = UIKit.Hex("F3F7FB");

        bool Acerto(QuizRefs r, GameItem q) =>
            q.Tipo == TipoJuego.Opciones ? r.Elegida >= 0 && r.Orden[r.Elegida] == q.Correct : r.ActividadBien;

        // Puntaje, estrellas y sonido de una respuesta (opción elegida o actividad resuelta).
        void RegistrarRespuesta(QuizRefs r, bool bien)
        {
            Sfx.Play(bien ? Sfx.Correcta : Sfx.Incorrecta);
            if (!bien) return;
            quizScore++;
            var msgs = AppState.MarkQuizCorrect(quizBook, quizQ);
            // La primera línea (+5 estrellas) ya la cuenta la tarjeta; solo se avisa lo extra.
            if (msgs.Count > 1) ShowReward(string.Join("\n", msgs.GetRange(1, msgs.Count - 1)));
        }

        void ResolverActividad(QuizRefs r, bool bien)
        {
            if (r.Elegida >= 0) return;
            r.Elegida = 0;
            r.ActividadBien = bien;
            RegistrarRespuesta(r, bien);
            AcomodarQuiz(r);
            if (isActiveAndEnabled) StartCoroutine(BajarAlFinal(r));
        }

        void ConstruirActividad(QuizRefs r, GameItem q)
        {
            if (r.Actividad != null) DestroyImmediate(r.Actividad.gameObject);
            r.Actividad = null; r.ActividadAlto = 0f; r.ActividadBien = false;
            if (q.Tipo == TipoJuego.Opciones) return;
            float cardW = r.Content.sizeDelta.x - 40f * 2.77f;
            r.Actividad = UIKit.Node("Actividad", r.Pregunta);
            UIKit.Top(r.Actividad, 0, 0, cardW, 10f);
            switch (q.Tipo)
            {
                case TipoJuego.Arrastrar: r.ActividadAlto = ArmarArrastrar(r, q, cardW); break;
                case TipoJuego.Parejas: r.ActividadAlto = ArmarParejas(r, q, cardW); break;
                case TipoJuego.Ordenar: r.ActividadAlto = ArmarOrdenar(r, q, cardW); break;
            }
        }

        static int[] Mezcla(int n)
        {
            var orden = new int[n];
            for (int i = 0; i < n; i++) orden[i] = i;
            // Se repite hasta que no quede ya resuelto (con 3 elementos pasa 1 de cada 6 veces).
            for (int intento = 0; intento < 10; intento++)
            {
                for (int i = n - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (orden[i], orden[j]) = (orden[j], orden[i]); }
                bool resuelto = true;
                for (int i = 0; i < n; i++) if (orden[i] != i) resuelto = false;
                if (!resuelto) break;
            }
            return orden;
        }

        // Caja con borde (como las opciones del quiz): devuelve el borde; el interior queda dentro.
        Image CajaConBorde(Transform parent, string nombre, int radio, out Image interior)
        {
            const float S = 2.77f;
            var borde = UIKit.Box(parent, BordeNeutro, radio, nombre);
            interior = UIKit.Box(borde.transform, Color.white, Mathf.Max(1, radio - 4), "Interior");
            UIKit.Stretch(interior.rectTransform, 2f * S);
            return borde;
        }

        Button BotonComprobar(Transform parent, float y, float w, Color acento, UnityEngine.Events.UnityAction click)
        {
            const float S = 2.77f;
            var b = UIKit.Button(parent, "COMPROBAR", acento, Color.white, Mathf.RoundToInt(17f * S), click, Mathf.RoundToInt(17f * S));
            UIKit.TopLeft(R(b), 0, y, w, 56f * S);
            return b;
        }

        static void Habilitar(Button b, bool si)
        {
            b.interactable = si;
            var cg = b.GetComponent<CanvasGroup>();
            if (cg == null) cg = b.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = si ? 1f : .45f;
        }

        // ---------- 1. Arrastra las imágenes ----------
        float ArmarArrastrar(QuizRefs r, GameItem q, float w)
        {
            const float S = 2.77f;
            var cont = r.Actividad;
            var acento = books[quizBook].Accent;
            int n = q.Options.Length;
            float flecha = 26f * S, slotW = (w - flecha * (n - 1)) / n;
            float propor = q.Imagenes[0] != null ? q.Imagenes[0].rect.height / q.Imagenes[0].rect.width : 1.19f;
            float innerW = slotW - 20f * S, innerH = innerW * propor, slotH = 40f * S + innerH + 12f * S;

            var casillas = new Image[n];
            var rects = new Rect[n]; // interior de cada casilla, en coordenadas del contenedor
            for (int j = 0; j < n; j++)
            {
                float x = j * (slotW + flecha);
                var borde = CajaConBorde(cont, "Casilla" + (j + 1), Mathf.RoundToInt(18f * S), out _);
                UIKit.TopLeft(borde.rectTransform, x, 0, slotW, slotH);
                casillas[j] = borde;
                var num = UIKit.Img(borde.transform, UIKit.Circle(), "Numero"); num.color = UIKit.Hex("E6F1FF");
                UIKit.TopLeft(num.rectTransform, (slotW - 30f * S) / 2f, 8f * S, 30f * S, 30f * S);
                var numTxt = UIKit.Text(num.transform, (j + 1).ToString(), 16f * S, UIKit.Navy);
                UIKit.Stretch(numTxt.rectTransform);
                var hueco = UIKit.Box(borde.transform, CasillaFondo, Mathf.RoundToInt(10f * S), "Hueco");
                UIKit.TopLeft(hueco.rectTransform, 10f * S, 40f * S, innerW, innerH);
                rects[j] = new Rect(x + 10f * S, 40f * S, innerW, innerH);
                if (j < n - 1)
                {
                    var fl = UIKit.Img(cont, figChevron, "Flecha"); fl.color = UIKit.Hex("9AAABB"); fl.preserveAspect = true;
                    UIKit.TopLeft(fl.rectTransform, x + slotW + (flecha - 16f * S) / 2f, 40f * S + innerH / 2f - 8f * S, 16f * S, 16f * S);
                }
            }

            float gap = 12f * S, cW = (w - gap * (n - 1)) / n, cH = cW * propor, yTarjetas = slotH + 24f * S;
            var lugar = Mezcla(n);               // lugar[i]: posición de la tarjeta i en la fila de abajo
            var enCasilla = new int[n];          // enCasilla[j]: tarjeta puesta en la casilla j (-1 vacía)
            for (int j = 0; j < n; j++) enCasilla[j] = -1;
            var tarjetas = new RectTransform[n];
            var voces = new GameObject[n];
            Button comprobar = null;

            Rect Casa(int i) => new Rect(lugar[i] * (cW + gap), yTarjetas, cW, cH);
            void Poner(int i, Rect rc) { UIKit.TopLeft(tarjetas[i], rc.x, rc.y, rc.width, rc.height); }
            int CasillaDe(int i) { for (int j = 0; j < n; j++) if (enCasilla[j] == i) return j; return -1; }
            void Refrescar()
            {
                bool llenas = true;
                for (int i = 0; i < n; i++)
                {
                    int j = CasillaDe(i);
                    if (j < 0) llenas = false;
                    Poner(i, j >= 0 ? rects[j] : Casa(i));
                    voces[i].SetActive(j < 0);
                }
                Habilitar(comprobar, llenas && r.Elegida < 0);
            }
            // Si la casilla ya tenía otra tarjeta, esa pasa al lugar de la que llega (o vuelve abajo).
            void Colocar(int i, int j)
            {
                int antes = CasillaDe(i), otra = enCasilla[j];
                if (otra == i) return;
                if (antes >= 0) enCasilla[antes] = otra;
                enCasilla[j] = i;
            }

            for (int i = 0; i < n; i++)
            {
                int idx = i;
                var img = UIKit.Img(cont, q.Imagenes[i], "Tarjeta_" + q.Options[i]);
                img.preserveAspect = true; img.raycastTarget = true;
                tarjetas[i] = img.rectTransform;
                var arr = img.gameObject.AddComponent<Arrastrable>();
                arr.AlSoltar = e =>
                {
                    int destino = -1;
                    for (int j = 0; j < n; j++)
                        if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)casillas[j].transform, e.position, e.pressEventCamera)) destino = j;
                    if (destino >= 0) Colocar(idx, destino);
                    else { int j = CasillaDe(idx); if (j >= 0) enCasilla[j] = -1; }
                    Sfx.PlayClick();
                    Refrescar();
                };
                arr.AlTocar = () =>
                {
                    int j = CasillaDe(idx);
                    if (j >= 0) enCasilla[j] = -1;
                    else for (int k = 0; k < n; k++) if (enCasilla[k] < 0) { enCasilla[k] = idx; break; }
                    Sfx.PlayClick();
                    Refrescar();
                };
                var voz = BotonVoz(img.transform, 34f, 11f, UIKit.Hex("59738D"), () => ReproducirVoz(r, q.Options[idx]));
                voz.GetComponent<Image>().color = UIKit.Hex("EAF5FF");
                var vrt = R(voz); vrt.anchorMin = vrt.anchorMax = vrt.pivot = new Vector2(1, 1);
                vrt.anchoredPosition = new Vector2(-6f * S, -6f * S);
                R(voz).GetChild(0).GetComponent<RectTransform>().sizeDelta = new Vector2(17f * S, 17f * S);
                voces[i] = voz.gameObject;
            }

            float yBoton = yTarjetas + cH + 24f * S;
            comprobar = BotonComprobar(cont, yBoton, w, acento, () =>
            {
                bool bien = true;
                for (int j = 0; j < n; j++)
                {
                    bool ok = enCasilla[j] == j;
                    if (!ok) bien = false;
                    casillas[j].color = ok ? VerdeBorde : RojoBorde;
                    casillas[j].transform.GetChild(0).GetComponent<Image>().color = ok ? VerdeFondo : RojoFondo;
                }
                foreach (var t in tarjetas) t.GetComponent<Arrastrable>().Activo = false;
                ResolverActividad(r, bien);
                Refrescar();
            });
            Refrescar();
            return yBoton + 56f * S;
        }

        // ---------- 2. Encuentra las parejas ----------
        float ArmarParejas(QuizRefs r, GameItem q, float w)
        {
            const float S = 2.77f;
            var cont = r.Actividad;
            int n = q.Options.Length, totalParejas = n / 2;
            var contador = UIKit.Box(cont, Color.white, Mathf.RoundToInt(15f * S), "Contador");
            UIKit.TopLeft(contador.rectTransform, (w - 160f * S) / 2f, 0, 160f * S, 32f * S);
            var contTxt = UIKit.Text(contador.transform, "", 14f * S, UIKit.Navy);
            UIKit.Stretch(contTxt.rectTransform);

            float gap = 13f * S, cW = (w - gap) / 2f;
            float propor = q.ImagenDorso != null ? q.ImagenDorso.rect.height / q.ImagenDorso.rect.width : .81f;
            float cH = cW * propor, y0 = 46f * S;
            var lugar = Mezcla(n);
            var caras = new Image[n];
            var bordes = new Image[n];
            var extras = new GameObject[n];
            var hechas = new bool[n];
            int abierta = -1, parejas = 0;
            bool ocupado = false;

            void Contar() => contTxt.text = parejas + " de " + totalParejas + " parejas";

            IEnumerator Voltear(int i, bool aFrente)
            {
                var t = caras[i].rectTransform;
                for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / .12f) { t.localScale = new Vector3(1f - k, 1f, 1f); yield return null; }
                caras[i].sprite = aFrente ? q.Imagenes[i] : q.ImagenDorso;
                for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / .12f) { t.localScale = new Vector3(k, 1f, 1f); yield return null; }
                t.localScale = Vector3.one;
            }
            IEnumerator NoEsPareja(int a, int b)
            {
                ocupado = true;
                yield return new WaitForSecondsRealtime(.9f);
                Sfx.Play(Sfx.Incorrecta);
                StartCoroutine(Voltear(a, false));
                yield return Voltear(b, false);
                ocupado = false;
            }
            IEnumerator Terminar()
            {
                yield return new WaitForSecondsRealtime(.6f);
                ResolverActividad(r, true);
            }

            for (int i = 0; i < n; i++)
            {
                int idx = i;
                float x = (lugar[i] % 2) * (cW + gap), y = y0 + (lugar[i] / 2) * (cH + gap);
                var btn = UIKit.Button(cont, "", new Color(1, 1, 1, 0), UIKit.Navy, Mathf.RoundToInt(16f * S), null, 10);
                UIKit.TopLeft(R(btn), x - 3f * S, y - 3f * S, cW + 6f * S, cH + 6f * S);
                bordes[i] = btn.GetComponent<Image>();
                // Fondo blanco: las tarjetas del cliente tienen zonas transparentes y el borde verde se vería a través.
                var fondo = UIKit.Box(btn.transform, Color.white, Mathf.RoundToInt(14f * S), "Fondo");
                fondo.raycastTarget = false;
                UIKit.Stretch(fondo.rectTransform, 3f * S);
                caras[i] = UIKit.Img(btn.transform, q.ImagenDorso, "Cara"); caras[i].preserveAspect = true; caras[i].raycastTarget = false;
                UIKit.Stretch(caras[i].rectTransform, 3f * S);

                // Visto bueno y voz: solo cuando la pareja ya se encontró.
                var extra = UIKit.Node("Encontrada", btn.transform); UIKit.Stretch(extra);
                var check = UIKit.Img(extra, UIKit.Circle(), "Check"); check.color = UIKit.Hex("2FAE75");
                UIKit.TopLeft(check.rectTransform, 12f * S, 12f * S, 28f * S, 28f * S);
                var ico = UIKit.Img(check.transform, figCheck, "Ico"); ico.color = Color.white; ico.preserveAspect = true;
                UIKit.Stretch(ico.rectTransform, 6f * S);
                var voz = BotonVoz(extra, 34f, 11f, UIKit.Hex("59738D"), () => ReproducirVoz(r, q.Options[idx]));
                voz.GetComponent<Image>().color = UIKit.Hex("EAF5FF");
                var vrt = R(voz); vrt.anchorMin = vrt.anchorMax = vrt.pivot = new Vector2(1, 1);
                vrt.anchoredPosition = new Vector2(-12f * S, -12f * S);
                extra.gameObject.SetActive(false);
                extras[i] = extra.gameObject;

                btn.onClick.AddListener(() =>
                {
                    if (ocupado || hechas[idx] || idx == abierta || r.Elegida >= 0) return;
                    if (Application.isPlaying) StartCoroutine(Voltear(idx, true)); else caras[idx].sprite = q.Imagenes[idx];
                    if (abierta < 0) { abierta = idx; return; }
                    int otra = abierta; abierta = -1;
                    if (otra / 2 == idx / 2)
                    {
                        hechas[idx] = hechas[otra] = true;
                        parejas++;
                        foreach (int k in new[] { idx, otra }) { bordes[k].color = VerdeBorde; extras[k].SetActive(true); }
                        Contar();
                        if (parejas == totalParejas) { if (Application.isPlaying) StartCoroutine(Terminar()); else ResolverActividad(r, true); }
                        else Sfx.Play(Sfx.Correcta);
                    }
                    else if (Application.isPlaying) StartCoroutine(NoEsPareja(otra, idx));
                    else { caras[idx].sprite = caras[otra].sprite = q.ImagenDorso; }
                });
            }
            Contar();
            return y0 + (n / 2) * (cH + gap) - gap + 3f * S;
        }

        // ---------- 3. Ordena la secuencia ----------
        float ArmarOrdenar(QuizRefs r, GameItem q, float w)
        {
            const float S = 2.77f;
            var cont = r.Actividad;
            var acento = books[quizBook].Accent;
            int n = q.Options.Length;
            var sub = UIKit.Text(cont, "Mueve las tarjetas de arriba hacia abajo", 14f * S, UIKit.Hex("637B93"), TextAlignmentOptions.Center, FontStyles.Normal);
            sub.fontWeight = FontWeight.SemiBold;
            UIKit.TopLeft(sub.rectTransform, 0, 0, w, 22f * S);

            float y0 = 34f * S, filaH = 100f * S, gap = 12f * S;
            var orden = new List<int>(Mezcla(n)); // orden[k]: elemento mostrado en el lugar k
            var filas = new RectTransform[n];
            var bordes = new Image[n];
            var interiores = new Image[n];
            Button comprobar = null;

            float YDe(int k) => y0 + k * (filaH + gap);
            void Acomodar(int salvo)
            {
                for (int k = 0; k < n; k++)
                    if (orden[k] != salvo) UIKit.TopLeft(filas[orden[k]], 0, YDe(k), w, filaH);
            }

            for (int i = 0; i < n; i++)
            {
                int idx = i;
                var borde = CajaConBorde(cont, "Fila_" + (i + 1), Mathf.RoundToInt(18f * S), out var interior);
                borde.raycastTarget = true;
                filas[i] = borde.rectTransform; bordes[i] = borde; interiores[i] = interior;
                // Asa de 2×3 puntos
                for (int p = 0; p < 6; p++)
                {
                    var punto = UIKit.Img(borde.transform, UIKit.Circle(), "Punto"); punto.color = UIKit.Hex("A9B8C6"); punto.raycastTarget = false;
                    UIKit.TopLeft(punto.rectTransform, 14f * S + (p % 2) * 9f * S, filaH / 2f - 13f * S + (p / 2) * 9f * S, 6f * S, 6f * S);
                }
                var img = UIKit.Img(borde.transform, q.Imagenes[i], "Imagen"); img.preserveAspect = true; img.raycastTarget = false;
                UIKit.TopLeft(img.rectTransform, 40f * S, 10f * S, filaH - 20f * S, filaH - 20f * S);
                float xTxt = 40f * S + filaH - 20f * S + 12f * S, anchoTxt = w - xTxt - 52f * S;
                var txt = UIKit.Text(borde.transform, q.Options[i], 15f * S, UIKit.Navy, TextAlignmentOptions.Left);
                UIKit.TamanoFijo(txt, 15f * S);
                txt.raycastTarget = false;
                UIKit.TopLeft(txt.rectTransform, xTxt, 8f * S, anchoTxt, filaH - 16f * S);
                txt.verticalAlignment = VerticalAlignmentOptions.Middle;
                var voz = BotonVoz(borde.transform, 34f, 11f, UIKit.Hex("59738D"), () => ReproducirVoz(r, q.Options[idx]));
                voz.GetComponent<Image>().color = UIKit.Hex("EAF5FF");
                var vrt = R(voz); vrt.anchorMin = vrt.anchorMax = vrt.pivot = new Vector2(1, 1);
                vrt.anchoredPosition = new Vector2(-9f * S, -9f * S);

                var arr = borde.gameObject.AddComponent<Arrastrable>();
                arr.SoloVertical = true;
                arr.AlMover = e =>
                {
                    float top = -filas[idx].anchoredPosition.y;
                    int k = Mathf.Clamp(Mathf.RoundToInt((top - y0) / (filaH + gap)), 0, n - 1);
                    if (orden.IndexOf(idx) != k) { orden.Remove(idx); orden.Insert(k, idx); Acomodar(idx); }
                };
                arr.AlSoltar = e => { Sfx.PlayClick(); Acomodar(-1); };
            }

            float yBoton = YDe(n) + 10f * S;
            comprobar = BotonComprobar(cont, yBoton, w, acento, () =>
            {
                bool bien = true;
                for (int k = 0; k < n; k++)
                {
                    bool ok = orden[k] == k;
                    if (!ok) bien = false;
                    bordes[orden[k]].color = ok ? VerdeBorde : RojoBorde;
                    interiores[orden[k]].color = ok ? VerdeFondo : RojoFondo;
                }
                foreach (var f in filas) f.GetComponent<Arrastrable>().Activo = false;
                Habilitar(comprobar, false);
                ResolverActividad(r, bien);
            });
            Acomodar(-1);
            return yBoton + 56f * S;
        }
    }
}
