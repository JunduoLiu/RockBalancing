using UnityEngine;

namespace RockBalancing
{
    [DefaultExecutionOrder(1000)]
    public sealed class MenuEntrance : MonoBehaviour
    {
        float elapsed;
        void LateUpdate()
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed / .55f));
            var rect = (RectTransform)transform;
            // CanvasScaler fits the composition; reserve the device's safe inset
            // without depending on the previous frame's canvas layout dimensions.
            float scale = Mathf.Min(Screen.safeArea.width / Mathf.Max(1, Screen.width),
                Screen.safeArea.height / Mathf.Max(1, Screen.height));
            rect.localScale = Vector3.one * scale;
            rect.anchoredPosition = new Vector2(0, -12 * (1-t));
            GetComponent<CanvasGroup>().alpha = t;
        }
    }
}
