using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DevTools
{
    public class DevToolsUI : MonoBehaviour
    {
        private Canvas canvas;
        private RectTransform panelRect;
        private bool isActive = false;

        private Toggle infiniteStaminaToggle;
        private Toggle godModeToggle;
        private Button spawnItemButton;

        private void Start()
        {
            CreateUI();
        }

        private void CreateUI()
        {
            // Create canvas
            GameObject canvasGO = new GameObject("DevToolsCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

            GraphicRaycaster raycaster = canvasGO.AddComponent<GraphicRaycaster>();

            // Create panel
            GameObject panelGO = new GameObject("Panel");
            panelGO.transform.SetParent(canvasGO.transform);
            panelRect = panelGO.AddComponent<RectTransform>();
            panelRect.anchoredPosition = new Vector2(10, -10);
            panelRect.sizeDelta = new Vector2(300, 250);

            Image panelImage = panelGO.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);

            LayoutElement layoutElement = panelGO.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = 300;
            layoutElement.preferredHeight = 250;

            VerticalLayoutGroup vlg = panelGO.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 10, 10);
            vlg.spacing = 10;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = false;

            // Title
            GameObject titleGO = new GameObject("Title");
            titleGO.transform.SetParent(panelGO.transform);
            TextMeshProUGUI titleText = titleGO.AddComponent<TextMeshProUGUI>();
            titleText.text = "DEV TOOLS";
            titleText.fontSize = 36;
            titleText.alignment = TextAlignmentOptions.Center;

            // Infinite Stamina Toggle
            infiniteStaminaToggle = CreateToggle(panelGO, "Infinite Stamina", false);
            infiniteStaminaToggle.onValueChanged.AddListener(DevToolsFeatures.SetInfiniteStamina);

            // God Mode Toggle
            godModeToggle = CreateToggle(panelGO, "God Mode", false);
            godModeToggle.onValueChanged.AddListener(DevToolsFeatures.SetGodMode);

            // Spawn Item Button
            spawnItemButton = CreateButton(panelGO, "Spawn Item");
            spawnItemButton.onClick.AddListener(DevToolsFeatures.SpawnItem);

            // Close button
            Button closeButton = CreateButton(panelGO, "Close (F7)");
            closeButton.onClick.AddListener(() => SetUIActive(false));

            panelGO.SetActive(false);
            DontDestroyOnLoad(canvasGO);
        }

        private Toggle CreateToggle(GameObject parent, string labelText, bool initialState)
        {
            GameObject toggleGO = new GameObject(labelText);
            toggleGO.transform.SetParent(parent.transform);

            RectTransform toggleRect = toggleGO.AddComponent<RectTransform>();
            toggleRect.sizeDelta = new Vector2(280, 30);

            HorizontalLayoutGroup hlg = toggleGO.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10;
            hlg.childForceExpandHeight = false;
            hlg.childForceExpandWidth = false;

            // Checkbox
            GameObject checkboxGO = new GameObject("Checkbox");
            checkboxGO.transform.SetParent(toggleGO.transform);
            RectTransform checkboxRect = checkboxGO.AddComponent<RectTransform>();
            checkboxRect.sizeDelta = new Vector2(30, 30);

            Image checkboxBG = checkboxGO.AddComponent<Image>();
            checkboxBG.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            // Label
            GameObject labelGO = new GameObject("Label");
            labelGO.transform.SetParent(toggleGO.transform);
            TextMeshProUGUI labelTextComponent = labelGO.AddComponent<TextMeshProUGUI>();
            labelTextComponent.text = labelText;
            labelTextComponent.fontSize = 20;
            labelTextComponent.alignment = TextAlignmentOptions.MiddleLeft;

            Toggle toggle = toggleGO.AddComponent<Toggle>();
            toggle.targetGraphic = checkboxBG;
            toggle.isOn = initialState;

            return toggle;
        }

        private Button CreateButton(GameObject parent, string buttonText)
        {
            GameObject buttonGO = new GameObject(buttonText);
            buttonGO.transform.SetParent(parent.transform);

            RectTransform buttonRect = buttonGO.AddComponent<RectTransform>();
            buttonRect.sizeDelta = new Vector2(280, 40);

            Image buttonImage = buttonGO.AddComponent<Image>();
            buttonImage.color = new Color(0.2f, 0.4f, 0.7f, 1f);

            Button button = buttonGO.AddComponent<Button>();
            button.targetGraphic = buttonImage;

            // Add colors for different states
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.4f, 0.7f, 1f);
            colors.highlightedColor = new Color(0.3f, 0.5f, 0.8f, 1f);
            colors.pressedColor = new Color(0.1f, 0.3f, 0.6f, 1f);
            button.colors = colors;

            // Text
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform);
            TextMeshProUGUI buttonTextComponent = textGO.AddComponent<TextMeshProUGUI>();
            buttonTextComponent.text = buttonText;
            buttonTextComponent.fontSize = 20;
            buttonTextComponent.alignment = TextAlignmentOptions.Center;

            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return button;
        }

        public void SetUIActive(bool active)
        {
            if (canvas != null && canvas.gameObject != null)
            {
                canvas.gameObject.SetActive(active);
                isActive = active;
            }
        }

        private void OnGUI()
        {
            if (!isActive) return;

            // Additional info or debug display can be added here
        }
    }
}
