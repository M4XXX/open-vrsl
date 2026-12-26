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



