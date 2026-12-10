# AR Basketball: Wall Shot

A portrait mobile AR basketball prototype for Android, iOS and Windows Editor XR Simulation. Stages 1 and 2 let you scan a wall, anchor a hoop and throw a basketball using an upward swipe. The planned game adds upward swipe shots and a 60-second scoring round.

## Project audit

Unity 6000.3.30f1, URP 17.3.0, AR Foundation / ARCore / ARKit 6.5.0, XR Management 4.6.1, XR Interaction Toolkit 3.5.1, Input System 1.20.1, uGUI 2.0.0 and XR Simulation Environments 2.1.1. The project selects the Input System and includes the ARCore, ARKit and Simulation loader assets. The selected simulation environment is LivingRoom_18ftx13ft.

BasketballAR has the template AR Session, Directional Light, EventSystem, UI, XR Origin, rig camera, object spawner and screen-space interactor. The rig has plane, raycast and anchor managers. Its scene override requests vertical detection and references ARFeatheredOcclusionPlane. That prefab has a non-trigger MeshCollider, and AR Foundation's plane mesh visualizer supplies the mesh as the boundary changes. The basketball folders initially contained the development scene and no game scripts or models. The build list points to SampleScene. Open BasketballAR directly for Editor tests.

## Set up Stages 1 and 2

1. Open this project in Unity 6000.3.30f1. Exit Play mode. Choose **Assets > Refresh** and wait for script compilation.
2. In the Project window, double-click **Assets > Basketball > Scenes > BasketballAR**. Save any edits you want to keep. Setup saves this scene.
3. Choose **Tools > AR Basketball > Setup Prototype**. Look for “BasketballAR saved” in **Window > General > Console**.
4. In the Hierarchy select **XR Origin (AR Rig)**. Its **Hoop Placement** component should reference **WallHoop** and **Main Camera**. Setup reuses the managers and EventSystem and deactivates the template UI, Object Spawner and Screen Space Ray Interactor in this scene. This removes the onboarding, object picker and sample interaction gestures. Repeating setup reuses the prefab, material and component.

## XR Simulation acceptance test

1. In **Edit > Project Settings > XR Plug-in Management**, select the desktop platform tab and verify **XR Simulation** is enabled. In **Window > XR > AR Foundation > XR Environment**, check the living room if the simulated background is missing.
2. Choose the **Game** tab, optionally select a portrait aspect ratio such as 9:16, and press **Play**. Look for the scanning instruction.
3. Hold the right mouse button and slowly look across a nearby wall. Use W/S to move forward/back, A/D sideways and Q/E down/up. Wait for the wall-detected message. Release the right button.
4. Left-click the floor or an area outside a detected polygon. Expect feedback that no tracked wall was hit. Dragging across the screen should also leave the wall empty.
5. Left-click within a detected vertical surface. On a device, tap with one finger. Expect a single white backboard facing you, an orange bracket and a level, open rim projecting into the room. A successful anchor changes the message and hides plane rendering. The managers and wall colliders stay active.
6. Move sideways and inspect from an angle. The hoop should stay at the selected point. Click again to check that a second hoop does not appear. Stop and re-enter Play mode to test a different wall. If placement fails, read the status, scan again and retry.

## Implementation and limits

- **HoopPlacement.cs** handles tap filtering, polygon raycasts, tracked vertical-plane validation, orientation, asynchronous world anchor creation, status and plane visibility. Local +Y is world up. Local +Z points from the wall into the room toward the player at placement. The anchor holds the hoop within the current session.
- **Editor/BasketballSetup.cs** configures the development scene and generates **Prefabs/WallHoop.prefab** and **Materials/RimOrange.mat** under Assets/Basketball. The board uses the existing Lit White material. The board measures 1.00 × 0.65 m. The rim uses 32 short box segments around an approximately 0.45 m opening.
- Detection represents planar surfaces. Wall extent and pose depend on tracking quality. A tap checks the mounting point, so place away from wall edges. Stage 1 uses a simple safe-area status overlay. A net, scoring triggers, in-game repositioning and gameplay UI are deferred.
- Verification to date covers package APIs, project assets and standalone C# compilation against project references. Scene setup, Play mode tracking and physical-device behavior require interactive testing.

## Remaining stages

2. Completed in source. Hold a basketball relative to the camera and launch it with touch or a left-mouse swipe. Interactive acceptance testing pending.
3. Test wall, rim and backboard collisions, validate downward basket traversal and replace spent balls.
4. Add the timed round, feedback, score, restart and reposition controls.
5. Record FPS, frame time, first wall detection, placement time, shot outcomes and application-side release-to-launch timing. Physical input-to-display latency requires a separate device measurement. Collect tracking and user-test results during evaluation.

## Stage 2 setup and throwing test

Exit Play mode, refresh Assets, open BasketballAR and rerun **Tools > AR Basketball > Setup Prototype**. Setup adds a Ball Controller to XR Origin and assigns its Placement, AR Camera and Ball Prefab references. Hoop Placement receives the Ball Controller reference. It generates Basketball.prefab and BallBounce.physicMaterial and uses RimOrange for the ball. Existing generated assets are reused.

1. Enter Play mode and place the hoop using the Stage 1 procedure. Verify that placement produces one hoop and one held orange sphere, without launching it.
2. Hold right mouse and use WASD to move. The sphere should follow below the camera. Release right mouse before shooting.
3. Press left mouse in the Game view, drag upward at least 8% of its height and release. On a device, perform the same gesture with one finger. The sphere should leave the camera and follow a gravity arc.
4. Aim horizontally with the camera. Swipe diagonally upward to add sideways velocity. Compare a short, slow swipe with a longer, faster swipe. Launch speed stays between 4 and 10 m/s by default.
5. Try taps, downward swipes and very short drags. The held ball should remain available. Try starting a drag while navigating with right mouse, or pressing right mouse during a drag. Neither should throw.
6. During a shot, repeated swipes should have no effect. After six seconds the old ball is destroyed and a replacement appears. Repeat ten times and inspect the Hierarchy for one basketball at a time.
7. Switch focus away during a drag and return. Release without starting another drag. Expect no launch. Stop Play mode and confirm runtime balls disappear.
8. Check the Console for errors. Repeat placement on a second wall in a fresh Play session to check Stage 1 behavior.

**BallController.cs** owns holding, gesture interpretation and the six-second shot lifetime. **Basketball.cs** switches Rigidbody modes and applies launch velocity. HoopPlacement remains the sole pointer reader and routes gestures after anchoring. Touch takes precedence over mouse, pointer identity is checked, and UI raycasts reject gestures over uGUI. The status box is informational and accepts no input.

The held sphere is 0.24 m in diameter, 0.62 kg, orange, and has collisions disabled while held. Hold offset, minimum upward swipe, speed limits, upward component and shot lifetime are configurable on Ball Controller. Swipe distance is normalized by screen dimensions and speed uses elapsed gesture time. The camera's horizontal heading supplies forward aim, while the upward component provides an arc.

Stage 2 uses timeout replacement to support repeated throwing tests. Scoring, out-of-bounds replacement, collision tuning, a net, round state and reposition controls remain in later stages. Existing Stage 1 wall and hoop colliders may already produce bounces. Holding close to a wall can put the ball inside geometry at release and requires collision-focused testing in Stage 3.

All four basketball C# scripts passed standalone compilation using the installed Unity reference assemblies. Inspector-assigned fields produce expected unassigned-field warnings in that standalone check. The Editor setup menu, Play mode, touchscreen input and physical-device behavior have not been executed in this environment.
