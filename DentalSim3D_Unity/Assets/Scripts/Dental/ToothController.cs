using UnityEngine;

namespace DentalSim.Dental
{
    /// <summary>Data and visual state for one selectable training tooth.</summary>
    public class ToothController : MonoBehaviour
    {
        [SerializeField] private string toothId = "Tooth";
        [SerializeField] private bool isTrainingTarget;
        [SerializeField] private Renderer crownRenderer;
        [SerializeField] private Color normalColor = new Color(0.93f, 0.89f, 0.74f);
        [SerializeField] private Color targetColor = new Color(0.34f, 0.89f, 0.94f);
        [SerializeField] private Color selectedColor = new Color(0.28f, 0.95f, 0.78f);

        public string ToothId => toothId;
        public bool IsTrainingTarget => isTrainingTarget;
        public bool IsSelected { get; private set; }

        public void Configure(string id, bool trainingTarget, Renderer crown)
        {
            toothId = id;
            isTrainingTarget = trainingTarget;
            crownRenderer = crown;
            ApplyVisual();
        }

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (crownRenderer == null) return;
            // Use material color to keep the selected state easy to see without
            // requiring a custom shader or an imported outline package.
            Color color = IsSelected ? selectedColor : (isTrainingTarget ? targetColor : normalColor);
            crownRenderer.material.color = color;
            if (crownRenderer.material.HasProperty("_EmissionColor"))
            {
                crownRenderer.material.EnableKeyword("_EMISSION");
                crownRenderer.material.SetColor("_EmissionColor", isTrainingTarget ? targetColor * 0.18f : Color.black);
            }
        }
    }
}
