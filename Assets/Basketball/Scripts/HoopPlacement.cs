using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace WallShot
{
    [RequireComponent(typeof(ARPlaneManager), typeof(ARRaycastManager), typeof(ARAnchorManager))]
    public sealed class HoopPlacement : MonoBehaviour
    {
        [SerializeField] GameObject hoopPrefab;
        [SerializeField] Camera arCamera;
        [SerializeField] BallController ballController;
        public bool HasHoop => anchor && hoopInstance && !resetting;
        public bool IsPlacing => placing;
        public string StatusMessage => placing || resetting || hasPlacementFeedback ? message :
            HasValidWall ? "Tap the wall to place the hoop." : "Move your device to scan a wall.";
        public bool HasValidWall
        {
            get
            {
                if (!planes || ARSession.state != ARSessionState.SessionTracking) return false;
                foreach (var plane in planes.trackables)
                    if (plane.alignment == PlaneAlignment.Vertical && !plane.subsumedBy &&
                        plane.trackingState == TrackingState.Tracking) return true;
                return false;
            }
        }
        public bool CanShoot => HasHoop && anchor.trackingState == TrackingState.Tracking &&
            ARSession.state == ARSessionState.SessionTracking;
        readonly List<ARRaycastHit> hits = new();
        readonly List<RaycastResult> uiHits = new();
        ARPlaneManager planes;
        ARRaycastManager rays;
        ARAnchorManager anchors;
        ARAnchor anchor;
        GameObject hoopInstance;
        bool resetting;
        float nextAnchorReleaseAt;
        int suppressInputThroughFrame = -1;
        bool placing, pressed;
        bool hasPlacementFeedback;
        int pointerId;
        Vector2 start;
        string message = "Move your device to scan a wall.";

        void Awake()
        {
            planes = GetComponent<ARPlaneManager>();
            rays = GetComponent<ARRaycastManager>();
            anchors = GetComponent<ARAnchorManager>();
            if (!hoopPrefab || !arCamera)
            {
                Debug.LogError("Hoop placement needs setup. Run Tools > AR Basketball > Setup Prototype.", this);
                enabled = false;
            }
        }

        void OnEnable() => planes.trackablesChanged.AddListener(PlanesChanged);
        void OnDisable()
        {
            CancelGesture();
            // A pending request may complete after the component is re-enabled.
            // Mark it for release so that it cannot create an unexpected hoop.
            if (placing)
            {
                resetting = true;
                message = "Releasing previous anchor. Wait for AR tracking.";
            }
            if (planes) planes.trackablesChanged.RemoveListener(PlanesChanged);
        }

        void PlanesChanged(ARTrackablesChangedEventArgs<ARPlane> changes)
        {
            foreach (var plane in changes.added)
            {
                if (HasHoop) HideSurface(plane);
                else if (!placing && !resetting && plane.alignment == PlaneAlignment.Vertical)
                {
                    hasPlacementFeedback = false;
                    message = "Tap the wall to place the hoop.";
                }
            }
        }

        static void HideSurface(ARPlane plane)
        {
            // Leave boundary updates and the prefab's MeshCollider active.
            if (plane.TryGetComponent<Renderer>(out var surface)) surface.forceRenderingOff = true;
        }

        void Update()
        {
            if (resetting)
            {
                if (!placing && Time.unscaledTime >= nextAnchorReleaseAt) TryFinishReset();
                return;
            }
            if (Time.frameCount <= suppressInputThroughFrame) return;
            if (placing) return;
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) { CancelGesture(); return; }
            var touch = Touchscreen.current?.primaryTouch;
            if (touch != null && (touch.press.isPressed || touch.press.wasReleasedThisFrame))
            {
                if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled)
                { CancelGesture(); return; }
                RouteGesture(touch.touchId.ReadValue(), touch.position.ReadValue(), touch.press.wasPressedThisFrame,
                    touch.press.wasReleasedThisFrame);
            }
            else if (mouse != null)
                RouteGesture(-1, mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame,
                    mouse.leftButton.wasReleasedThisFrame);
        }

        void CancelGesture()
        {
            pressed = false;
            if (ballController) ballController.CancelGesture();
        }

        public void CancelCurrentGesture()
        {
            CancelGesture();
            suppressInputThroughFrame = Time.frameCount;
        }

        public void ResetShotState()
        {
            CancelCurrentGesture();
            if (hoopInstance && hoopInstance.TryGetComponent<ScoreDetector>(out var detector))
                detector.ResetTracking();
        }

        public void ResetPlacement()
        {
            ResetShotState();
            resetting = true;
            if (hoopInstance)
            {
                hoopInstance.SetActive(false);
                Destroy(hoopInstance);
                hoopInstance = null;
            }
            if (planes)
                foreach (var plane in planes.trackables)
                    if (plane.TryGetComponent<Renderer>(out var surface)) surface.forceRenderingOff = false;
            hasPlacementFeedback = false;
            message = "Releasing previous anchor. Wait for AR tracking.";
            nextAnchorReleaseAt = 0f;
            if (!placing) TryFinishReset();
        }

        void TryFinishReset()
        {
            nextAnchorReleaseAt = Time.unscaledTime + .5f;
            // Keep the anchor reference until the provider accepts removal.
            if (anchor)
            {
                if (!anchors || !anchors.isActiveAndEnabled || anchors.subsystem == null ||
                    !anchors.subsystem.running || !anchors.TryRemoveAnchor(anchor)) return;
                // ARAnchorManager removes the trackable GameObject when the
                // provider reports its removal on the next tracking update.
                anchor = null;
            }
            resetting = false;
            message = "Move your device to scan a wall.";
            CancelCurrentGesture();
        }

        void OnApplicationFocus(bool focused) { if (!focused) CancelGesture(); }

        void RouteGesture(int id, Vector2 position, bool down, bool up)
        {
            if (anchor)
            {
                if (ballController) ballController.Gesture(id, position, down, up, OverUI(position));
                return;
            }
            Gesture(id, position, down, up);
        }

        bool OverUI(Vector2 position)
        {
            var events = EventSystem.current;
            if (!events) return false;
            events.RaycastAll(new PointerEventData(events) { position = position }, uiHits);
            return uiHits.Exists(hit => hit.module is GraphicRaycaster);
        }

        void Gesture(int id, Vector2 position, bool down, bool up)
        {
            if (down)
            {
                start = position;
                pointerId = id;
                pressed = !OverUI(position);
            }
            if (!pressed) return;
            if (pointerId != id || Vector2.Distance(start, position) > .025f * Mathf.Min(Screen.width, Screen.height))
            { pressed = false; return; }
            if (!up) return;
            pressed = false;
            if (!OverUI(position)) Place(position);
        }

        async void Place(Vector2 position)
        {
            hasPlacementFeedback = true;
            if (ARSession.state != ARSessionState.SessionTracking || rays.subsystem == null || !rays.subsystem.running)
            { message = "Waiting for AR tracking. Move slowly across a wall."; return; }
            if (anchors.subsystem == null || !anchors.subsystem.running)
            { message = "Anchors unavailable. Check the active XR provider."; return; }
            if (rays.Raycast(position, hits, TrackableType.PlaneWithinPolygon))
            foreach (var hit in hits)
            {
                var plane = planes.GetPlane(hit.trackableId);
                if (!plane || plane.subsumedBy || plane.alignment != PlaneAlignment.Vertical ||
                    plane.trackingState != TrackingState.Tracking) continue;
                Vector3 front = Vector3.ProjectOnPlane(plane.normal, Vector3.up);
                if (front.sqrMagnitude < .01f) continue;
                if (Vector3.Dot(front, arCamera.transform.position - hit.pose.position) < 0) front = -front;
                var pose = new Pose(hit.pose.position, Quaternion.LookRotation(front, Vector3.up));
                placing = true;
                message = "Anchoring hoop...";
                try
                {
                    var result = await anchors.TryAddAnchorAsync(pose);
                    if (!result.status.IsSuccess() || !result.value)
                    { message = "Anchor failed. Scan the wall and tap again."; return; }
                    if (!this)
                    { Destroy(result.value.gameObject); return; }
                    anchor = result.value;
                    // A reset can arrive while asynchronous anchor creation is pending.
                    if (resetting || !isActiveAndEnabled)
                    {
                        resetting = true;
                        return;
                    }
                    hoopInstance = Instantiate(hoopPrefab, anchor.transform, false);
                    if (hoopInstance.TryGetComponent<ScoreDetector>(out var detector)) detector.Initialize(ballController);
                    foreach (var tracked in planes.trackables) HideSurface(tracked);
                    message = "Hoop anchored. Swipe upward or drag upward with the left mouse button to shoot.";
                }
                catch (Exception error)
                {
                    Debug.LogWarning(error.Message);
                    // A prefab/initialization failure can happen after anchor creation.
                    // Release that anchor before accepting another placement attempt.
                    ResetPlacement();
                }
                finally { placing = false; }
                return;
            }
            message = "No tracked wall at that point. Scan and tap inside a wall.";
        }

    }
}
