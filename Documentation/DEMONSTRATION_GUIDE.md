# Phase II demonstration guide

Use one continuous gameplay session to demonstrate the AR interaction cycle, followed by its built-in restart and reposition operations. The expected observations below are demonstration targets. Record actual outcomes after testing.

## Preparation

- Complete the Mac/iPhone deployment steps in [IOS_BUILD_GUIDE.md](IOS_BUILD_GUIDE.md).
- Record the tested Git commit, device model, iOS version, Mac/Xcode versions and test date.
- Verify BasketballAR is the startup scene and Game Duration is 60 seconds.
- Use a well-lit room with a textured vertical wall and enough space to move while holding the phone.
- Grant camera permission, confirm portrait presentation and keep the interface unobstructed.
- Start an iPhone screen recording before launching the app. A second camera is useful for showing taps and swipes, since the screen recording does not show finger movement.
- If hardware deployment is pending, use the same flow in XR Simulation and label the capture as simulation. In the Editor, right mouse and WASD move the view, and left click/drag supplies tap/swipe input.

The saved scene contains the UI and prefabs. Use the setup utility only if repair is required. The detailed acceptance checklist is [TESTING.md](TESTING.md).

## One complete demonstration

| Step | Action and explanation to give | Expected visible evidence | University requirement |
| --- | --- | --- | --- |
| 1 | Launch and slowly scan the wall. Explain that AR Session and the camera provider establish tracking and identify planar regions. | Camera view, waiting timer and instructions changing when a tracked vertical plane exists | 1. AR scene and tracking |
| 2 | Tap within a detected wall boundary. Explain the screen raycast, vertical-plane validation and anchor creation. | One upright hoop extending into the room, one held ball and placement confirmation | 2. Virtual placement |
| 3 | Move a short distance sideways and inspect the hoop from an angle. Explain the tracked anchor and upright local coordinate convention. | Hoop position observed relative to the same wall and a level rim | 1 and 2. Tracking and placement |
| 4 | Swipe upward to shoot. Explain how displacement and gesture duration affect the initial velocity. | Ball leaves its camera-relative hold and follows an arc | 3 and 4. Mechanics and user interaction |
| 5 | Aim at the backboard or rim, then make a separate shot at the detected wall beside the board. Explain the two collision representations. | A contact with virtual hoop geometry and a contact with detected wall geometry | 3 and 5. Mechanics and virtual-real interaction |
| 6 | Make a downward basket through the opening. Explain upper-to-lower traversal and one-score-per-ball protection. | Score increases by one, Basket! +1 appears and a new ball becomes available | 3 and 6. Mechanics and feedback |
| 7 | Miss beside the opening. Allow timeout or bounds cleanup. | Score stays unchanged and a replacement ball appears | 3. Core mechanics |
| 8 | Continue playing until the countdown reaches zero. | Final-score panel, stopped scoring and no new shots | 6 and 7. Feedback and integrated scenario |
| 9 | Press Play Again. Explain which session resources are retained. Score one basket in the next round if time permits. | Score/time reset, same hoop location, one new ball and one point for the next basket | 4 and 7. User interaction and session integration |
| 10 | Press Reposition Hoop during the new round. Wait for any anchor-release message, then select another wall position. | Old hoop/ball removed, planes visible again, waiting timer and a new placement | 2, 4 and 7. Placement, controls and integrated scenario |

The first round's clock runs during shooting, camera movement and instruction delivery. Rehearse the contacts and basket so they fit within the minute. If a basket or contact is not captured, repeat the session and record the actual outcome. Label edited demonstration clips when combining multiple attempts.

## Evidence to capture on iPhone

| Evidence ID | Screenshot or recording | Intended use |
| --- | --- | --- |
| P1 | Scanning view with score zero, full waiting timer and wall instructions | Report Chapters 4-5 and slides 5-6 |
| P2 | Front view of the placed hoop with held ball and visible score/time | Report opening image and slides 1/3 |
| P3 | Oblique view after camera movement, keeping recognizable wall features visible | Placement/orientation and qualitative stability evidence |
| P4 | Short recording of a swipe and ball trajectory | Interaction explanation |
| P5 | Short recording of a backboard/rim bounce | Virtual geometry contact |
| P6 | Short recording of a bounce against detected wall geometry beside the board | Virtual-real interaction |
| P7 | Downward basket recording, including the updated score and temporary Basket! +1 message | Scoring and visual feedback |
| P8 | Miss followed by automatic replacement | Complete shot lifecycle |
| P9 | Screenshot of Time's up! and the final score | Game-over evidence |
| P10 | Recording of Play Again showing reset score/time and retained hoop | Restart evidence |
| P11 | Recording of Reposition Hoop, restored scanning and placement at a new position | Anchor/resource lifecycle |
| P12 | Full continuous recording from launch through game over, restart and reposition | Integrated scenario |
| P13 | Portrait screenshots showing readability around the notch and home indicator | Safe-area verification |

Use an additional camera to capture the hand touching the phone for P4 if available. Capture the transient P7 message by selecting a frame from the recording if necessary. Editor screenshots of the Hierarchy and rim colliders supplement this evidence and should be labeled as Editor views.

## Evidence record and narration

For each file, record its evidence ID, actual filename, environment, test date, commit, device/iOS and the action demonstrated. Use captions describing what can be observed.

A movement recording can document observed hoop behavior qualitatively. Report tracking accuracy or latency only if a defined measurement method and results become available. Add failed outcomes and corrective actions to the report's pending device-results section.

## Checks after the demonstration

- Complete five restart and five reposition operations using TESTING.md and record any duplicate balls, hoops, points or stale anchors.
- Try button presses while a ball is held and while a shot is active. Check for accidental placement or throws.
- Confirm the next round's first basket adds exactly one point.
- Record any tracking loss, permission problem, camera-background issue or touch failure.
- Preserve the original recordings alongside the selected submission evidence.
- Add the physical test outcomes to Chapter 10 of PHASE_II_TECHNICAL_REPORT.md before treating the hardware demonstration as verified.

## If physical testing is still pending

Present the source coverage and available simulation evidence with their stated status. Keep the physical-results table marked pending. Provide the simulation demonstration as available evidence and state that the Mac/iPhone build and acceptance run are outstanding.
