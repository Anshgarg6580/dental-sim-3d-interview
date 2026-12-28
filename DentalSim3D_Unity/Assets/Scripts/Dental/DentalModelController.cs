using System;
using DentalSim.Dental;
using DentalSim.UI;
using UnityEngine;

namespace DentalSim.Dental
{
    /// <summary>Owns the currently selected tooth and reports selection to the HUD.</summary>
    public class DentalModelController : MonoBehaviour
    {
        [SerializeField] private UIManager uiManager;
        public ToothController SelectedTooth { get; private set; }
        public event Action<ToothController> ToothSelected;

        public void SetUIManager(UIManager manager) => uiManager = manager;

        public void SelectTooth(ToothController tooth)
        {
            if (tooth == null) return;
            if (SelectedTooth != null) SelectedTooth.SetSelected(false);
            SelectedTooth = tooth;
            SelectedTooth.SetSelected(true);
            if (uiManager != null) uiManager.ShowSelectedTooth(tooth.ToothId, tooth.IsTrainingTarget);
            ToothSelected?.Invoke(tooth);
        }
    }
}
