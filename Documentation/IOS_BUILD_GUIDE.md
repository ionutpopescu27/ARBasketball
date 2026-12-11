# iPhone build and USB deployment guide

This guide is for the friend building AR Basketball on a Mac and installing it directly on an iPhone 14 Pro. The Unity project has saved gameplay assets and shared iOS settings. A fresh clone should open with the complete scene, prefabs and UI already configured.

Preparation was performed on Windows on 11 December 2026. A native iOS build, Xcode signing and an iPhone run have not been tested.

## Required versions and project settings

| Item | Required or configured value |
| --- | --- |
| Unity Editor | 6000.3.30f1, including iOS Build Support |
| AR Foundation / ARKit / ARCore | 6.5.0 / 6.5.0 / 6.5.0 |
| Input System / XR Interaction Toolkit | 1.20.1 / 3.5.1 |
| URP / XR Management | 17.3.0 / 4.6.1 |
| Xcode | 26.0 or newer, with device support for the iPhone's installed iOS |
| Mac operating system | Compatible with the chosen Xcode release. Xcode 26.0 requires macOS Sequoia 15.6 or newer. Later Xcode releases can require a later macOS. |
| Startup scene | Assets/Basketball/Scenes/BasketballAR.unity |
| Product / company | AR Basketball / DefaultCompany |
| Bundle identifier | com.arbasketball.wallshot |
| App version / build | 1.0.0 / 1 |
| Orientation / target | Portrait / iPhone |
| SDK / architecture / backend | Device SDK / ARM64 / IL2CPP |
| Graphics API | Metal, explicitly selected |
| Minimum iOS | 15.0, retained to meet Unity 6.3's minimum. The target phone runs a later iOS version. |
| ARKit | Enabled for iOS, required, Initialize XR on Startup enabled |
| Camera permission text | The camera is used to detect real-world walls and place a virtual basketball hoop in augmented reality. |
| Apple signing team | Choose in Xcode on the Mac |

