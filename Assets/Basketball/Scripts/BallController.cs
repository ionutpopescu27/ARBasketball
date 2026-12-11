using System;
using UnityEngine;

namespace WallShot
{
    public sealed class BallController : MonoBehaviour
    {
        [SerializeField] HoopPlacement placement;
        [SerializeField] Camera arCamera;
        [SerializeField] Basketball ballPrefab;
        [SerializeField] GameManager gameManager;
        public bool IsReady => isActiveAndEnabled && ball && ball.IsHeld;
        [SerializeField] Vector3 heldOffset = new(0, -.22f, .65f);
        [SerializeField, Range(.02f, .5f)] float minimumSwipeDistance = .08f;
        [SerializeField, Min(.1f)] float minimumSpeed = 4f;
        [SerializeField, Min(.1f)] float maximumSpeed = 10f;
        [SerializeField, Min(0)] float upwardComponent = .65f;
        [SerializeField, Min(.1f)] float shotLifetime = 6f;
        [SerializeField, Min(1f)] float maximumShotDistance = 15f;
        [SerializeField, Min(1f)] float maximumFallBelowLaunch = 4f;
        [SerializeField] LayerMask launchCollisionMask = ~0;
        [SerializeField] bool logShotDiagnostics = true;
        public bool LogShotDiagnostics => logShotDiagnostics;
        int shotNumber;
        public event Action<Basketball> BasketScored;
        public Basketball ActiveBall => ball;
        Vector3 launchPosition;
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
            if (!placement.HasHoop || (gameManager && !gameManager.CanSpawnBall)) { ClearBall(); return; }
            if (!PrepareBall()) return;
            if (!ball.IsHeld)
            {
                if (Time.time >= expiresAt) EndMiss("shot timeout");
                else if (ball.PhysicsPosition.y < launchPosition.y - maximumFallBelowLaunch)
                    EndMiss("fell below playable area");
                else if (Vector3.Distance(ball.PhysicsPosition, launchPosition) > maximumShotDistance)
                    EndMiss("left playable area");
            }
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
            if (!enabled || !ball || !ball.IsHeld || !placement.CanShoot ||
                (gameManager && !gameManager.IsPlaying))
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
            // Held balls ignore collisions. Reject release inside a wall or backboard.
            Vector3 releasePosition = arCamera.transform.TransformPoint(heldOffset);
            Vector3 releaseOffset = releasePosition - arCamera.transform.position;
            // Also sweep to the held position. An endpoint check alone can miss a
            // thin wall when the ball is already being held on its far side.
            bool blockedPath = releaseOffset.sqrMagnitude > .0001f &&
                Physics.SphereCast(arCamera.transform.position, ball.Radius, releaseOffset.normalized,
                    out _, releaseOffset.magnitude, launchCollisionMask, QueryTriggerInteraction.Ignore);
            if (blockedPath || Physics.CheckSphere(releasePosition, ball.Radius, launchCollisionMask, QueryTriggerInteraction.Ignore))
            {
                const string warning = "Ball path blocked. Step back from the wall or hoop and try again.";
                Debug.Log(warning, this);
                if (gameManager) gameManager.ShowShotFeedback(warning);
                return;
            }
            float duration = Mathf.Max(.05f, (float)(Time.unscaledTimeAsDouble - startedAt));
            float strength = Mathf.Clamp01(swipe.magnitude * 1.5f + swipe.magnitude / duration * .15f);
            float speed = Mathf.Lerp(minimumSpeed, Mathf.Max(minimumSpeed, maximumSpeed), strength);
            Vector3 forward = Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < .01f) forward = Vector3.ProjectOnPlane(arCamera.transform.up, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 direction = forward + right * Mathf.Clamp(swipe.x / swipe.y, -1f, 1f)
                + Vector3.up * (upwardComponent + Mathf.Clamp01(swipe.y) * .5f);
            ball.Follow(arCamera.transform, heldOffset);
            launchPosition = releasePosition;
            ball.Launch(direction.normalized * speed);
            shotNumber++;
            if (logShotDiagnostics) Debug.Log($"Shot #{shotNumber} launched.", this);
            expiresAt = Time.time + shotLifetime;
        }

        void EndMiss(string reason)
        {
            if (logShotDiagnostics) Debug.Log($"Shot #{shotNumber} ended without a basket ({reason}).", this);
            ClearBall();
        }

        void ClearBall()
        {
            CancelGesture();
            if (ball)
            {
                ball.gameObject.SetActive(false);
                Destroy(ball.gameObject);
            }
            ball = null;
        }

        public void StopGameplay() => ClearBall();

        public void ResetRound()
        {
            ClearBall();
            shotNumber = 0;
            expiresAt = 0f;
            startedAt = 0;
            pointerId = 0;
            start = Vector2.zero;
            launchPosition = Vector3.zero;
        }

        public bool PrepareBall()
        {
            if (!isActiveAndEnabled || !placement || !placement.HasHoop || !arCamera || !ballPrefab ||
                (gameManager && !gameManager.CanSpawnBall)) return false;
            if (!ball)
            {
                ball = Instantiate(ballPrefab);
                ball.Hold();
                ball.Follow(arCamera.transform, heldOffset);
            }
            return true;
        }

        public bool TryScore(Basketball candidate)
        {
            if (!isActiveAndEnabled || !placement.HasHoop || (gameManager && !gameManager.IsPlaying) || !candidate ||
                candidate != ball || !candidate.TryMarkScored()) return false;
            Debug.Log($"Basket! +1 (shot #{shotNumber})", this);
            // Remove this shot before notifying listeners. Replacement is created next Update.
            ClearBall();
            BasketScored?.Invoke(candidate);
            return true;
        }

        void OnDisable() => ClearBall();
        void OnApplicationFocus(bool focused) { if (!focused) CancelGesture(); }
    }
}
