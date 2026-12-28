using UnityEngine;
using UnityEngine.EventSystems;

namespace DentalSim.Interaction
{
    /// <summary>Desktop and touch orbit controls around a model pivot.</summary>
    public class OrbitCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float distance = 7.4f;
        [SerializeField] private float minDistance = 3.8f;
        [SerializeField] private float maxDistance = 12f;
        [SerializeField] private float rotateSpeed = 3f;
        [SerializeField] private float zoomSpeed = 2.2f;
        [SerializeField] private float minPitch = 8f;
        [SerializeField] private float maxPitch = 72f;
        [SerializeField] private float touchRotateSpeed = 0.22f;
        [SerializeField] private float pinchZoomSpeed = 0.018f;
        [SerializeField] private float doubleTapSeconds = 0.32f;
        private float yaw;
        private float pitch = 30f;
        private float startYaw;
        private float startPitch;
        private float startDistance;
        private float lastPinchDistance;
        private float lastTapTime = -1f;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target == null) return;
            Vector3 offset = transform.position - target.position;
            distance = offset.magnitude;
            Quaternion look = Quaternion.LookRotation(-offset.normalized, Vector3.up);
            Vector3 angles = look.eulerAngles;
            yaw = angles.y;
            pitch = Mathf.Clamp(angles.x, minPitch, maxPitch);
            startYaw = yaw;
            startPitch = pitch;
            startDistance = distance;
            UpdateCamera();
        }

        private void LateUpdate()
        {
            if (target == null) return;
            HandleMouse();
            HandleTouch();
            UpdateCamera();
        }

        private void HandleMouse()
        {
            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (Input.GetMouseButtonDown(2) && !overUi) ResetView();
            if (Input.GetMouseButtonDown(0) && !overUi)
            {
                if (Time.unscaledTime - lastTapTime <= doubleTapSeconds) ResetView();
                lastTapTime = Time.unscaledTime;
            }

            if (!overUi && Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * rotateSpeed;
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * rotateSpeed, minPitch, maxPitch);
            }

            float wheel = Input.GetAxis("Mouse ScrollWheel");
            distance = Mathf.Clamp(distance - wheel * zoomSpeed * 10f, minDistance, maxDistance);
        }

        private void HandleTouch()
        {
            if (Input.touchCount == 0)
            {
                lastPinchDistance = 0f;
                return;
            }

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;
                if (touch.phase == TouchPhase.Began && touch.tapCount >= 2)
                {
                    ResetView();
                    return;
                }
                if (touch.phase == TouchPhase.Moved)
                {
                    yaw += touch.deltaPosition.x * touchRotateSpeed;
                    pitch = Mathf.Clamp(pitch - touch.deltaPosition.y * touchRotateSpeed, minPitch, maxPitch);
                }
                lastPinchDistance = 0f;
                return;
            }

            Touch first = Input.GetTouch(0);
            Touch second = Input.GetTouch(1);
            if (EventSystem.current != null &&
                (EventSystem.current.IsPointerOverGameObject(first.fingerId) || EventSystem.current.IsPointerOverGameObject(second.fingerId))) return;

            float pinchDistance = Vector2.Distance(first.position, second.position);
            if (lastPinchDistance > 0f)
            {
                float change = pinchDistance - lastPinchDistance;
                distance = Mathf.Clamp(distance - change * pinchZoomSpeed, minDistance, maxDistance);
            }
            lastPinchDistance = pinchDistance;
        }

        public void ResetView()
        {
            yaw = startYaw;
            pitch = startPitch;
            distance = startDistance;
        }

        private void UpdateCamera()
        {
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 offset = orbit * new Vector3(0f, 0f, -distance);
            transform.position = target.position + offset;
            transform.LookAt(target.position, Vector3.up);
        }
    }
}
