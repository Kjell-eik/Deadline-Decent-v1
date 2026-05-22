using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        public Transform target;

        private Camera cameraComponent;
        private Rect bounds = new Rect(-8f, -4.5f, 16f, 9f);

        private void Awake()
        {
            cameraComponent = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            transform.position = GetClampedPosition(target.position);
        }

        public void SetBounds(Rect newBounds)
        {
            bounds = newBounds;
        }

        public void SnapToTarget()
        {
            if (target != null)
            {
                transform.position = GetClampedPosition(target.position);
            }
        }

        private Vector3 GetClampedPosition(Vector3 desired)
        {
            float verticalExtent = cameraComponent.orthographicSize;
            float horizontalExtent = verticalExtent * cameraComponent.aspect;

            float minX = bounds.xMin + horizontalExtent;
            float maxX = bounds.xMax - horizontalExtent;
            float minY = bounds.yMin + verticalExtent;
            float maxY = bounds.yMax - verticalExtent;

            if (minX > maxX)
            {
                minX = maxX = bounds.center.x;
            }

            if (minY > maxY)
            {
                minY = maxY = bounds.center.y;
            }

            return new Vector3(
                Mathf.Clamp(desired.x, minX, maxX),
                Mathf.Clamp(desired.y, minY, maxY),
                transform.position.z);
        }
    }
}
