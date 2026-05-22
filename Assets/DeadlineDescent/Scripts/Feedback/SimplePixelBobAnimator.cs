using UnityEngine;

namespace DeadlineDescent
{
    public class SimplePixelBobAnimator : MonoBehaviour
    {
        public Transform visualRoot;
        public float idleBobAmount = 0.025f;
        public float walkBobAmount = 0.055f;
        public float idleFrequency = 2.5f;
        public float walkFrequency = 7f;
        public float movementThreshold = 0.01f;
        public bool alwaysFloat;

        private Vector3 baseLocalPosition;
        private Vector3 baseLocalScale;
        private Vector3 previousWorldPosition;
        private PlayerController playerController;
        private EnemyController enemyController;

        private void Awake()
        {
            if (visualRoot == null)
            {
                visualRoot = transform;
            }

            baseLocalPosition = visualRoot.localPosition;
            baseLocalScale = visualRoot.localScale;
            previousWorldPosition = transform.position;
            playerController = GetComponent<PlayerController>();
            enemyController = GetComponent<EnemyController>();
        }

        private void LateUpdate()
        {
            float movedDistance = (transform.position - previousWorldPosition).sqrMagnitude;
            bool isMoving = alwaysFloat || IsCharacterMoving() || movedDistance > movementThreshold * movementThreshold;
            float amount = isMoving ? walkBobAmount : idleBobAmount;
            float frequency = isMoving ? walkFrequency : idleFrequency;
            float bob = Mathf.Sin(Time.time * frequency) * amount;

            visualRoot.localPosition = baseLocalPosition + new Vector3(0f, bob, 0f);
            visualRoot.localScale = baseLocalScale * (1f + Mathf.Abs(bob) * 0.35f);
            previousWorldPosition = transform.position;
        }

        private bool IsCharacterMoving()
        {
            if (playerController != null)
            {
                return playerController.IsMoving;
            }

            return enemyController != null && enemyController.IsMoving;
        }
    }
}
