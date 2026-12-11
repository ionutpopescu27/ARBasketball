# AR Basketball: Wall Shot
## Phase II technical report source

Author, institution, course, supervisor and submission date remain to be supplied.

This report describes the saved functional prototype. Source implementation, static verification and observed runtime evidence are distinguished in Chapter 10. Physical iPhone 14 Pro testing is pending.

## 1. Introduction and project objectives

AR Basketball: Wall Shot is a single-player mobile augmented reality application developed as a university functional prototype. It combines a view of the surrounding environment with a virtual basketball hoop and a physically simulated ball. The player selects a detected wall, places the hoop and attempts baskets during a timed round.

The educational objective is to demonstrate spatial tracking, virtual object placement, gesture-based interaction and interactions between virtual objects and a representation of the physical environment. The implemented scenario includes scanning, placement, shooting, scoring, ball replacement, game over, restart and repositioning.

| Phase II requirement | Actual implementation | Source evidence and verification status |
| --- | --- | --- |
| AR scene and tracking configuration | AR Session, XR Origin, tracked camera and vertical plane detection, with provider configuration for ARKit, ARCore and XR Simulation | BasketballAR scene and XR settings reviewed statically. Physical tracking awaits device testing. |
| Placement of virtual objects in the real environment | A tap selects a tracked vertical-plane boundary and places a player-facing hoop under an AR anchor | HoopPlacement.Place and ARAnchorManager.TryAddAnchorAsync implemented and inspected. Real-wall placement awaits iPhone evidence. |
| Core mechanics | Physical throws, valid-basket checks, one point per basket, replacement balls and a 60-second round | Basketball, ScoreDetector, BallController and GameManager implemented. Basket/miss logs reported during simulation testing. |
| User-virtual object interaction | Touch tap placement, upward swipe throwing and UI buttons for replay and reposition | HoopPlacement.Gesture, BallController.Gesture and GameUI button handlers inspected. Touch awaits device testing. |
| Virtual-real interaction | A dynamic ball collides with detected vertical-plane mesh geometry | Existing ARFeatheredOcclusionPlane MeshCollider reused. Real-wall collision behavior awaits device testing. |
| Visual, audio or haptic feedback | Context instructions, immediate score display, temporary placement/basket messages and final score | GameUI.Refresh and ShowFeedback implemented with visual feedback. Full display acceptance remains pending. |
| One complete end-to-end scenario | A round connects scanning through restart or reposition without scene reload | State and event integration reviewed. A recorded complete physical-device session remains pending. |

**Screenshot suggestion R1.** Capture the application running over a real wall, with the hoop, basketball and score visible. Capture is pending iPhone deployment.

## 2. Game concept, target audience and core mechanics

The game uses a wall-mounted basket as a spatial target. An upward swipe launches a ball from a held position in front of the camera. Swipe length, speed and horizontal direction influence the initial velocity. Unity physics then determines the trajectory and contacts.

The proposed target audience is casual mobile players and students learning about AR interaction. This audience description expresses design intent. No user study has established audience suitability.

A valid downward basket awards one point. The round lasts 60 seconds by default. After expiry the player can retain the current hoop through Play Again or return to scanning through Reposition Hoop.

## 3. Development environment and technologies used

Development takes place on Windows with Visual Studio Code and Unity Editor XR Simulation. The selected simulation environment is LivingRoom_18ftx13ft.

| Technology | Actual project version or role |
| --- | --- |
| Unity Editor | 6000.3.30f1 |
| AR Foundation | 6.5.0 |
| Apple ARKit XR Plugin | 6.5.0 |
| Google ARCore XR Plugin | 6.5.0 |
| XR Interaction Toolkit | 3.5.1 |
| Input System | 1.20.1 |
| XR Management | 4.6.1 |
| Universal Render Pipeline | 17.3.0 |
| Unity UI and TextMeshPro | uGUI 2.0.0 with installed TMP resources |
| Simulation environment content | 2.1.1 |
| Version control | Git with Git LFS |

The startup scene is Assets/Basketball/Scenes/BasketballAR.unity. The shared build list enables this scene first and retains SampleScene as disabled. WallHoop.prefab, Basketball.prefab, RimOrange.mat and BallBounce.physicMaterial are saved project assets.

BasketballSetup and BasketballUISetup provide the Editor menu Tools > AR Basketball > Setup Prototype. They generate or repair references and named objects. The saved scene supports routine fresh clones directly. These utilities reside in an Editor folder.

