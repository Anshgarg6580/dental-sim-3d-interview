using DentalSim.Dental;
using DentalSim.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace DentalSim.UI
{
    /// <summary>Button view that reflects which instrument is selected.</summary>
    public class InstrumentButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private InstrumentManager instrumentManager;
        [SerializeField] private DentalInstrument instrument;
        private readonly Color idleColor = new Color(0.10f, 0.19f, 0.27f);
        private readonly Color activeColor = new Color(0.02f, 0.54f, 0.68f);

        public void Configure(Button targetButton, Image targetBackground, InstrumentManager manager, DentalInstrument value)
        {
            button = targetButton;
            background = targetBackground;
            instrumentManager = manager;
            instrument = value;
            button.onClick.AddListener(Select);
            instrumentManager.InstrumentChanged += Refresh;
            Refresh(instrumentManager.CurrentInstrument);
        }

        private void Select() => instrumentManager.SelectInstrument(instrument);

        private void Refresh(DentalInstrument current)
        {
            if (background != null) background.color = current == instrument ? activeColor : idleColor;
        }

        private void OnDestroy()
        {
            if (instrumentManager != null) instrumentManager.InstrumentChanged -= Refresh;
        }
    }
}
