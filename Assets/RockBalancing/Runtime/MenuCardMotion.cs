using UnityEngine;
using UnityEngine.EventSystems;

namespace RockBalancing
{
    public sealed class MenuCardMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        bool hovered, pressed;
        public void OnPointerEnter(PointerEventData e) => hovered = true;
        public void OnPointerExit(PointerEventData e) { hovered = false; pressed = false; }
        public void OnPointerDown(PointerEventData e) => pressed = true;
        public void OnPointerUp(PointerEventData e) => pressed = false;
        void OnDisable() { hovered = pressed = false; transform.localScale = Vector3.one; }
        void Update()
        {
            float target = pressed ? .985f : hovered ? 1.012f : 1;
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * target, 1-Mathf.Exp(-18*Time.unscaledDeltaTime));
        }
    }
}
