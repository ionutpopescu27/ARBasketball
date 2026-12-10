using UnityEngine;

namespace WallShot
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class Basketball : MonoBehaviour
    {
        Rigidbody body;
        public bool IsHeld { get; private set; }

        void Awake() => body = GetComponent<Rigidbody>();

        public void Hold()
        {
            IsHeld = true;
            body.isKinematic = true;
            body.detectCollisions = false;
            body.useGravity = false;
        }

        public void Follow(Transform cameraTransform, Vector3 offset)
        {
            transform.SetPositionAndRotation(cameraTransform.TransformPoint(offset), cameraTransform.rotation);
        }

        public void Launch(Vector3 velocity)
        {
            IsHeld = false;
            body.isKinematic = false;
            body.useGravity = true;
            body.detectCollisions = true;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.linearVelocity = velocity;
            body.angularVelocity = Vector3.zero;
        }
    }
}
