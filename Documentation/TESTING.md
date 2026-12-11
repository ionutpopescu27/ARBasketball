# Phase II test checklist

The integration review on 11 December 2026 used standalone compilation and static asset checks. Unity was already open, and no second Editor process was launched. No live XR session or physical-device test was performed by the agent.

## Verification record

| Area | Evidence |
| --- | --- |
| Compilation | Basketball runtime scripts compiled separately, and runtime plus Editor scripts compiled together against installed Unity references. This is not a Unity build or Play mode test. |
| Serialized assets | Basketball scene/prefab local object references resolve. Checked scene, prefab, material and simulation GUIDs resolve to Assets or installed packages. Basketball assets have metadata. |
| Configuration | BasketballAR is first and enabled in the shared build list. SampleScene is disabled. Portrait setting confirmed against installed Unity UIOrientation enum. ARCore, ARKit and Simulation loader references remain configured. |
| Static review | One saved AR Session and one rig prefab instance. One GameManager, GameUI, HoopPlacement and BallController. UI references assigned. Template UI/spawner/interactor disabled. |
| Earlier isolated checks | Seven scoring geometry checks and 54 GameManager lifecycle checks passed using standalone harnesses. They do not verify Unity physics, UI events or native anchor behavior. |
| User-reported behavior | Successful baskets and missed-shot logs were confirmed in conversation. |
| Live acceptance | Pending. Complete the unchecked items below in Unity. |
| Physical mobile devices | A developer-provided iPhone clip shows the application running with score/time UI and a close-placement problem. Corrective-build testing and the complete acceptance run remain pending. |

## Preparation

1. Save work and exit Play mode. Refresh Assets and wait for Unity compilation.
2. Open Assets/Basketball/Scenes/BasketballAR.unity.
3. Run Tools > AR Basketball > Setup Prototype twice. Check for one Basketball UI root, one GameManager and one active EventSystem.
4. In File > Build Profiles > Scene List, confirm BasketballAR is enabled and first. If a custom profile overrides the shared scene list, verify its list too.
5. In Edit > Project Settings > XR Plug-in Management, use the desktop tab and check XR Simulation.
6. In Window > XR > AR Foundation > XR Environment, select LivingRoom_18ftx13ft.
7. Use a portrait Game view. Clear the Console. For shot diagnosis, enable Log Shot Diagnostics on XR Origin's Ball Controller, disable Console Collapse and clear its search field.
8. Keep Game Duration at 60 for the full acceptance run. Use 10 temporarily for repeated-round tests and restore 60 afterward.

## XR Simulation acceptance

Record actual results and errors beside each item. These checkboxes are deliberately unchecked.

