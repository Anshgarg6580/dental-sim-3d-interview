using DentalSim.Dental;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DentalSim.Interaction
{
    /// <summary>Mouse-to-world raycast. XR input can call the same model selection method later.</summary>
    public class MouseRayInteractor : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private DentalModelController dentalModel;
        [SerializeField] private LayerMask selectableLayers = Physics.DefaultRaycastLayers;
        [SerializeField] private float maxDistance = 30f;

        public void Configure(Camera cameraToUse, DentalModelController model)
        {
            targetCamera = cameraToUse;
            dentalModel = model;
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            if (targetCamera == null || dentalModel == null) return;

            Ray ray = targetCamera.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance, selectableLayers, QueryTriggerInteraction.Ignore)) return;

            ToothController tooth = hit.collider.GetComponentInParent<ToothController>();
            if (tooth != null) dentalModel.SelectTooth(tooth);
        }
    }
}
