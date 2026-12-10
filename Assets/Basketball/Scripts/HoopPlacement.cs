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
        public bool HasHoop => anchor != null;
        public bool CanShoot => anchor && anchor.trackingState == TrackingState.Tracking &&
            ARSession.state == ARSessionState.SessionTracking;
        readonly List<ARRaycastHit> hits = new();
        readonly List<RaycastResult> uiHits = new();
        ARPlaneManager planes;
        ARRaycastManager rays;
        ARAnchorManager anchors;
        ARAnchor anchor;
        bool placing, pressed;
        int pointerId;
        Vector2 start;
        string message = "Move slowly and scan a wall.";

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
            if (planes) planes.trackablesChanged.RemoveListener(PlanesChanged);
        }

        void PlanesChanged(ARTrackablesChangedEventArgs<ARPlane> changes)
        {
            foreach (var plane in changes.added)
            {
                if (anchor) HideSurface(plane);
                else if (!placing && plane.alignment == PlaneAlignment.Vertical)
                    message = "Wall detected. Tap or left-click inside its boundary.";
            }
        }

        static void HideSurface(ARPlane plane)
        {
            // Leave boundary updates and the prefab's MeshCollider active.
            if (plane.TryGetComponent<Renderer>(out var surface)) surface.forceRenderingOff = true;
        }

        void Update()
        {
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
                message = "Anchoring hoop…";
                try
                {
                    var result = await anchors.TryAddAnchorAsync(pose);
                    if (!result.status.IsSuccess() || !result.value)
                    { message = "Anchor failed. Scan the wall and tap again."; return; }
                    if (!this || !isActiveAndEnabled)
                    { Destroy(result.value.gameObject); return; }
                    anchor = result.value;
                    Instantiate(hoopPrefab, anchor.transform, false);
                    foreach (var tracked in planes.trackables) HideSurface(tracked);
                    message = "Hoop anchored. Swipe upward or drag upward with the left mouse button to shoot.";
                }
                catch (Exception error)
                {
                    Debug.LogWarning(error.Message);
                    message = "Placement unavailable. Check tracking and try again.";
                }
                finally { placing = false; }
                return;
            }
            message = "No tracked wall at that point. Scan and tap inside a wall.";
        }

        void OnGUI()
        {
            var safe = Screen.safeArea;
            var style = new GUIStyle(GUI.skin.box) { wordWrap = true, alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Mathf.RoundToInt(safe.width / 32), 16, 36) };
            GUI.Box(new Rect(safe.x + 8, Screen.height - safe.yMax + 8, safe.width - 16, style.fontSize * 3), message, style);
        }
    }
}
