# Open VRSL - Changelog
## 3.0.0-beta.8

### New
- Pixel tube, hybrid strobe, beam bar, beam mover with a prism, matrix panel, kinetic ball and kinetic tube.
- CO2 jet, spark machine, flame machine and confetti blower.
- All of them have DMX prefabs for the horizontal, vertical and legacy grid and an AudioLink prefab, with spawn buttons in the control panel window. They use mobile shaders on Android and iOS.
- Example scene "VRSL-ExampleScene-AudioLink-StageEffects" with all new lights.
- Fixture definitions for the new lights in the patch export.

## 3.0.0-beta.7

### New
- The laser has a housing that matches the other fixtures, in all DMX modes and with AudioLink. To hide it, disable the "Laser-Housing" object in the prefab.
- Light bars, multi light bars and 6x4 strobes have a glow around their lamps. On multi light bars, each lamp has its own glow.
- AudioLink multi light bar prefabs for the patterns from the center, level meter and bass to treble.

### Changed
- The glow of the flasher has the shape of the fixture instead of a round flare. It turns with the fixture and is hidden from behind.
- If you changed the material of an AudioLink multi light bar to another pattern, replace the bar with the prefab for that pattern. Otherwise the glow still shows the chase pattern.

### Fixed
- The whole body of the flasher lit up in vertical and legacy mode, not only its lamps.

## 3.0.0-beta.6

### Fixed
- The control panel script stopped when the world started. AudioLink lights could stay dark, projections could be missing, and the brightness and quality settings did not work. This affected beta.2 to beta.5.

## 3.0.0-beta.5

### New
- AudioLink version of the multi light bar. Place the prefab and choose one of four lamp patterns with its material: chase, from the center, level meter or bass to treble.
- AudioLink version of the 6x4 strobe. It flashes on loud beats and stays dark in between. The new "Flash" lamp pattern also works in the materials of other AudioLink static fixtures.
- Spawn buttons for both in the control panel window.

## 3.0.0-beta.4

### Fixed
- A dark ball or hole appeared in projections when the light was close to the camera's far clipping distance. (AcChosen#17, AcChosen#64)
- An unrelated OSC message stopped the OSC grid reader and froze Unity when leaving play mode.
- The OSC grid reader kept its port open after its object was removed or another scene was loaded.
- Disco balls, and projections set to low quality, were invisible on Android and iOS.
- Projections were very faint on Android and iOS, especially on dark floors.

