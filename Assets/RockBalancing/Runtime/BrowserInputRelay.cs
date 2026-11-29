using UnityEngine;

namespace RockBalancing
{
    // The web page survives scene changes; its callback target must survive too.
    public sealed class BrowserInputRelay : MonoBehaviour
    {
        GameInput current;
        bool focused = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var relay = new GameObject("Browser input", typeof(BrowserInputRelay));
            DontDestroyOnLoad(relay);
#endif
        }

        void LateUpdate()
        {
            if (current != null) return;
            current = FindFirstObjectByType<GameInput>();
            if (current != null) current.SetBrowserInputFocus(focused ? "1" : "0");
        }

        public void SetBrowserInputFocus(string value)
        {
            focused = value == "1";
            if (current != null) current.SetBrowserInputFocus(value);
        }

        public void CancelForFocusLoss(string unused = "")
        {
            if (current != null) current.CancelForFocusLoss();
        }
    }
}
