using DentalSim.Dental;
using DentalSim.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DentalSim.UI
{
    /// <summary>Small HUD state display. Training rules will be added in Phase 4.</summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text selectedToothText;
        [SerializeField] private TMP_Text instrumentText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private InstrumentManager instrumentManager;

        public void Configure(TMP_Text selectedTooth, TMP_Text instrument, TMP_Text feedback, InstrumentManager manager)
        {
            selectedToothText = selectedTooth;
            instrumentText = instrument;
            feedbackText = feedback;
            instrumentManager = manager;
            if (instrumentManager != null)
            {
                instrumentManager.InstrumentChanged += OnInstrumentChanged;
                OnInstrumentChanged(instrumentManager.CurrentInstrument);
            }
            ShowSelectedTooth("None", false);
        }

        public void ShowSelectedTooth(string toothId, bool isTarget)
        {
            if (selectedToothText != null)
                selectedToothText.text = toothId == "None" ? "No tooth selected" : toothId + (isTarget ? "  ·  TRAINING TARGET" : "  ·  selected");
            if (feedbackText != null)
                feedbackText.text = toothId == "None" ? "Click a tooth to inspect and select it." : (isTarget ? "Training molar selected. Target marker identifies the practice tooth." : "Tooth selected. Choose the highlighted training target to continue the exercise.");
        }

        private void OnInstrumentChanged(DentalInstrument instrument)
        {
            if (instrumentText == null) return;
            instrumentText.text = instrumentManager != null ? instrumentManager.GetPurpose(instrument) : instrument.ToString();
        }

        private void OnDestroy()
        {
            if (instrumentManager != null) instrumentManager.InstrumentChanged -= OnInstrumentChanged;
        }
    }

}

