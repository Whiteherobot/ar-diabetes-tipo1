using UnityEngine;
using UnityEngine.EventSystems;

namespace ARDiabetes
{
    /// <summary>
    /// Tarjeta que se arrastra con el dedo (juegos del Fisiológico). Mueve su RectTransform y avisa
    /// al soltar; quien la creó decide dónde queda. Un toque sin arrastre llama a AlTocar.
    /// Al implementar los eventos de arrastre, el ScrollRect de la pantalla no se mueve mientras tanto.
    /// </summary>
    public class Arrastrable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public System.Action<PointerEventData> AlMover, AlSoltar;
        public System.Action AlEmpezar, AlTocar;
        public bool Activo = true, SoloVertical;
        bool arrastrando;
        Canvas canvas;

        public void OnBeginDrag(PointerEventData e)
        {
            if (!Activo) return;
            arrastrando = true;
            var c = GetComponentInParent<Canvas>();
            canvas = c != null ? c.rootCanvas : null;
            transform.SetAsLastSibling();
            AlEmpezar?.Invoke();
        }

        public void OnDrag(PointerEventData e)
        {
            if (!arrastrando) return;
            var rt = (RectTransform)transform;
            float k = canvas != null && canvas.scaleFactor > 0f ? canvas.scaleFactor : 1f;
            var d = e.delta / k;
            if (SoloVertical) d.x = 0f;
            rt.anchoredPosition += d;
            AlMover?.Invoke(e);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!arrastrando) return;
            arrastrando = false;
            AlSoltar?.Invoke(e);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!Activo || e.dragging) return;
            AlTocar?.Invoke();
        }
    }
}
