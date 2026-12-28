using System;
using DentalSim.Dental;
using UnityEngine;

namespace DentalSim.Interaction
{
    /// <summary>Stores the selected instrument and broadcasts changes to button views.</summary>
    public class InstrumentManager : MonoBehaviour
    {
        public DentalInstrument CurrentInstrument { get; private set; } = DentalInstrument.Mirror;
        public event Action<DentalInstrument> InstrumentChanged;

        public void SelectInstrument(DentalInstrument instrument)
        {
            CurrentInstrument = instrument;
            InstrumentChanged?.Invoke(instrument);
        }

        public string GetPurpose(DentalInstrument instrument)
        {
            switch (instrument)
            {
                case DentalInstrument.Mirror: return "Mirror · visual inspection";
                case DentalInstrument.Probe: return "Probe · surface examination";
                case DentalInstrument.Drill: return "Drill · simulated cleaning";
                default: return "Choose an instrument";
            }
        }
    }
}
