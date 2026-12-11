using UnityEngine;

namespace WallShot
{
    // Two ordered geometric gates avoid trigger overlap and fast-trigger tunnelling.
    // Positions use the hoop convention: +Y up, +Z into the room.
    public sealed class ScoreDetector : MonoBehaviour
    {
        [SerializeField] Vector3 rimCenter = new(0, -.18f, .39f);
        [SerializeField, Min(.01f)] float rimInnerRadius = .225f;
        [SerializeField, Min(.01f)] float gateHalfSeparation = .15f;
        [SerializeField, Min(.1f)] float traversalTimeout = 1.5f;
        [SerializeField, Min(0)] float minimumDownwardSpeed = .05f;
        BallController controller;
        Basketball trackedBall;
        Vector3 previous;
        bool passedUpper;
        bool passedRim;
        float upperTime;

        public void Initialize(BallController source) => controller = source;

        public void ResetTracking()
        {
            trackedBall = null;
            previous = Vector3.zero;
            passedUpper = false;
            passedRim = false;
            upperTime = 0f;
        }

        void FixedUpdate()
        {
            var ball = controller ? controller.ActiveBall : null;
            if (!ball || ball.IsHeld || !ball.HasBeenThrown || ball.HasScored)
            {
                trackedBall = null;
                passedUpper = false;
                passedRim = false;
                return;
            }
            Vector3 current = transform.InverseTransformPoint(ball.PhysicsPosition) - rimCenter;
            if (trackedBall != ball)
            {
                trackedBall = ball;
                previous = current;
                passedUpper = false;
                passedRim = false;
                return;
            }
            // An upward rebound invalidates an incomplete downward traversal.
            if (current.y >= previous.y || ball.Velocity.y >= -minimumDownwardSpeed ||
                (passedUpper && Time.time - upperTime > traversalTimeout))
            {
                passedUpper = false;
                passedRim = false;
            }
            else
            {
                float clearance = rimInnerRadius - ball.Radius / Mathf.Abs(transform.lossyScale.x);
                if (CrossesHeight(previous, current, gateHalfSeparation))
                {
                    passedUpper = true;
                    passedRim = false;
                    upperTime = Time.time;
                }
                // Only the rim plane constrains horizontal clearance. Angled shots can
                // move sideways above and below the opening without touching the rim.
                if (passedUpper && CrossesHeight(previous, current, 0))
                {
                    passedRim = CrossesGate(previous, current, 0, clearance);
                    if (controller.LogShotDiagnostics)
                        Debug.Log(passedRim ? "Ball passed inside rim opening." :
                            "Ball crossed rim height outside scoring clearance.", this);
                }
                if (passedUpper && CrossesHeight(previous, current, -gateHalfSeparation))
                {
                    if (passedRim) controller.TryScore(ball);
                    passedUpper = false;
                    passedRim = false;
                }
            }
            previous = current;
        }

        static bool CrossesHeight(Vector3 from, Vector3 to, float height) =>
            from.y >= height && to.y < height;

        internal static bool CrossesGate(Vector3 from, Vector3 to, float height, float clearance)
        {
            if (clearance <= 0 || !CrossesHeight(from, to, height)) return false;
            Vector3 crossing = Vector3.Lerp(from, to, (from.y - height) / (from.y - to.y));
            return crossing.x * crossing.x + crossing.z * crossing.z <= clearance * clearance;
        }
    }
}