```mermaid
flowchart TD
    AR["AR Foundation tracking, planes, raycasts and anchors"] --> P["HoopPlacement"]
    P --> C["BallController"]
    P --> S["ScoreDetector on placed hoop"]
    C --> B["Basketball and Rigidbody"]
    S -->|TryScore| C
    C -->|BasketScored| G["GameManager"]
    G -->|Changed and FeedbackRequested| U["GameUI"]
    U -->|Replay and reposition requests| G
    G -->|Stop or reset balls| C
```

**Screenshot suggestion R2.** Capture the BasketballAR Hierarchy and the XR Origin Inspector, showing the AR managers and gameplay components. Label this as an Editor configuration image.

## 4. AR scene and tracking configuration

The scene contains one AR Session and one XR Origin. The camera uses ARCameraManager, ARCameraBackground and the Input System Tracked Pose Driver. The configured URP renderer includes an active ARBackgroundRendererFeature to composite the camera image with virtual content.

ARPlaneManager requests vertical planes. An AR plane is an estimated planar region whose pose and boundary can change as tracking improves. HoopPlacement.HasValidWall checks for a tracked vertical plane that has not been subsumed by another plane.

ARKit supplies tracking on iOS, ARCore is configured for Android, and XR Simulation supplies the Windows Editor environment. HoopPlacement checks ARSession.state and subsystem availability before placement. Shooting also requires a tracked anchor. During temporary tracking loss, instructions change while the round clock continues.

**Screenshot suggestion R3.** Capture scanning instructions and a visible detected wall boundary before placement. Record whether the image comes from XR Simulation or the iPhone.

## 5. Virtual object placement

HoopPlacement.Update reads the primary touch or the left mouse pointer. Gesture tracks the pointer identifier and rejects UI interaction and excessive movement during a placement tap. OverUI uses the existing EventSystem and UI raycast results.

Place calls ARRaycastManager.Raycast with TrackableType.PlaneWithinPolygon. A hit is accepted when its plane is vertical, tracked and not subsumed. The hit point supplies the mounting position.

Orientation is calculated from the plane normal projected onto the horizontal plane. The direction is flipped toward the camera when necessary, and Quaternion.LookRotation uses world up. The hoop convention defines local +Y upward and local +Z outward into the room. This keeps the rim horizontal and the board facing the player at placement.

ARAnchorManager.TryAddAnchorAsync creates a session anchor at the selected pose. The hoop is instantiated as its child after success. This anchor supplies a tracked reference for the hoop as the camera moves. Stability depends on provider tracking and requires device evaluation.

After placement, renderer.forceRenderingOff hides detected-plane surfaces while tracking and mesh collision updates continue. ResetPlacement restores visualization and requests anchor removal through TryRemoveAnchor. TryFinishReset retries temporarily unavailable removal before another placement is accepted.

**Screenshot suggestion R4.** Capture the placed hoop from the front and from an oblique angle, demonstrating orientation and its position relative to the wall.

## 6. Basketball physics and gameplay implementation

### Physical ball and contacts

Basketball.prefab combines a sphere mesh, SphereCollider and Rigidbody. Its saved diameter is 0.24 m and its mass is 0.62 kg. BallBounce uses 0.55 bounciness and 0.5 static/dynamic friction.

Basketball.Hold disables gravity and collision participation and makes the Rigidbody kinematic. BallController.LateUpdate calls Follow to maintain the camera-relative offset, currently (0, -0.22, 0.65) m. Launch makes the body dynamic, enables gravity and contacts, selects ContinuousDynamic collision detection and assigns linearVelocity.

The backboard measures approximately 1.0 by 0.65 m. The rim uses 32 short box segments around an approximately 0.45 m opening, with separate board and support colliders. The detected wall uses the existing non-trigger MeshCollider on ARFeatheredOcclusionPlane. AR Foundation updates its mesh from the plane boundary.

The launch path checks for solid overlap at the release position. Ball motion under gravity follows from its initial velocity and physics contacts. Collision accuracy at high speeds remains a test item.

### Basket validation and replacement

