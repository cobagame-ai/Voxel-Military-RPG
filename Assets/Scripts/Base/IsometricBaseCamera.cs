using UnityEngine;

namespace VoxelMilitaryRPG.Base
{
    [RequireComponent(typeof(Camera))]
    public sealed class IsometricBaseCamera : MonoBehaviour
    {
        [SerializeField] private Vector3 focusPoint = Vector3.zero;
        [SerializeField, Min(5f)] private float distance = 24f;
        [SerializeField, Range(20f, 80f)] private float elevation = 48f;
        [SerializeField, Min(1f)] private float panSpeed = 0.08f;
        [SerializeField] private float minZoom = 12f;
        [SerializeField] private float maxZoom = 38f;

        private Vector2 previousPointer;
        private bool panning;

        private void LateUpdate()
        {
            HandlePointer();
            distance = Mathf.Clamp(distance - Input.mouseScrollDelta.y, minZoom, maxZoom);
            var rotation = Quaternion.Euler(elevation, 45f, 0f);
            transform.position = focusPoint - rotation * Vector3.forward * distance;
            transform.rotation = rotation;
        }

        private void HandlePointer()
        {
            if (Input.GetMouseButtonDown(1))
            {
                panning = true;
                previousPointer = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(1)) panning = false;
            if (panning && Input.GetMouseButton(1))
            {
                var current = (Vector2)Input.mousePosition;
                var delta = current - previousPointer;
                previousPointer = current;
                focusPoint += Quaternion.Euler(0f, 45f, 0f) * new Vector3(-delta.x, 0f, -delta.y) * panSpeed;
            }
        }
    }
}