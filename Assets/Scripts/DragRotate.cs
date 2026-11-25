using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ARDiabetes
{
    // Gestos sobre la pantalla de AR: arrastre horizontal con un dedo rota la figura (real o de respaldo),
    // pellizco con dos dedos le hace zoom y un toque sin arrastre (click) se pasa aparte, para los
    // modelos interactivos. En el editor la rueda del mouse hace de pellizco.
    class DragRotate : MonoBehaviour, IDragHandler, IPointerClickHandler
    {
        public Action<float> OnDragX;
        public Action<Vector2, Camera> OnTap;
        public Action<float> OnPinch; // factor relativo al cuadro anterior (>1 agranda)

        float distAnterior;
        float finPellizco = -1f; // al soltar un pellizco no se cuenta el dedo que queda como arrastre ni toque

        void Update()
        {
            if (Input.touchCount >= 2)
            {
                var a = Input.GetTouch(0); var b = Input.GetTouch(1);
                float d = Vector2.Distance(a.position, b.position);
                if (a.phase == TouchPhase.Began || b.phase == TouchPhase.Began || distAnterior <= 0f) distAnterior = d;
                else if (d > 1f) { OnPinch?.Invoke(d / distAnterior); distAnterior = d; }
                finPellizco = Time.unscaledTime;
                return;
            }
            distAnterior = 0f;
            float rueda = Input.mouseScrollDelta.y;
            if (Application.isEditor && Mathf.Abs(rueda) > 0.01f) OnPinch?.Invoke(1f + rueda * 0.1f);
        }

        bool Pellizcando => Input.touchCount >= 2 || Time.unscaledTime - finPellizco < 0.3f;

        public void OnDrag(PointerEventData e) { if (!Pellizcando) OnDragX?.Invoke(e.delta.x); }
        public void OnPointerClick(PointerEventData e) { if (!e.dragging && !Pellizcando) OnTap?.Invoke(e.position, e.pressEventCamera); }
    }
}
