using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RockBalancing
{
    // Scene-local navigation: unloading a mode also disposes its current session.
    public sealed class ModeSelection : MonoBehaviour
    {
        public const string MenuScene = "Assets/RockBalancing/Scenes/MainMenu.unity";
        public const string HilltopScene = "Assets/Herlilan/Hilltop/Scenes/Hilltop.unity";
        public const string ArcadeScene = "Assets/RockBalancing/Scenes/Arcade.unity";
        public Font Typeface;
        RectTransform safeRoot;
        bool loading;

        void Start()
        {
            var cameraObject = new GameObject("Menu camera", typeof(Camera));
            cameraObject.transform.SetParent(transform, false);
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(244, 241, 232, 255);
            camera.cullingMask = 0;
            var root = CreateCanvas();
            root.GetComponentInParent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var content = new GameObject("Menu composition", typeof(RectTransform), typeof(CanvasGroup)).GetComponent<RectTransform>();
            content.SetParent(root, false);
            content.anchorMin = content.anchorMax = Vector2.one * .5f;
            content.sizeDelta = new Vector2(430, 900);
            content.gameObject.AddComponent<MenuEntrance>();
            var ink = new Color32(44, 66, 58, 255);
            var muted = new Color32(120, 130, 116, 255);
            MenuLabel(content, "R O C K   B A L A N C I N G", 810, 13, muted);
            Artwork(content, MenuArtwork.Motif.Stones, new Vector2(215, 705), new Vector2(140, 120));
            MenuLabel(content, "Find your balance.", 590, 38, ink);
            MenuLabel(content, "One stone at a time.", 548, 17, muted);
            MenuLabel(content, "C H O O S E   Y O U R   S P A C E", 480, 11, muted);
            var hilltop = ModeCard(content, "hilltop", "A quieter kind of play", 376,
                new Color32(223, 230, 212, 255), ink, MenuArtwork.Motif.Hilltop, "01");
            hilltop.onClick.AddListener(() => Open(HilltopScene));
            var arcade = ModeCard(content, "arcade", "A little more momentum", 218,
                new Color32(44, 66, 58, 255), new Color32(244, 241, 232, 255), MenuArtwork.Motif.Arcade, "02");
            arcade.onClick.AddListener(() => Open(ArcadeScene));
            MenuLabel(content, "T W O   W A Y S   T O   F I N D   S T I L L N E S S", 78, 10, muted);
            if (FindFirstObjectByType<EventSystem>() == null)
                new GameObject("Menu events", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(transform);
        }

        void MenuLabel(Transform parent, string caption, float y, int size, Color color)
        {
            var text = Label(parent, caption, Vector2.zero, new Vector2(390, 52), size);
            text.rectTransform.anchoredPosition = new Vector2(215, y);
            text.color = color;
        }

        Button ModeCard(Transform parent, string name, string subtitle, float y, Color background, Color foreground,
            MenuArtwork.Motif motif, string number)
        {
            var button = Button(parent, name, Vector2.zero, new Vector2(350, 140));
            var rect = (RectTransform)button.transform;
            rect.anchoredPosition = new Vector2(215, y);
            // Replace the generic centered label with a compact editorial layout.
            Destroy(button.GetComponentInChildren<Text>().gameObject);
            button.GetComponent<Image>().color = background;
            var colors = button.colors;
            colors.highlightedColor = new Color(.92f, .95f, .90f);
            colors.pressedColor = new Color(.80f, .86f, .80f);
            colors.fadeDuration = .16f;
            button.colors = colors;
            CardLabel(rect, number + "   /", new Vector2(24, -23), 11, foreground, new Vector2(180, 18));
            CardLabel(rect, name, new Vector2(24, -65), 32, foreground, new Vector2(190, 44));
            CardLabel(rect, subtitle, new Vector2(24, -105), 13, foreground, new Vector2(210, 25));
            Artwork(rect, motif, new Vector2(283, 75), new Vector2(94, 106));
            button.gameObject.AddComponent<MenuCardMotion>();
            return button;
        }

        void CardLabel(Transform parent, string caption, Vector2 position, int size, Color color, Vector2 dimensions)
        {
            var label = Label(parent, caption, new Vector2(0, 1), dimensions, size);
            label.rectTransform.pivot = new Vector2(0, .5f);
            label.rectTransform.anchoredPosition = position;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = color;
        }

        static void Artwork(Transform parent, MenuArtwork.Motif motif, Vector2 position, Vector2 size)
        {
            var art = new GameObject(motif + " illustration", typeof(RectTransform), typeof(MenuArtwork)).GetComponent<MenuArtwork>();
            art.transform.SetParent(parent, false);
            art.rectTransform.anchorMin = art.rectTransform.anchorMax = Vector2.zero;
            art.rectTransform.anchoredPosition = position;
            art.rectTransform.sizeDelta = size;
            art.Kind = motif;
            art.raycastTarget = false;
        }

        public static void AddReturnButton(GameView view)
        {
            var navigation = new GameObject("Mode navigation").AddComponent<ModeSelection>();
            navigation.transform.SetParent(view.transform, false);
            // Gameplay only needs the return control, not the menu's Start routine.
            navigation.enabled = false;
            navigation.Typeface = view.Typeface;
            var root = navigation.CreateCanvas();
            var back = navigation.Button(root, "<", new Vector2(0, 1), new Vector2(48, 48));
            back.name = "Return to mode selection";
            var rect = (RectTransform)back.transform;
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(16, -16);
            back.onClick.AddListener(() => navigation.Open(MenuScene));
            // Keep the arcade score clear of the navigation hit target.
            if (view.Input.Cabinet != null)
                ((RectTransform)view.HeightLabel.transform).anchorMin = new Vector2(.20f, .87f);
        }

        RectTransform CreateCanvas()
        {
            var canvasObject = new GameObject("Navigation", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(430, 900);
            scaler.matchWidthOrHeight = .5f;
            safeRoot = new GameObject("Safe area", typeof(RectTransform)).GetComponent<RectTransform>();
            safeRoot.SetParent(canvasObject.transform, false);
            safeRoot.gameObject.AddComponent<NavigationSafeArea>();
            return safeRoot;
        }

        void Open(string path)
        {
            if (loading) return;
            if (!Application.CanStreamedLevelBeLoaded(path))
            {
                Debug.LogError("Navigation scene is missing from the build: " + path);
                return;
            }
            loading = true;
            foreach (var button in GetComponentsInChildren<Button>()) button.interactable = false;
            var input = GetComponentInParent<GameInput>();
            if (input != null) input.Modal = true;
            SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
        }

        Button Button(Transform parent, string caption, Vector2 anchor, Vector2 size)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(1, 1, 1, .75f);
            var button = go.GetComponent<Button>();
            button.targetGraphic = go.GetComponent<Image>();
            Label(rect, caption, Vector2.one * .5f, size, 24);
            return button;
        }

        Text Label(Transform parent, string caption, Vector2 anchor, Vector2 size, int fontSize)
        {
            var text = new GameObject(caption, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            var rect = (RectTransform)text.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            text.font = Typeface != null ? Typeface : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = caption;
            text.fontSize = fontSize;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(.19f, .25f, .23f);
            text.raycastTarget = false;
            return text;
        }
    }
}
