# Phase II presentation outline

Ten-slide source for the future PPTX. Visuals are capture suggestions. Physical-device deployment and results remain pending. Label every screenshot or recording with its actual environment.

## Slide 1 - AR Basketball: Wall Shot

### On-slide content

- Single-player mobile augmented reality basketball.
- Phase II functional prototype.
- Wall placement, swipe shooting and a timed challenge.
- Student and institution details to be completed.

**Suggested visual.** R1 from the technical report, showing the placed hoop and gameplay UI. Use a labeled XR Simulation image until a real-device image is available.

**Speaker notes.** Introduce the project as an exercise in AR interaction. The player selects a surface in the surrounding environment, places a virtual target and interacts through gestures. The implementation and integration stages are complete in source. iPhone deployment and its test evidence are being prepared.

## Slide 2 - Project overview and objectives

### On-slide content

- Configure AR tracking and vertical-plane detection.
- Anchor virtual content to a selected surface.
- Connect user gestures with physical gameplay.
- Demonstrate one complete interaction scenario.

**Suggested visual.** A compact diagram linking scan, place, shoot and feedback. Keep the seven-requirement mapping in the report for questions.

**Speaker notes.** Explain how the objectives connect the university requirements. Tracking supplies a spatial reference. Placement attaches the hoop to a selected position. User input drives a ball, whose collisions connect virtual physics to detected surface geometry. Visual feedback communicates progress and round completion.

## Slide 3 - Game concept

### On-slide content

- Tap a detected wall to place the hoop.
- Swipe upward to shoot a held basketball.
- Earn one point for each valid downward basket.
- Play a 60-second round, then restart or reposition.

**Suggested visual.** Three captures showing wall selection, a held ball and the final-score panel.

**Speaker notes.** The proposed audience is casual mobile players and students exploring AR. This is a design intention, with user evaluation still pending. The hoop is a stable spatial target and the timed round gives the interaction a clear beginning and end. Play Again retains its location, while repositioning begins a new spatial selection.

## Slide 4 - Technologies used

### On-slide content

- Unity 6000.3.30f1 and URP 17.3.0.
- AR Foundation, ARKit and ARCore 6.5.0.
- Input System 1.20.1 and XR Interaction Toolkit 3.5.1.
- Windows XR Simulation, with macOS/Xcode deployment to iPhone planned.

**Suggested visual.** An Editor screenshot of the scene and a small platform diagram. Use the actual project version labels.

**Speaker notes.** AR Foundation provides the common tracking, plane, raycast and anchor interfaces. Provider configuration selects ARKit on iOS, ARCore on Android and simulation in the Editor. Gameplay uses these common interfaces. The Mac workflow uses the same saved scene and packages to generate an Xcode project. Hardware behavior awaits testing.

## Slide 5 - AR tracking and virtual object placement

### On-slide content

- Detect tracked vertical-plane boundaries.
- Raycast the tapped screen position into a valid wall.
- Compute an upright, player-facing hoop orientation.
- Create an AR anchor before starting gameplay.

**Suggested visual.** R3 and R4, showing detected wall geometry and an oblique view of the placed hoop.

**Speaker notes.** HoopPlacement.Place uses PlaneWithinPolygon raycasts and verifies vertical alignment and tracking state. The horizontal plane normal and camera position determine orientation. TryAddAnchorAsync creates a session anchor, and the hoop becomes its child after success. This anchors its position within the tracked session. Real-device stability needs observation.

## Slide 6 - Interaction techniques

### On-slide content

- Touch tap selects the hoop position.
- Upward swipe sets the ball's launch direction and strength.
- Mouse drag provides the Editor equivalent.
- UI raycasts and gesture cancellation protect button actions.

**Suggested visual.** An annotated gesture diagram over an actual portrait gameplay capture. A second camera can show the user's finger during device testing.

**Speaker notes.** HoopPlacement owns the pointer stream and routes it according to placement status. BallController normalizes displacement by screen dimensions and uses duration to calculate launch strength. A fresh press is required for a new ball. Right mouse and keyboard navigation remain available in simulation. On-device touch behavior is awaiting validation.

## Slide 7 - Physics and scoring

### On-slide content

- Rigidbody gravity produces the ball's physical trajectory.
- Detected wall meshes and hoop segments provide contacts.
- Ordered downward crossings validate a basket.
- Each ball scores once before replacement.

**Suggested visual.** R5 and a diagram of upper level, rim opening and lower level. Draw the ball path through the opening.

**Speaker notes.** The held ball is kinematic with collisions disabled. Release enables gravity and continuous collision detection. The rim has an open center with colliders around its circumference. ScoreDetector checks successive physics positions across two levels and the opening. The ball must be thrown and descend in the correct order. Clearance is checked at the rim plane. A six-second timeout and bounds handle misses.

## Slide 8 - Functional prototype and feedback

### On-slide content

- Scanning, Playing and GameOver organize the round.
- Score, MM:SS time and instructions remain visible.
- Placement and basket messages confirm actions.
- Play Again and Reposition Hoop complete the session flow.

**Suggested visual.** R6, with a gameplay image and the final-score panel. Include Basket! +1 if captured.

**Speaker notes.** GameManager listens to BasketScored and enforces a deadline that begins after anchored placement and ball readiness. GameUI responds to score/state events and displays temporary feedback. Safe-area anchors support the portrait layout. Restart resets ball and score state while preserving a tracked hoop. Reposition also releases the anchor and restores plane visualization.

## Slide 9 - Gameplay demonstration

### On-slide content

- Scan, place and inspect the hoop while moving.
- Show a physical contact, basket, miss and replacement.
- Allow expiry and inspect the final score.
- Restart, then reposition on another wall.

**Suggested visual.** A continuous recording following DEMONSTRATION_GUIDE.md. Use a real iPhone recording after testing, or clearly label a simulation demonstration.

**Speaker notes.** Explain what each action demonstrates as it occurs. Maintain the configured 60-second duration for the full recorded round. The existing evidence confirms basket and miss logs during simulation. A complete recorded acceptance session and physical iPhone test remain pending. If deployment is still pending at presentation time, state that explicitly before showing the available environment.

## Slide 10 - Conclusions, limitations and future improvements

### On-slide content

- The implementation connects all seven Phase II requirement areas.
- Simulation basket/miss observations and static checks provide current evidence.
- iPhone deployment and full device acceptance remain pending.
- Future refinement should follow tracking, collision and interaction observations.

**Suggested visual.** A short evidence-status table with implemented, inspected, simulation-observed and device-pending rows.

**Speaker notes.** Distinguish source coverage from demonstrated hardware behavior. The prototype uses detected vertical planes, so collision coverage depends on the estimated boundary. Tracking changes and fast contacts require practical evaluation. No measured performance or user-study results are available. The next documentation update should add real device results, screenshots and recorded outcomes before final PDF and PPTX formatting.
