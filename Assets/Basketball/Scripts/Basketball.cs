using UnityEngine;

namespace WallShot
{
    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class Basketball : MonoBehaviour
    {
        Rigidbody body;
        public bool IsHeld { get; private set; }
        public bool HasBeenThrown { get; private set; }
        public bool HasScored { get; private set; }
        public Vector3 PhysicsPosition => body.position;
        public Vector3 Velocity => body.linearVelocity;
        public float Radius => GetComponent<SphereCollider>().radius *
            Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z);

        void Awake() => body = GetComponent<Rigidbody>();

        public void Hold()
        {
            IsHeld = true;
            HasBeenThrown = false;
            HasScored = false;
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
            HasBeenThrown = true;
            body.isKinematic = false;
            body.useGravity = true;
            body.detectCollisions = true;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.linearVelocity = velocity;
            body.angularVelocity = Vector3.zero;
        }

        public bool TryMarkScored()
        {
            if (IsHeld || !HasBeenThrown || HasScored) return false;
            HasScored = true;
            return true;
        }
    }
}