### Changed
- Installing Open VRSL removes the original VR Stage Lighting package, because both contain the same assets.
- The download is about half the size. The demo GIFs moved from the package to the repository.
- Fixture textures use up to 1024 pixels on Android and iOS, and support mipmap streaming.
- Lower memory use: textures and fixture meshes no longer keep a second copy for scripts.
- AudioLink lasers are drawn with GPU instancing.
- Material inspectors and the OSC grid reader do less work per frame.
- Needs AudioLink 1.2.0 or newer. (AcChosen#29)

## 3.0.0-beta.3

### New
- Channels used by the GPU readback add-on are included in the saved patch data and in the JSON, MVR and PDF exports. (AcChosen#36)
- "Remove Empty Materials" in the control panel inspector cleans up all material lists.

### Fixed
- The last channels of universes 3, 6 and 9 could read the wrong value, and some GPUs also misread channels in the other universes. Channel positions no longer depend on how a GPU rounds numbers.
- In extended universe mode, strobes in universes 4 to 9 followed the strobe channels of universes 1 to 3.
- DMX lasers scrolled faster and faster the longer an instance was open. The speed now only depends on the DMX channel.
- Gobo spin and laser scroll stay smooth on Android and iOS after an instance has been open for a long time.
- PC mirrors no longer show broken projections in worlds without a depth light.
- Changing one setting with several DMX fixtures selected overwrote all their other settings, including the DMX channels.
- Reading `ConeLength` or `MaxConeLength` of a DMX fixture from a script crashed the script.
- `_GetDMXChannel` and `_GetUniverse` returned 0 in the built world for fixtures in legacy sector mode.
- The control panel keeps working when sliders, labels, materials or render textures are removed from it.
- Control panel window: typed pan and tilt ranges are applied, laser cone flatness is saved, and copy and paste includes the texture sampling, theme color and delay settings.
- "Auto Assign Fixture IDs" and "Set Volumetric Mesh Quality" work with unpacked fixtures and missing meshes.
- Patch exports use the correct address for fixtures in legacy sector mode, and work with a removed fixture type.
- "Generate Unique VRSL Materials" includes inactive objects and objects with several materials, and can be undone.
- Fixed a missing shader, a missing material and missing scripts in the legacy par light, the custom laser and the DMX texture reader prefabs.
- The lens flare of 1 channel flashers used the channel after the flasher's own, so it depended on the neighbouring fixture.
- Spawning an AudioLink light bar with GI prefabs turned on created the vertical DMX version.
- URP: the 12 channel bar failed to compile for VR, and two surface shaders took smoothness from the metallic channel.
- The DMX GI add-on is found on macOS and Linux.

### Changed
- DMX lasers scroll at the speed they used to reach after about 30 minutes. Adjust "Scroll Offset" in the laser material if you want it faster or slower.
- Script reloads no longer wait for the Unity package manager, and the control panel window searches large scenes faster.
- The menu "VRSL > Utilties" is now called "VRSL > Utilities".
- The package lists Unity 2022.3 as its minimum version.

## 3.0.0-beta.2

### New
- Projections, disco balls, soft beam edges and lens flare occlusion are designed to work on Android and iOS. The control panel requests the camera's depth texture on every platform. Needs VRChat Worlds SDK 3.9.0 or newer. Turn off "Use Depth Texture On Android And iOS" in the control panel window if your world is too heavy on mobile.
- The depth light is optional with SDK 3.9.0 or newer. Keep it if projections should also show in PC mirrors. (AcChosen#64)
- Surface shader support for `VRSLDMX.cginc`. (fundale)
- PDF patch export works on every operating system and in Unity 6.

### Fixed
- Mover fixture shaders failed to compile with some baked lighting setups, on PC and mobile. (AcChosen#33)
- Light beams of the moving lights failed to compile for Quest VR when fixtures are instanced.
- Android and iOS builds no longer compile thousands of unused light beam shader variants.
- The editor no longer changes shared materials when Android or iOS is the active platform.
- PDF patch export could crash Unity. (AcChosen#35)
- The universe slider in the control panel window goes up to 9 in extended universe mode. (AcChosen#37)
- JSON and MVR patch exports work on macOS and Linux, and MVR export can overwrite an earlier file.
- Fixture names with special characters are kept in MVR exports.

### Changed
- The JSON patch export has the correctly spelled key `fixtureDefinition`. The old `fixtureDefintion` is still written for existing tools. (AcChosen#57)
- On mobile, projections are hidden in mirrors, where a depth texture cannot be relied on.

## 3.0.0-beta.1
First release of Open VRSL, an unofficial community fork based on VR Stage Lighting 2.8.4 by AcChosen.

### New
- Optional fog support for the mover light housings. Turn on "Receive Fog" in the material. (M4XXX)

### Fixed
- Material inspector no longer breaks on shaders without the fine channel setting.
- The editor scripts load in Unity 6. (towneh)
- PDF patch export is only offered on Windows and before Unity 6, where it is supported. (towneh)
- Typos in tooltips. (Miniontoby)

### Changed
- The package ID is now `com.m4xxx.open-vrsl`. Custom shaders that include files from `Packages/com.acchosen.vr-stage-lighting` need the new path.
- Editor windows read the version from `package.json`.

### Removed
- The song in the AudioLink example scene, because its licence (CC BY-NC-ND) does not fit an open source package.

---

# VR Stage Lighting - Changelog

## 2.8.0 Change Log - May 21, 2024

- Applied a bunch of community PRs! Here's a list of them:

- Adjustments for OpenGL and SPS-I configured devices - fundale
- Fixed wrong hard-coded index in unrolled array on VRStageLighting_AudioLink_Laser.cs - KitKat4191
- Update C# scripts to support compiling outside of the UdonSharp context. - techanon & fundale
- Force RequireDepthLight and VolumetricNoise off on Android -  CompuGenius-Programs
- Added URP Shader Support - techanon

## 2.7.0 Change Log - June 2nd, 2024
- Packaged important add-ons such as video players, gpu readback, and screen space shaders into unitypackages along with main VR Stage Light package to reduce confusion and keep things organized.
- Converted shaders and video players to all run on native linear input. This removes many issues and inconsistencies with smoothing and general movement.
- Updated GPU readback to fire events on value change when past a certain threshold for float and int paramater ranges. Added ability to name data points in GPU Readback function script.

## 2.6.2 Change Log - May 21st 2024
- Added component sliders to the VRSL DMX and VRSL AudioLink scripts. These sliders replace the final intensity sliders with sliders that control the intensities of the indivdual components of a light (The volumetric, projection, and fixture mesh).
- Added "Genereate Unique VRSL Materials" menu button to the VRSL drop down menu under "Utilties". This button will search the scene for any VRSL Materials, make a copy of them, save them in your selected folder, and apply them to your VRSL meshes in your scene as well as to the Local UI Control Panel. This will allow users to seperate their VRSL materials from the prefab materials and applying it to the scene, allowing for users to make changes to their VRSL materials without updates resetting their settings. (The AudioLink component sliders are at the bottom of the script.)
- Added the "VRSL GI" toggle prefab toggle to Control Panel. This will allow one to spawn the VRSL GI variants of the standard VRSL prefabs. (VRSL GI 1.2+ Only).

## 2.6.1 Change Log - April 6th 2024
- Added global DMX strobe toggle on Local Control Panel asset. Toggling this will disable the strobe channel for the player locally. Useful for those that want to enjoy the light show but can't handle the strobing.
- Adjusted the volumetrics 3D noise to scale properly with the mesh. Scaling a spotlight or strobe up should no longer result in wonky noise tiling.
- Fixed build errors with the DMX patch exporter scripts (again).

## 2.6.0 Change Log - March 25th 2024
- Created Fixture Definition Files and added Fixture Type properties to DMX fixtures. Fixture Definition files are used to create arbitrary data to describe DMX fixture channels. They are mostly cosmetic and used for the DMX patch data exporter.
- Added the ability to save and load DMX Patch Data per scene. This is useful for restoring DMX patch settings to scenes due to corruption.
- Added the ability to export the patch data as a JSON, MVR (My Virtual Rig), or PDF Patch List. 
- Added VRSL Manager Window Settings file. This file will start to hold per project data about the VRSL Control Panel. Right now, it holds references to alternate meshes for spotlight and washlight volumetrics.
-Added the ability to switch the volumetric meshes in a scene to lower poly versions on the fly.
-Improved the spin timer shader to have more consistent and smooth DMX gobo spinning.

## 2.5.1 Change Log - February 29th 2024

- Fixed inspector related bugs and improved inspector stability on all VRSL component scripts.
- Added prefab load toggles for VRSL GI prefabs into Control Panel (VRSL GI 1.2.0+)
- Increased AudioLink Delay range from 30 to 127

## 2.5.0 Change Log - February 9th, 2024
- Removed the USharp Video and uDesktopDuplication DMX screen prefabs and placed them in their own packages along with new VideoTXL and ProTV DMX screen prefabs.
- Added ability to add and remove DMX Screen prefab packages. TekOSC is the only DMX reader prefab that now comes pre-installed with VRSL, removing USharp Video as a requirement for VRSL.
- Reduced the precision of majority of the DMX Render Textures to 16-Bit SFLOAT instead of 32-Bit SFLOAT to reduce VRAM usage.
- Auto set all DMX Render Textures to have a period of 0.0 to reduce editor related issues.
- Removed the bloom post processing volume prefab from the VRSL-LocalUIControlPanel prefab.
-  VRSL-LocalUIControlPanel will now hide the bloom slider if it cannot find the bloom post processing volume prefab or it's "Bloom Animator" variable is null.
- Fixed bug where you could not edit multiple VRSL scripts at once.

## 2.4.5 Change Log
- Re-Added Texture Sampling features for the AudioLink Discoball.
- Added the "Singal Detection System" for interpolation CRT shaders. This system will allow users to disable VRSL DMX if pixels that are not related to the VRSL DMX Grid node are detected (in cases of the video player freezing or disconnecting or an invalid video format was inputted.) This system is disabled by default but can be enabled in the inspector of any of the interpolation CRTs.

## 2.4.4 Change Log
- Added per fixture toggle to disable black-to-white conversion when texture sampling mode is enabled on audiolink fixtures.

## 2.4.3 Change Log
- Added Global Intensity Blend property to all shaders.
- Removed all `.Blend`and `.Blend1` files

## 2.4.2 Change Log
- Changed Movement smoothing algorithm to be framerate-independent.
- Added smoothing multiplier that works in VRChat only to better match smoothing values in Editor. 
- Added extra strobe render textures to reduce the delay between GI and VRSL strobing updates.
- Made version numbers consistent across all editor scripts.
- Fixed package format. (Again)

## 2.4.1 Change Log
- Added ability to switch between dynamic and static strobing for DMX fixtures in the settings of the Strobe Timings CRT. This will switch strobe channels from the smooth variable speed strobing channel to a 3 speed consistent strobe channel. The 3 speed strobing will be slightly more performant and should also appear more consistent at lower frame rates.
- Added the ability to quickly make changes to any of the CRT materials for the DMX and AudioLink Custom Render Textures inside of the VRSL Control Panel. It is listed under options and allows users to view and edit the materials that the custom render textures use. This will allow for adjusting global dmx settings such as range of smoothing for movement on moving heads as well as the maximum and minmum strobe speeds.
- Moved some files around in preperation for the VRSL GI release.

# NOTE: This version of VRSL has changed ALOT of the backend (under-the-hood). If you are production sensitive project, please continue to use [v2.2](https://github.com/AcChosen/VR-Stage-Lighting/releases/tag/v2.2.0) until you feel your project is ready to update to 2.4. If not, please update to this version as soon as you can!~

## v2.3.0 - February 15th, 2023
### New Features
- All DMX Grid textures are now global textures set with VRCShader.SetGlobalTexture(), which gives all shaders in a scene/instance access to all 4 DMX Grid textures at all times. This allows for custom VRSL shaders to be created without having to manage a bunch of render textures in the material's inspector. This also allows avatar shaders to have a wider range of channels to read from and allows a much more performant way of getting the textures to the avatars without relying on a grabpass.
- Avatar testing scenes have been created to test your VRSL DMX compatible avatar using pre-recorded video of arbitrary 5-channel dmx data. This should make it easier to test things without having to run a full DMX setup.

### Changes and Bugfixes
- The UsharpVideo DMX reader used a version of standard shader on the reading screen that was slightly affected by enviormental lighting, which sometimes affected the data the camera was trying to read. This has been fixed by replacing the shader with a properly unlit one.




## v2.2.0 - November 30th, 2022
### New Features
- Created this changelog!
- VR Stage Lighting is now a VPM package to be used with the VRChat creator companion. This is now the officially supported way of installing VR Stage Lighting.
- Added scene based depth light dependency toggle in control panel. Allows VR Stage Lighting shaders to become "Quest Compatible" by removing the reliance on the depth texture to function. This feature is also functional with PC.
- Added scene based 3D noise toggle in control panel. Allows ability to toggle the 3D and 2D noise features of volumetric shaders to reduce overhead on the fragment shaders. Useful for improving performance on Quest.
- Added support for AudioLink Theme Colors on all audiolink compatible lights.
- Added color chord support for audiolink disco ball.
- Added VRSL Stencil Masks. These 3D meshs will block or "mask" any and all VRSL projection and volumetric shaders. This is useful for preventing VRSL lights from leaking into adjacent rooms and hallways.

### Changes and Bugfixes
- This version of VRSL now requires AudioLink 0.3.0 or newer.
- Fixed the audiolink washlight volumetric from clipping into the fixture.
- Added a proper spawn button for the "VRSL Edition" of the AudioLink Prefab.



