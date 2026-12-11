# AR Basketball: Wall Shot

A Phase II university AR basketball functional prototype for Windows Editor XR Simulation, Android ARCore and iOS ARKit. The implemented flow is scan a wall, place a hoop, shoot, score or miss, receive a replacement ball, finish a timed round, then restart or reposition.

Source compilation and static configuration checks passed. Live acceptance testing remains pending. The user confirmed basket and miss logs during earlier tests. Physical-device compatibility has not been verified.

## Technology

| Component | Installed version |
| --- | --- |
| Unity | 6000.3.30f1 |
| AR Foundation, ARCore, ARKit | 6.5.0 |
| XR Interaction Toolkit | 3.5.1 |
| XR Management | 4.6.1 |
| Input System | 1.20.1 |
| URP | 17.3.0 |
| uGUI / TextMeshPro | uGUI 2.0.0 with installed TMP resources |
| Simulation environments | 2.1.1 local archive |

Preserve ContentPackages and Assets/UnityXRContent for a reproducible checkout. The package manifest references the local archive and XR Simulation selects the imported living room.

## Run in XR Simulation

1. Open the project in Unity 6000.3.30f1. Exit Play mode, refresh Assets and wait for compilation.
2. Open **Assets > Basketball > Scenes > BasketballAR**.
3. The saved scene already contains its configured prefabs and UI. If repairing incomplete setup, run **Tools > AR Basketball > Setup Prototype** outside Play mode. Routine fresh clones use the saved scene directly.
4. In **Edit > Project Settings > XR Plug-in Management**, select the desktop platform tab and enable **XR Simulation**.
5. Open **Window > XR > AR Foundation > XR Environment** and select **LivingRoom_18ftx13ft**.
6. Select a portrait Game view such as 9:16 and press **Play**.
7. Hold right mouse to look around. Use WASD to move, Q/E to change height and Shift to move faster. Scan a wall, release right mouse and left-click inside its detected boundary.
8. Left-press, drag upward and release to shoot. On a device, use a touch swipe.
9. After the round, use **Play Again** to retain the hoop, or **Reposition Hoop** to choose another wall.

The shared build list enables BasketballAR first and retains SampleScene as disabled. Check **File > Build Profiles > Scene List** before building, including any profile-specific override. Setup maintains the gameplay scene order. Mobile presentation is configured as Portrait.

## Gameplay and architecture

- **HoopPlacement** owns pointer input, tracked vertical-plane polygon raycasts, player-facing orientation, asynchronous anchoring, cleanup and plane visibility.
- **BallController** holds one ball, interprets normalized swipes, applies launch speed and replaces balls after baskets, timeout or bounds. **Basketball** handles Rigidbody modes and one-score-per-ball state.
- **ScoreDetector** validates descending traversal across two levels and the rim opening. Rim-plane clearance accounts for ball radius, including angled passes between physics samples.
- **GameManager** owns Scanning, Playing and GameOver, subscribes to the existing score event and enforces the round deadline.
- **GameUI** uses the existing EventSystem, a safe-area Canvas and installed TMP font for score, MM:SS time, instructions, final score, buttons and temporary feedback.
- **Editor setup utilities** live under Assets/Basketball/Editor and are excluded from runtime assemblies.

The timer starts after a tracked hoop and held ball are ready. Each valid basket adds one point. At expiry, scoring, throwing and spawning stop. Play Again clears shot/scoring state and starts a fresh round with the same tracked anchor. Reposition clears the round and hoop, releases the anchor, restores plane rendering and returns to scanning. If provider removal is unavailable, cleanup waits and retries before another placement.

The hoop convention uses local +Y upward and +Z away from the wall into the room. Its 1.0 by 0.65 m board and segmented rim have solid colliders with an approximately 0.45 m open diameter. The 0.24 m ball uses a 0.62 kg Rigidbody, gravity on release, continuous collision detection and moderate bounce. Existing detected-plane mesh colliders update with plane boundaries and remain active when visualization is hidden.

## Inspector parameters

Game Manager exposes Game Duration, defaulting to 60 seconds. Ball Controller exposes held offset, minimum swipe, launch speeds, upward component, timeout, bounds and launch collision mask. Score Detector exposes rim dimensions and traversal limits. Game UI exposes feedback duration.

Log Shot Diagnostics on Ball Controller enables numbered launch/miss and rim-crossing messages. Disable it for quieter demonstration sessions. Basket logs remain available. No temporary test harnesses or automatic test runners are stored in the project.

## Integration review and testing

The review corrected the build scene list, strengthened setup validation for duplicate AR objects/UI roots, and fixed cleanup after disabled asynchronous placement or an exception after anchor creation. Existing assets, metadata and provider configuration were preserved.

Verified checks include separate standalone runtime compilation, combined runtime/Editor compilation, asset GUID and local-reference resolution, basketball metadata presence, portrait enum interpretation and saved scene component counts. Earlier isolated scoring and round-lifecycle checks passed. These checks do not constitute a Unity player build or live XR test.

Follow **[Documentation/TESTING.md](Documentation/TESTING.md)** for the full 18-item acceptance checklist and device checks. Unity was already open during review, and no conflicting batch Editor was launched. The saved scene is ready for inspection after a fresh clone. Use the setup command when repairing or regenerating configuration.

## Remaining limits

- Actual Play mode button interaction, native anchor cleanup and repeated rounds require the documented manual acceptance run.
- Android/iOS builds, permissions, touch, safe areas and real-world tracking require compatible devices and platform build tools.
- Collision geometry covers detected vertical plane boundaries. Floor collisions and arbitrary physical objects are outside this prototype.
- The clock continues during temporary tracking loss. Restart waits for the retained hoop to regain tracking, or the player can reposition.
- Fast contacts, low frame rates and large tracking pose changes need live testing. No Phase III performance analytics or user evaluation is implemented.


## Build on a Mac and deploy to iPhone

Follow [Documentation/IOS_BUILD_GUIDE.md](Documentation/IOS_BUILD_GUIDE.md) for cloning with Git LFS, installing Unity 6000.3.30f1 with iOS Build Support, creating an iOS profile, exporting Xcode outside the repository and USB deployment.

ARKit 6.5.0 requires Xcode 26.0 or newer. Choose a compatible macOS/Xcode combination with device support for the phone's installed iOS. The project saves iPhone-only, Portrait, Device SDK, ARM64, IL2CPP, Metal and minimum iOS 15.0 settings. Product name is AR Basketball, bundle ID is com.arbasketball.wallshot, version is 1.0.0 and build number is 1. Signing team selection is performed in Xcode.

The repository already uses Git LFS. Install it before cloning and run git lfs pull afterward. Preserve Assets/UnityXRContent and ContentPackages. The local package URI now uses portable forward slashes. Generated Xcode projects and signing files stay outside version control.

An iOS build profile must be created/activated once through Unity on the Mac. The shared scene list and all gameplay assets are already saved. No native iOS build or physical iPhone run has been verified.