ScoreDetector.FixedUpdate compares successive ball-center positions in hoop-local coordinates. CrossesHeight identifies ordered level crossings, and CrossesGate interpolates the rim-plane crossing between physics samples. Validation requires an upper-level crossing, passage through the rim opening with clearance for the ball radius, and a lower-level crossing. The levels are 0.15 m above and below the rim center. An incomplete traversal expires after 1.5 seconds, and upward motion invalidates it.

The ball must have been thrown and remain unscored. Basketball.TryMarkScored and BallController.TryScore restrict scoring to the active ball once. Horizontal clearance is evaluated at the rim plane, allowing an angled downward pass. Successful scoring emits BasketScored for the existing GameManager.

BallController clears a shot after a basket, its six-second timeout, a fall more than four meters below launch height, or travel more than fifteen meters from launch. ClearBall deactivates the old object immediately and schedules destruction. PrepareBall supplies one replacement on a subsequent update, and another press is required to launch it.

**Screenshot suggestion R5.** Capture an Editor view of the open rim and segmented colliders. Pair it with a short recording of an actual successful downward shot.

### Round state and timer

GameManager owns the three explicit states. BeginRound starts the configurable 60-second deadline after a tracked hoop and ready ball exist. RemainingTime supplies the UI countdown. IsPlaying checks both state and unscaled time, so score and shooting requests are rejected at expiry.

```mermaid
stateDiagram-v2
    [*] --> Scanning
    Scanning --> Playing: Tracked hoop and held ball ready
    Playing --> GameOver: Round deadline reached
    Playing --> Scanning: Reposition Hoop
    GameOver --> Playing: Play Again with tracked hoop
    GameOver --> Scanning: Reposition or missing hoop
    GameOver --> GameOver: Retained hoop awaiting tracking
```

PlayAgain resets score, deadline, ball and traversal state while preserving a valid tracked hoop and anchor. RepositionHoop stops the round, clears the ball and invokes placement cleanup. Neither operation reloads the scene. The direct GameOver-to-Playing diagram transition includes the method's brief internal reset through Scanning.

## 7. User interaction and real-virtual interaction

BallController.Gesture normalizes the swipe displacement by screen width and height. The minimum upward displacement is 8% of screen height. Swipe distance and duration determine launch strength, with saved speed limits of 4-10 m/s. Camera horizontal heading supplies forward aim, horizontal swipe supplies lateral direction, and an upward component creates an arc.

HoopPlacement owns the pointer stream throughout placement and shooting. Touch has precedence over mouse input. Right mouse cancels gameplay gestures and remains available for simulation navigation. UI raycasts, pointer identity checks and gesture cancellation during restart/reposition reduce unintended actions.

Real-virtual interaction occurs through the tracked coordinate system and detected wall mesh. The player chooses a real surface for virtual placement and the ball responds to its estimated geometry. Collision coverage follows detected vertical-plane boundaries. Floor interaction and arbitrary-object recognition remain outside the implemented plane-based representation.

## 8. User interface and feedback

GameUI.Refresh displays score, remaining time as MM:SS, state-dependent instructions and the final-score panel. GameManager.Changed updates score/state presentation, and FeedbackRequested invokes GameUI.ShowFeedback.

Visual messages include Hoop placed!, New round! and Basket! +1. Feedback lasts 1.5 seconds by default. The existing EventSystem handles Play Again and Reposition Hoop. Listeners are added on enable and removed on disable.

The Canvas uses Scale With Screen Size with a 720 by 1280 reference resolution. GameUI.LateUpdate maps its safe-area root to Screen.safeArea. Portrait orientation is saved in Player Settings.

**Screenshot suggestion R6.** Capture gameplay score/time, temporary basket feedback and the game-over panel with its replay/reposition controls. Verify readability on the iPhone before selecting final images.

## 9. Complete end-to-end gameplay scenario

The intended demonstration begins with scanning and score zero while the timer waits. The player taps a detected wall, receives a ball after successful anchoring and begins the round. An upward swipe launches a shot. A wall/hoop contact or a downward basket supplies interaction evidence, followed by another ball. The timer expires and the final score appears. Play Again retains the hoop, while Reposition Hoop returns to scanning for another placement.

```mermaid
flowchart TD
    A["Scan a vertical wall"] --> B["Tap and create anchor"]
    B --> C["Place hoop and prepare ball"]
    C --> D["Start timed round"]
    D --> E["Swipe and simulate shot"]
    E --> F{"Valid downward basket?"}
    F -->|Yes| G["Add one point and show feedback"]
    F -->|No| H["Resolve miss by timeout or bounds"]
    G --> I{"Round time remains?"}
    H --> I
    I -->|Yes| J["Prepare next ball"]
    J --> E
    I -->|No| K["Game over and final score"]
    K --> L{"Player choice"}
    L -->|Play Again| D
    L -->|Reposition Hoop| A
```