The installed ARKit 6.5.0 package's Documentation~/index.md explicitly requires Xcode 26.0 or newer. Its package.json depends on AR Foundation 6.5.0. Check the Mac and iPhone against Apple's Xcode compatibility table before installing tools. [Apple Xcode support](https://developer.apple.com/xcode/system-requirements/), [Xcode 26 release notes](https://developer.apple.com/documentation/xcode-release-notes/xcode-26-release-notes), [Unity 6.3 requirements](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements)

## Clone, open and configure

1. **Install Git and Git LFS before cloning.** This repository already uses LFS for 504 assets. On a Mac with Homebrew, run the following. Alternatively install from the official Git LFS website. [GitHub installation instructions](https://docs.github.com/en/repositories/working-with-files/managing-large-files/installing-git-large-file-storage?platform=mac)

   ```sh
   brew install git-lfs
   git lfs install
   ```

2. **Clone the repository.** Obtain access from the repository owner if it is private.

   ```sh
   git clone https://github.com/ionutpopescu27/ARBasketball.git
   cd ARBasketball
   git lfs pull
   git lfs fsck
   git status --short
   ```

   The LFS check should succeed. If checkout reports missing LFS objects, ask the owner to finish uploading them and retry git lfs pull. Cloning the current branch after the owner pushes the iOS preparation commit is required.

3. **Install Unity Hub** using the official download and sign in with the appropriate Unity account/license. [Unity Hub download](https://unity.com/download)

4. **Install exactly Unity 6000.3.30f1.** In Hub, use Installs > Install Editor. If the exact patch is absent, use Unity's download archive and choose Unity Hub for that version. Choose the Apple Silicon Editor for an Apple Silicon Mac or the Intel Editor for an Intel Mac. Keep the patch version identical. [Unity download archive](https://unity.com/releases/editor/archive)

5. **Install iOS Build Support** for that Editor. In Hub > Installs > the Editor's gear/menu > Add modules, select iOS Build Support. Hub can also install it while initially installing the Editor.

6. **Install Xcode 26.0 or newer** from Apple's available downloads or the Mac App Store. Select a release that supports both the Mac's macOS and the phone's installed iOS. Open Xcode once, accept its license and let it install required components and iOS platform support. In Xcode > Settings > Locations, select this installation for Command Line Tools. Check xcodebuild -version in Terminal if Unity finds a different installation. [Apple Xcode support](https://developer.apple.com/xcode/system-requirements/)

7. **Open the cloned folder** using Hub > Projects > Add > Add project from disk. Select the folder containing Assets, Packages and ProjectSettings. The project already contains the functional scene and generated UI. The setup menu is a repair tool.

8. **Wait for import and package resolution.** Window > Package Management > Package Manager should resolve the pinned versions. Keep ContentPackages/com.unity.xr-content.xr-sim-environments-2.1.1.tgz and Assets/UnityXRContent in the clone. The local package URI uses forward slashes and is relative to Packages. Read the first compiler error in Window > General > Console if import fails. Avoid upgrading packages while preparing this build.

9. **Open the gameplay scene** by double-clicking Assets/Basketball/Scenes/BasketballAR.unity. Confirm the Hierarchy contains AR Session, XR Origin and Basketball UI. Inspect the Game UI and Game Manager references if any field says Missing or None. SampleScene is the retained template scene.

10. **Create and activate an iOS build profile.** No custom iOS profile asset was authored on Windows. The global scene list and iOS Player Settings are already saved. In File > Build Profiles, select Add Build Profile, choose iOS, enter ARBasketball iPhone as the name and select Add Build Profile. Then select Switch Profile. If a teammate has already committed this profile, select it and switch instead. Keep global scene settings unless an override is needed. BasketballAR must be the first enabled scene, with SampleScene disabled. If sharing the new profile, preserve its generated asset and .meta file. Creating and activating it through Unity initializes the platform-specific profile data. [Unity build profiles](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-settings/create-build-profile)

11. **Check the iOS XR provider.** Open Edit > Project Settings > XR Plug-in Management > iOS. Initialize XR on Startup and Apple ARKit must be enabled. Under Apple ARKit, Requirement must be Required and face tracking should stay off. Desktop XR Simulation and Android ARCore have separate configuration. [ARKit project configuration](https://docs.unity3d.com/Packages/com.unity.xr.arkit@6.5/manual/project-configuration-arkit.html)

12. **Run iOS Project Validation.** In Project Settings > XR Plug-in Management > Project Validation, select the iOS tab and enable Show all if needed. Resolve every error, then inspect warnings. Leave Ignore build errors disabled. Recheck the intended values below after any Fix action. [ARKit project validation](https://docs.unity3d.com/Packages/com.unity.xr.arkit@6.5/manual/project-configuration-arkit.html)

13. **Review Player Settings** using Project Settings > Player > iOS. Compare Identification, Configuration, Rendering and Resolution/Presentation with the table above. Verify the camera message is present and the backend is IL2CPP. The ARKit plug-in's Required setting controls the generated AR capability. Apple team and provisioning selection belong in the generated Xcode project.

## Export and install

14. **Generate the Xcode project outside the repository.** In the active iOS profile, optionally enable Development Build for the first device test. Select Build and choose a new dedicated directory such as ~/UnityBuilds/ARBasketball-iOS. Keep Symlink Sources off if shown. Avoid exporting into Assets or the clone. When Unity offers Replace for an existing directory, choose a new directory if it contains work you need to preserve. [Unity iOS build process](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process)

15. **Open the generated project in Xcode.** Open Unity-iPhone.xcodeproj. If the generated directory contains an .xcworkspace from an installed integration, open the workspace instead. Wait for indexing to finish. Choose the Unity-iPhone scheme.

16. **Connect the iPhone 14 Pro by USB**, unlock it and keep it connected. In Xcode > Window > Devices and Simulators, wait for pairing/device preparation to complete.

17. **Trust the Mac and enable Developer Mode.** Confirm Trust on the phone and enter its passcode when requested. On iOS 16 or later, use Settings > Privacy & Security > Developer Mode, switch it on, restart and confirm the prompt. Pairing through Xcode can be necessary before this setting appears. [Apple Developer Mode instructions](https://developer.apple.com/documentation/xcode/enabling-developer-mode-on-a-device/)

18. **Add the Apple Account to Xcode** using Xcode > Settings > Accounts > Add Apple Account. Complete sign-in and two-factor authentication on the Mac.

19. **Configure signing** by selecting the project, then the Unity-iPhone application target > Signing & Capabilities. Enable Automatically manage signing. Keep the generated framework target's defaults unless Xcode reports a specific signing error.

20. **Choose the Personal Team or available developer team.** Allow Xcode to register the app and device when requested. This is direct development deployment. Credentials and signing material remain on the Mac. [Apple account and Personal Team guidance](https://developer.apple.com/help/account/basics/about-your-developer-account/)

21. **Resolve identifier conflicts if necessary.** If Xcode cannot register com.arbasketball.wallshot, use an identifier unique to the signing team, such as com.yourname.arbasketball.wallshot. Apply the same identifier to the iOS Player Settings before later Unity exports, or reapply the override in each newly generated Xcode project.

22. **Select the physical iPhone as the destination** beside the scheme. Use the connected phone's name. Wait until it is available and any device-support installation has finished.

23. **Choose Product > Run** or press Command-R. Xcode compiles, signs and installs the app. If the phone asks you to trust a developer, follow Settings > General > VPN & Device Management for the development identity, then retry. Record the first actionable error if installation fails. [Apple device run guide](https://help.apple.com/xcode/mac/current/en.lproj/dev5a825a1ca.html)

24. **Grant camera permission** when AR Basketball opens. If previously denied, enable Camera for AR Basketball in the phone's Settings. Restart the application after changing permission.

25. **Test a full round** in a well-lit room with a textured vertical wall. Scan slowly, tap the wall, inspect the level rim, swipe upward, make a basket and miss, verify replacement, wait for game over, then use Play Again and Reposition Hoop. Check portrait safe areas and repeat the round. Use [TESTING.md](TESTING.md) to record actual results. Keep the phone's Xcode device logs for troubleshooting.

## Free Personal Team limits

Apple currently allows up to 10 App IDs, 3 registered devices and 3 installed apps per device under the free Personal Team limits. App IDs/devices have seven-day expiry periods, and development provisioning profiles expire seven days after issuance. Rebuild and reinstall when provisioning expires. An available paid developer team has different provisioning arrangements. Check the selected team's current terms and Xcode status. [Apple Personal Team limits](https://developer.apple.com/help/account/basics/about-your-developer-account/)

## Troubleshooting

| Symptom | Checks and action |
| --- | --- |
| Missing ARKit loader | Install iOS Build Support for 6000.3.30f1, activate iOS, confirm ARKit 6.5.0 resolved and enable Apple ARKit on the iOS XR tab. |
| Missing camera description | Player > iOS > Other Settings > Camera Usage Description must contain the table's message. Regenerate the Xcode project so Info.plist receives NSCameraUsageDescription. |
| Template scene opens | In the active profile's Scene List, use BasketballAR first and enabled. Check Override Global Scene List. |
| Missing serialized references | Verify LFS checkout, scene/prefab .meta files and pinned package versions first. Inspect Basketball UI, rig and prefabs. As a repair, run Tools > AR Basketball > Setup Prototype outside Play mode in BasketballAR, then save and rebuild. Routine clones should already have these assets. |
| Compilation errors | Use exactly the project Editor and pinned packages. Read the first Console error. Editor helpers belong under Assets/Basketball/Editor. Avoid editing Library/PackageCache or installing replacement input packages. |
| Signing or profile errors | Sign into Xcode, choose a valid team, enable automatic signing and connect/unlock the phone. Check account/device limits and whether the profile expired. |
| Bundle identifier unavailable | Choose a unique identifier for this team, update the iOS Player Setting for reproducible exports and try automatic signing again. |
| Developer Mode disabled | Pair with Xcode, enable Developer Mode in Privacy & Security, restart and confirm. |
| Xcode/SDK incompatibility | ARKit 6.5.0 requires Xcode 26.0+. Use an Xcode release supporting the phone's installed iOS and the Mac's macOS. Verify Command Line Tools selects it. An old Mac unable to run the required Xcode is a build blocker. |
| Missing package/archive | Preserve ContentPackages and the manifest/lock pair. The URI is file:../ContentPackages/com.unity.xr-content.xr-sim-environments-2.1.1.tgz. Restore the complete clone and retry package resolution. |
| Missing textures or models | Run git lfs pull and git lfs fsck. Small text pointer files in place of binary assets indicate an incomplete LFS checkout. |
| Black AR camera background | Check camera permission, physical-device destination, ARKit startup and logs. Rig Main Camera needs ARCameraManager, ARCameraBackground and the Input System Tracked Pose Driver. The selected URP renderer needs the active ARBackgroundRendererFeature. Keep those existing components and avoid adding a second camera rig. |
| Touch input fails | Confirm Input System Package is selected under Active Input Handling, one EventSystem is active and touch input is enabled on its XR UI module. Tap/swipe in the clear central play area. Visible UI panels intentionally consume gestures. Shooting also waits for tracked placement and Playing state. |
| App stops opening after a week | Rebuild and reinstall with Xcode to renew the Personal Team provisioning profile. |

## What has been checked

Project files verify the saved gameplay scene/UI references, providers, startup, ARKit Required mode, portrait presentation, input configuration and URP background renderer. Player Settings now explicitly specify the application identity, device target, ARM64, IL2CPP, Metal and camera description. Minimum iOS 15.0 and Device SDK were already configured.

Repository checks found no case-colliding tracked paths, missing asset metadata or tracked signing files. Local LFS integrity passed. The largest tracked file is the 40.5 MB simulation archive, below GitHub's 100 MiB regular-file limit. LFS is already configured and needs to remain installed on both computers. Remote LFS availability and a fresh Mac import remain to be verified after pushing. [GitHub size limits](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github)

The runtime source supports touch and mouse through the same gesture path and uses provider-independent AR Foundation APIs. Editor helpers are in Editor folders. Earlier XR Simulation basket/miss behavior was reported by the owner. The runtime sources passed a standalone C# check using iOS compilation symbols and installed Unity references. This does not execute IL2CPP or Xcode. Native compilation, signing, camera permission, ARKit tracking, touch accuracy and safe areas require the Mac/iPhone test.


A legacy xrSystemData reference in URP-Performant-Renderer points to a removed resource also referenced by the installed URP default renderer. Installed URP 17.3 marks that field obsolete and reads current XR resources from GraphicsSettings. The active AR background renderer feature is present. This inherited placeholder was preserved; verify the camera background on the device as described above.

## Owner handoff before the Mac clone

On Windows, let Unity refresh, review the iOS Player Settings against this guide and save the project. The Android and desktop simulation settings remain configured. No mandatory profile creation is needed on Windows. The Mac steps create and activate the iOS profile and run native validation.

Commit the six preparation files below after reviewing their diff. The gameplay assets, metadata, input actions, XR settings, URP settings, sample dependencies, ContentPackages and UnityXRContent were already tracked in the clean starting commit. Keep them tracked. The existing .gitattributes already configures LFS, so preserve it too.

```sh
git status --short
git diff --check
git lfs fsck
git add .gitignore Packages/manifest.json Packages/packages-lock.json ProjectSettings/ProjectSettings.asset README.md Documentation/IOS_BUILD_GUIDE.md
git diff --cached --stat
git commit -m "Prepare iOS device deployment and Mac build guide"
git push origin main
```

The existing LFS pre-push hook should upload referenced LFS objects during a normal push. If your friend reports unavailable objects, check the LFS upload errors and repository quota before retrying. Remote uploads and a fresh Mac checkout were not verified during Windows preparation.

Leave Library, Temp, Logs, obj, UserSettings, build outputs, generated solutions/projects, .DS_Store, Xcode projects/workspaces, DerivedData, archives, IPA files and signing credentials ignored. Export Xcode outside the clone and retain Apple accounts, keys, certificates and provisioning profiles on the Mac.
