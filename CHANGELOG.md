# Open VRSL - Changelog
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