The deadline can interrupt an active shot immediately. The flowchart summarizes the normal loop, and the saved state logic enforces expiry independently of shot completion. The live demonstration procedure is provided in [DEMONSTRATION_GUIDE.md](DEMONSTRATION_GUIDE.md).

## 10. Testing and current limitations

### Evidence available at preparation time

| Category | Current evidence |
| --- | --- |
| Implemented functionality | Source and saved assets cover the complete scenario, UI and provider configuration. Implementation is distinct from observed runtime success. |
| Static inspection | Package versions, startup scene, serialized references, metadata, input paths, state/event integration and iOS settings reviewed. |
| Standalone verification recorded previously | Runtime/Editor C# compilation, a runtime check with iOS symbols, seven scoring geometry checks and 54 isolated round-lifecycle checks passed. These checks used references or simulated collaborators. |
| XR Simulation observation | The developer reported successful-basket and missed-shot Console logs. A complete recorded acceptance run for all 18 checklist items has not been supplied. |
| Physical iPhone testing | Pending. Native build, signing, camera permission, real tracking, touch, collisions, UI safe areas and repeated sessions await results. |
| Performance and user evaluation | No measured FPS, tracking error, latency or user-study results are available. |

The manual checklist is [TESTING.md](TESTING.md). The iOS workflow is [IOS_BUILD_GUIDE.md](IOS_BUILD_GUIDE.md). Windows development uses XR Simulation. A friend will clone the Git/LFS repository on a Mac, install Unity 6000.3.30f1 with iOS Build Support, select an iOS profile and export the Xcode project. The installed ARKit version requires Xcode 26.0 or newer. Xcode performs signing and USB deployment with a Personal Team or available developer team.

The saved iOS configuration specifies Device SDK, ARM64, IL2CPP, Metal, Portrait, minimum iOS 15.0 and camera usage text. ARKit and Android ARCore support are configured through the same AR Foundation gameplay interfaces. Hardware compatibility remains subject to deployment and testing.

### Physical-device results - PENDING, COMPLETE AFTER IPHONE TESTING

| Information to record | Current entry |
| --- | --- |
| Test date and tester | Pending |
| Repository commit tested | Pending |
| Mac model, macOS and Xcode version | Pending |
| iPhone model and installed iOS | iPhone 14 Pro planned. Exact iOS pending |
| Native build and installation result | Pending |
| Permission, tracking and wall placement | Pending |
| Touch shooting, wall/hoop collision and scoring | Pending |
| Full timer, game over, restart and reposition | Pending |
| Safe-area presentation and repeated sessions | Pending |
| Screenshot/video evidence identifiers | Pending |
| Observed failures and corrective actions | Pending |

Add observed outcomes and evidence after testing. Leave unexecuted tests marked pending. Screenshots from XR Simulation should be labeled with their environment.

Limitations include plane-boundary-dependent collision coverage, tracking-dependent placement stability, possible fast-contact errors and anchor-removal delays while a provider is unavailable. The round clock continues during temporary tracking loss. Free Personal Team deployment requires periodic provisioning renewal, as explained in the build guide.

## 11. Conclusions and future improvements

The Phase II implementation integrates the seven required areas through a coherent AR basketball session. Its principal contribution is the connection between spatial surface selection, anchored virtual content, gesture-driven physics and visual feedback within one interaction cycle.

The current evidence supports implementation coverage and selected simulation outcomes. Final submission evidence should include the native iPhone test record and a complete recorded round.

Future improvements can follow device observations, including placement guidance, tracking recovery, swipe tuning, collision robustness and interface refinement. Performance evaluation and user evaluation remain future work.

The implementation basis for this report is the BasketballAR scene, the six runtime scripts in Assets/Basketball/Scripts, generated basketball/hoop prefabs, XR/URP settings, package manifest/lock files, README and the testing/build guides. [Runtime scripts](../Assets/Basketball/Scripts/), [Gameplay scene](../Assets/Basketball/Scenes/BasketballAR.unity), [Packages](../Packages/manifest.json)