- [ ] **1. Startup** Enter Play mode. Score is zero, timer shows 01:00 and remains unchanged for ten seconds before placement. Scanning instructions appear without gameplay exceptions.
- [ ] **2. Vertical detection** Hold right mouse to look around and use WASD, Q/E to move. A tracked wall changes instructions to tap the wall. Floor taps fail placement.
- [ ] **3. Placement** Release right mouse and left-click inside a detected wall boundary. One hoop and one ball appear. Repeated taps create no extra hoop.
- [ ] **4. Orientation** Inspect from the side. The board faces the player at placement, the rim is horizontal and the bracket/rim extend into the room.
- [ ] **5. Stability** Move sideways, forward and backward. The hoop stays at the selected wall location. Record drift or jumps.
- [ ] **6. Ball spawning** Before placement there is no basketball. After placement exactly one ball follows below the camera. It causes no held-ball collisions.
- [ ] **7. Shooting** Left-press, drag upward and release. A single physical ball launches. Short taps, downward swipes, right-mouse navigation and focus changes do not cause accidental throws.
- [ ] **8. Wall collision** Shoot at detected wall geometry around the hoop. The ball bounces inside the tracked boundary even after plane visualization disappears.
- [ ] **9. Hoop collision** Hit the board and rim segments at slow and fast launch speeds. Confirm bounces and an unobstructed rim center. Record any tunneling.
- [ ] **10. Valid scoring** Make central and angled downward baskets. Each gives exactly one visible point and temporary Basket! +1 feedback, matching its Console basket entry.
- [ ] **11. Invalid scoring** Shoot from below, graze the rim, miss beside the opening and move a held ball near the basket. These actions award no points.
- [ ] **12. Replacement** Test a basket, timeout and a shot travelling/falling out of bounds. The old ball disappears and one replacement requires a fresh gesture.
- [ ] **13. Timer** Countdown begins only after anchoring and ball readiness, lasts the configured duration and stops at 00:00. Temporary tracking loss blocks throws while time continues.
- [ ] **14. Game over** Launch near expiry. The score freezes at the deadline, the active ball disappears, the final score appears and further swipes create no balls.
- [ ] **15. Restart** Rapidly click Play Again. Score and time reset, one held ball appears and the same tracked hoop/anchor remains. First basket of the new round gives one point.
- [ ] **16. Reposition** Use Reposition Hoop during a held ball, an airborne shot and GameOver. Ball and hoop disappear, plane rendering returns, score resets and time waits. Place on a different wall. No old anchor remains after removal updates.
- [ ] **17. Repeated sessions** Complete five restarts and five repositionings. Check runtime Hierarchy after cleanup updates for one active hoop/anchor/ball and no accumulation or duplicate score events.
- [ ] **18. UI isolation** Click and drag across score, instructions and both buttons. A button release neither places a hoop nor throws. Keyboard/right-mouse navigation stays available. Resize portrait aspect ratios and check text/button visibility.

## Failure and device checks

- [ ] At GameOver with temporary tracking loss, Play Again waits for the existing hoop to regain tracking. Reposition remains available.
- [ ] If the provider cannot remove an anchor immediately, reposition shows a release message and permits new placement after cleanup succeeds.
- [ ] Re-run setup after a partial UI setup. It repairs missing components without duplicating named objects.
- [ ] On compatible Android hardware, verify ARCore permission/tracking, real-wall collisions, touch gestures and all acceptance steps.
- [ ] On iPhone hardware, verify ARKit permission/tracking, touch gestures, all acceptance steps and safe areas around the notch/home indicator. An iOS build requires the appropriate Apple build environment.
- [ ] On physical devices, verify portrait presentation, foreground/background behavior and anchor stability during room movement.

## Known limits

Detected planes provide collision geometry inside their estimated boundaries. Arbitrary objects and floor collisions are outside vertical-only detection. Continuous collision detection and swept scoring reduce missed contacts but require live verification at fast speeds and low frame rates. Anchor removal can wait for provider recovery. No physical input-to-display latency or performance measurements are recorded.


## iPhone close-placement regression

The supplied recording WhatsApp Video 2026-12-11 at 16.46.01.mp4 shows a large nearby hoop and ball/rim overlap. Its AR distance and tested commit are unknown. This is a reported physical-device defect. The following correction tests remain unchecked.

- [ ] Refresh scripts and verify **Minimum Wall Distance = 2** on XR Origin > Hoop Placement. Export and install a new iPhone build.
- [ ] Tap a tracked wall while closer than the configured minimum. Expect a distance message, no hoop and a waiting timer.
- [ ] Tap high on the same close wall, then far to the side. Expect rejection based on perpendicular distance.
- [ ] Move at least two meters from the wall, scan slowly and place. Expect a usable gap between the held ball and hoop and the normal round start.
- [ ] Move closer during gameplay. Expect step-back guidance and no throw. Return to the allowed distance and start a fresh swipe. Expect throwing to resume.
- [ ] Try a release with a detected surface or hoop collider between the camera and held position. Expect visible Ball path blocked feedback.
- [ ] Complete baskets, misses, replacement, game over, Play Again and Reposition Hoop from the allowed distance. Check XR Simulation navigation too.
- [ ] Record physical camera-to-wall distance and the displayed/logged AR wall distance. If they disagree, capture the complete scan and placement plus Xcode device logs containing Placement wall distance entries.
