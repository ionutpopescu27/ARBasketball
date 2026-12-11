using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WallShot.Editor
{
    static class BasketballUISetup
    {
        public static void Configure(Scene scene, GameManager manager, HoopPlacement placement)
        {
            GameObject root = null;
            foreach (var candidate in scene.GetRootGameObjects())
                if (candidate.name == "Basketball UI") root = candidate;
            if (!root)
            {
                root = new GameObject("Basketball UI", typeof(RectTransform));
                Undo.RegisterCreatedObjectUndo(root, "Create basketball UI");
            }
            var canvas = Component<Canvas>(root);
            Undo.RecordObject(canvas, "Configure basketball canvas");
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = Component<CanvasScaler>(root);
            Undo.RecordObject(scaler, "Configure canvas scaling");
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.matchWidthOrHeight = .5f;
            Component<GraphicRaycaster>(root);
            var ui = Component<GameUI>(root);
            var safe = Rect(root.transform, "Safe Area", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var header = Rect(safe, "Header", new Vector2(0, 1), Vector2.one, new Vector2(16, -116), new Vector2(-16, -16));
            Panel(header);
            var score = Label(header, "Score", new Vector2(0, 0), new Vector2(.55f, 1), "Score 0", 36);
            var timer = Label(header, "Timer", new Vector2(.55f, 0), Vector2.one, "01:00", 36);
            var instructions = Rect(safe, "Instructions", Vector2.zero, new Vector2(1, 0),
                new Vector2(16, 16), new Vector2(-16, 136));
            Panel(instructions);
            var message = Label(instructions, "Text", Vector2.zero, Vector2.one, "Move your device to scan a wall.", 28);
            var over = Rect(safe, "Game Over", new Vector2(0, .5f), new Vector2(1, .5f),
                new Vector2(40, -150), new Vector2(-40, 150));
            Panel(over);
            Label(over, "Title", new Vector2(0, .65f), Vector2.one, "Time's up!", 42);
            var final = Label(over, "Final Score", new Vector2(0, .3f), new Vector2(1, .65f), "Final score 0", 36);
            var restartArea = Rect(over, "Restart Button Area", Vector2.zero, new Vector2(1, .3f),
                new Vector2(16, 8), new Vector2(-16, -8));
            var playAgain = MakeButton(restartArea, "Play Again");
            var repositionArea = Rect(safe, "Reposition Button Area", Vector2.zero, new Vector2(1, 0),
                new Vector2(16, 148), new Vector2(-16, 220));
            var reposition = MakeButton(repositionArea, "Reposition Hoop");
            var feedback = Rect(safe, "Feedback", new Vector2(0, 1), Vector2.one,
                new Vector2(40, -208), new Vector2(-40, -132));
            Panel(feedback);
            feedback.GetComponent<Image>().raycastTarget = false;
            var feedbackText = Label(feedback, "Text", Vector2.zero, Vector2.one, string.Empty, 32);
            Undo.RecordObject(feedback.gameObject, "Hide feedback panel");
            feedback.gameObject.SetActive(false);
            Undo.RecordObject(over.gameObject, "Hide game over panel");
            over.gameObject.SetActive(false);
            var fields = new SerializedObject(ui);
            fields.FindProperty("gameManager").objectReferenceValue = manager;
            fields.FindProperty("placement").objectReferenceValue = placement;
            fields.FindProperty("safeAreaRoot").objectReferenceValue = safe;
            fields.FindProperty("scoreText").objectReferenceValue = score;
            fields.FindProperty("timerText").objectReferenceValue = timer;
            fields.FindProperty("instructionsText").objectReferenceValue = message;
            fields.FindProperty("gameOverPanel").objectReferenceValue = over.gameObject;
            fields.FindProperty("finalScoreText").objectReferenceValue = final;
            fields.FindProperty("playAgainButton").objectReferenceValue = playAgain;
            fields.FindProperty("repositionButton").objectReferenceValue = reposition;
            fields.FindProperty("feedbackText").objectReferenceValue = feedbackText;
            fields.FindProperty("feedbackPanel").objectReferenceValue = feedback.gameObject;
            fields.ApplyModifiedProperties();
        }

        static Button MakeButton(RectTransform parent, string text)
        {
            var rect = Rect(parent, "Button", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Panel(rect);
            var image = rect.GetComponent<Image>();
            image.color = new Color(.16f, .22f, .28f, .95f);
            var button = Component<Button>(rect.gameObject);
            Undo.RecordObject(button, "Configure basketball button");
            button.targetGraphic = image;
            // Touch/mouse buttons should not capture XR Simulation keyboard navigation.
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            Label(rect, "Label", Vector2.zero, Vector2.one, text, 28);
            return button;
        }

        static T Component<T>(GameObject target) where T : UnityEngine.Component
        {
            // Unity can return a missing native-object wrapper. C# ?? does not
            // recognize that value as null, so explicitly test component presence.
            if (target.TryGetComponent<T>(out var existing)) return existing;
            return Undo.AddComponent<T>(target);
        }

        static RectTransform Rect(Transform parent, string name, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            var child = parent.Find(name);
            if (!child)
            {
                var created = new GameObject(name, typeof(RectTransform));
                Undo.RegisterCreatedObjectUndo(created, "Create UI element");
                created.transform.SetParent(parent, false);
                child = created.transform;
            }
            var rect = (RectTransform)child;
            Undo.RecordObject(rect, "Configure UI layout");
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return rect;
        }

        static void Panel(RectTransform rect)
        {
            var image = Component<Image>(rect.gameObject);
            Undo.RecordObject(image, "Configure UI panel");
            image.color = new Color(.035f, .045f, .06f, .82f);
            image.raycastTarget = true;
        }

        static TMP_Text Label(RectTransform parent, string name, Vector2 min, Vector2 max, string text, float size)
        {
            var rect = Rect(parent, name, min, max, new Vector2(12, 8), new Vector2(-12, -8));
            var label = Component<TextMeshProUGUI>(rect.gameObject);
            Undo.RecordObject(label, "Configure text");
            label.font = TMP_Settings.defaultFontAsset;
            label.text = text;
            label.fontSize = size;
            label.color = Color.white;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            label.enableAutoSizing = true;
            label.fontSizeMin = size * .7f;
            label.fontSizeMax = size;
            return label;
        }
    }
}
