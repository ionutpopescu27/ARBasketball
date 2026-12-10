using UnityEngine;

namespace WallShot
{
    public sealed class BallController : MonoBehaviour
    {
        [SerializeField] HoopPlacement placement;
        [SerializeField] Camera arCamera;
        [SerializeField] Basketball ballPrefab;
        [SerializeField] Vector3 heldOffset = new(0, -.22f, .65f);
        [SerializeField, Range(.02f, .5f)] float minimumSwipeDistance = .08f;
        [SerializeField, Min(.1f)] float minimumSpeed = 4f;
        [SerializeField, Min(.1f)] float maximumSpeed = 10f;
        [SerializeField, Min(0)] float upwardComponent = .65f;
        [SerializeField, Min(.1f)] float shotLifetime = 6f;
        Basketball ball;
        Vector2 start;
        double startedAt;
        float expiresAt;
        int pointerId;
        bool dragging;

        void Awake()
        {
            if (!placement || !arCamera || !ballPrefab)
            {
                Debug.LogError("Ball Controller needs setup. Run Tools > AR Basketball > Setup Prototype.", this);
                enabled = false;
            }
        }

        void Update()
        {
            if (!placement.HasHoop) { ClearBall(); return; }
            if (!ball)
            {
                ball = Instantiate(ballPrefab);
                ball.Hold();
            }
            if (!ball.IsHeld && Time.time >= expiresAt) ClearBall();
            if (!placement.CanShoot) CancelGesture();
        }

        void LateUpdate()
        {
            if (ball && ball.IsHeld) ball.Follow(arCamera.transform, heldOffset);
        }

        public void CancelGesture() => dragging = false;

        // HoopPlacement routes the same pointer stream used for placement.
        public void Gesture(int id, Vector2 position, bool down, bool up, bool overUI)
        {
            if (!enabled || !ball || !ball.IsHeld || !placement.CanShoot)
            { CancelGesture(); return; }
            if (down)
            {
                start = position;
                pointerId = id;
                startedAt = Time.unscaledTimeAsDouble;
                dragging = !overUI;
            }
            if (!dragging) return;
            if (id != pointerId || overUI) { CancelGesture(); return; }
            if (!up) return;
            dragging = false;
            Vector2 swipe = position - start;
            swipe = new Vector2(swipe.x / Screen.width, swipe.y / Screen.height);
            if (swipe.y < minimumSwipeDistance) return;
            float duration = Mathf.Max(.05f, (float)(Time.unscaledTimeAsDouble - startedAt));
            float strength = Mathf.Clamp01(swipe.magnitude * 1.5f + swipe.magnitude / duration * .15f);
            float speed = Mathf.Lerp(minimumSpeed, Mathf.Max(minimumSpeed, maximumSpeed), strength);
            Vector3 forward = Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward = Vector3.ProjectOnPlane(arCamera.transform.up, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 direction = forward + right * Mathf.Clamp(swipe.x / swipe.y, -1f, 1f)
                + Vector3.up * (upwardComponent + Mathf.Clamp01(swipe.y) * .5f);
            ball.Launch(direction.normalized * speed);
            expiresAt = Time.time + shotLifetime;
        }

        void ClearBall()
        {
            CancelGesture();
            if (ball) Destroy(ball.gameObject);
            ball = null;
        }

        void OnDisable() => ClearBall();
        void OnApplicationFocus(bool focused) { if (!focused) CancelGesture(); }
    }
}
