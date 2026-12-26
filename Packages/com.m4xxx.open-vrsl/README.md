# Open VRSL

Stage lighting for VRChat worlds, controlled by DMX or AudioLink. Works on PC, Android and iOS.

<img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/stage-pc.jpg" width="100%" alt="A stage with moving lights, lasers, light bars, strobes and blinders">

- **DMX**: control the lights live from lighting software.
- **AudioLink**: the lights react to the music. No extra software needed.
- **Moving lights, lasers, light bars, strobes, disco balls and more**: [see all fixtures](#fixtures).

Open VRSL is an **unofficial community fork** of [VR Stage Lighting (VRSL)](https://github.com/AcChosen/VR-Stage-Lighting) by AcChosen. It is not made or supported by AcChosen. Please [report problems here](https://github.com/M4XXX/open-vrsl/issues), not in the original project or its Discord.

> **Beta:** Android and iOS builds work, but have not been tested on real devices yet.

**Contents:** [Install](#install) · [Quick start](#quick-start) · [Fixtures](#fixtures) · [Other tools](#other-tools) · [Android and iOS](#android-and-ios) · [Switch from the original VRSL](#switch-from-the-original-vrsl) · [Help](#help) · [Credits](#credits)

## Install

You need Unity 2022.3 and the VRChat Worlds SDK 3.9.0 or newer. AudioLink is installed automatically.

1. Open the [Open VRSL listing](https://m4xxx.github.io/open-vrsl/) and click **Add to VCC**, or add this community repository in VCC or ALCOM: `https://m4xxx.github.io/open-vrsl/index.json`
2. Turn on pre-release packages in the settings.
3. Add **Open VRSL** to your world project.

Already using VRSL? Read [how to switch](#switch-from-the-original-vrsl) first.

## Quick start

In Unity, open **VRSL > Control Panel** and click **Spawn VRSL Local UI Control Panel Prefab!** Every scene needs this prefab once.

### Lights that react to music (AudioLink)

1. In the control panel window, open **Show AudioLink Prefab Spawn Buttons**.
2. Click **Spawn VRSL AudioLink Prefab** and connect your music or video player to it.
3. Click a fixture, for example **SpotLight**, and place it in your scene.
4. Choose its color, frequency band and delay in the inspector.

Colors can also come from ColorChord, the AudioLink theme or a texture.

### Lights controlled by lighting software (DMX)

1. Set **DMX Grid Mode** at the top of the window to match your grid software.
2. Open the DMX prefab spawn buttons and add a reader: a video player screen for VRChat, or the TekOSC reader to test in the Unity editor.
3. Add fixtures and give each one its DMX channel and universe in the inspector.
4. Send DMX with a grid node, for example the open source [HNode](https://github.com/Happyrobot33/HNode) or AcChosen's paid [Grid Node](https://gumroad.com/l/xYaPu).

For working examples, open the scenes in `Runtime/Example Scenes`.

## Fixtures

<table>
<tr><th width="50%">PC</th><th width="50%">Quest, Android and iOS</th></tr>
<tr><td colspan="2"><b>Moving spotlight</b> (DMX, AudioLink)<br>Moves, zooms and projects gobos (light patterns) with a visible beam. Use it for sharp beams and shapes on the floor or crowd.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/spotlight-pc.jpg" width="420" alt="Moving spotlight on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/spotlight-mobile.jpg" width="420" alt="Moving spotlight on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Moving washlight</b> (DMX, AudioLink)<br>Moves and zooms with a wide, soft beam. Use it to fill a stage with color.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/washlight-pc.jpg" width="420" alt="Moving washlight on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/washlight-mobile.jpg" width="420" alt="Moving washlight on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Laser</b> (DMX, AudioLink)<br>A cone or flat fan of beams. Set the beam count, thickness, width, length and scrolling. Comes with a housing that matches the other fixtures, and custom laser meshes.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/laser-pc.jpg" width="420" alt="Laser on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/laser-mobile.jpg" width="420" alt="Laser on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Par light</b> (DMX, AudioLink)<br>A fixed light with a soft round projection. Use it to color walls, floors and stage edges.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/parlight-pc.jpg" width="420" alt="Par light on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/parlight-mobile.jpg" width="420" alt="Par light on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Blinder</b> (DMX, AudioLink)<br>A bright fixed light with a lens flare and a wide projection. Use it to light up the crowd on a drop.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/blinder-pc.jpg" width="420" alt="Blinder on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/blinder-mobile.jpg" width="420" alt="Blinder on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>6x4 strobe</b> (DMX, AudioLink)<br>A panel of 24 lamps with color and strobe control. With AudioLink, it flashes on loud beats.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/strobe-pc.jpg" width="420" alt="6x4 strobe on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/strobe-mobile.jpg" width="420" alt="6x4 strobe on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Flasher</b> (DMX, AudioLink)<br>A bright flash in the shape of the fixture, controlled by one DMX channel. Use many of them for sparkle effects.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/flasher-pc.jpg" width="420" alt="Flasher on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/flasher-mobile.jpg" width="420" alt="Flasher on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Light bar</b> (DMX, AudioLink)<br>A glowing bar in one color. Use it to outline stages, booths and trusses.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/lightbar-pc.jpg" width="420" alt="Light bar on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/lightbar-mobile.jpg" width="420" alt="Light bar on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Multi light bar</b> (DMX, AudioLink)<br>A bar with one color and 12 lamps that dim separately. With AudioLink, there is one prefab for each pattern: chase, from the center, level meter and bass to treble.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/multibar-pc.jpg" width="420" alt="Multi light bar on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/multibar-mobile.jpg" width="420" alt="Multi light bar on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Pixel tube</b> (DMX, AudioLink)<br>A slim tube with one color and 16 pixels that dim separately. Use it for chases, or to draw lines and shapes on a stage.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/pixeltube-pc.jpg" width="420" alt="Pixel tube on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/pixeltube-mobile.jpg" width="420" alt="Pixel tube on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Hybrid strobe</b> (DMX, AudioLink)<br>A tilting strobe with 12 color plates and a white line in the middle. Plates and line have their own patterns and flashes.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/hybridstrobe-pc.jpg" width="420" alt="Hybrid strobe on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/hybridstrobe-mobile.jpg" width="420" alt="Hybrid strobe on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Beam bar</b> (DMX, AudioLink)<br>A tilting bar with 10 narrow beams. Use it for walls and curtains of light.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/beambar-pc.jpg" width="420" alt="Beam bar on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/beambar-mobile.jpg" width="420" alt="Beam bar on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Beam mover</b> (DMX, AudioLink)<br>A moving head with a thin, bright beam. The prism splits it into 3 to 8 beams that can rotate.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/beammover-pc.jpg" width="420" alt="Beam mover on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/beammover-mobile.jpg" width="420" alt="Beam mover on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Matrix panel</b> (DMX, AudioLink)<br>A panel of 8x8 lamps with patterns, letters and numbers. Place several next to each other to write words.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/matrixpanel-pc.jpg" width="420" alt="Matrix panel on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/matrixpanel-mobile.jpg" width="420" alt="Matrix panel on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Kinetic ball and tube</b> (DMX, AudioLink)<br>Glowing balls and tubes that move up and down on a cable. Use many of them to make waves above the crowd.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/kinetic-pc.jpg" width="420" alt="Kinetic ball and tube on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/kinetic-mobile.jpg" width="420" alt="Kinetic ball and tube on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>CO2 jet, spark machine, flame machine and confetti blower</b> (DMX, AudioLink)<br>Stage effects without particle systems. With AudioLink, CO2, sparks and flames fire on loud beats and the confetti blower runs all the time.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/effects-pc.jpg" width="420" alt="CO2 jet, spark machine, flame machine and confetti blower on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/effects-mobile.jpg" width="420" alt="CO2 jet, spark machine, flame machine and confetti blower on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Disco ball</b> (DMX, AudioLink)<br>Projects rotating dots onto the whole room, controlled by one DMX channel.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/discoball-pc.jpg" width="420" alt="Disco ball on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/discoball-mobile.jpg" width="420" alt="Disco ball on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Surface shader example</b> (DMX)<br>Makes your own meshes glow with DMX, for example signs, screens or floors.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/surface-pc.jpg" width="420" alt="Surface shader example on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/surface-mobile.jpg" width="420" alt="Surface shader example on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Truss</b> (Static mesh)<br>A truss piece to hang your fixtures on. The lights in the picture are washlights.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/truss-pc.jpg" width="420" alt="Truss on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/truss-mobile.jpg" width="420" alt="Truss on Quest, Android and iOS"></td></tr>
</table>

The DMX channels of the pixel tube, hybrid strobe, beam bar, beam mover, matrix panel, kinetic lights and stage effects are listed in [Stage effects](https://github.com/M4XXX/open-vrsl/blob/main/docs/stage-effects.md).

All pictures on this page were rendered in Unity, not captured on a headset or phone. PC uses HDR, bloom and color grading. The mobile pictures use the mobile shaders without HDR and post-processing.

## Other tools

- **In-world control panel**: players can change the brightness and quality of each light type. You can lock the quality settings.
- **DMX grid readers**: horizontal, vertical and legacy grids with up to 9 universes.
- **Stencil masks**: box, sphere, cylinder and capsule shapes that hide beams and projections, for example to keep light out of the next room.
- **Patch export**: write your fixture list as JSON, MVR or PDF. Use **VRSL > Save Patch Data**, then **VRSL > Export**.

## Android and iOS

<img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/stage-mobile.jpg" width="700" alt="The same stage with the mobile shaders">

The stage from the top of this page with the mobile shaders.

You can build the same scene for PC, Android and iOS. The example scenes build for all three, but mobile has not been tested on real devices yet. Try your world on a Quest or phone before you publish it, and [report problems](https://github.com/M4XXX/open-vrsl/issues).

| Feature | PC | Android and iOS |
|---|---|---|
| Light beams | Yes | Yes, without noise |
| Projections, disco balls | Yes | Yes, with SDK 3.9.0 or newer |
| Projections in mirrors | With a depth light | No |

On mobile, projections and disco balls are drawn without HDR. They look flatter on surfaces with strong patterns.

Your scene needs the VRSL control panel prefab. It requests the depth texture that projections are drawn with. This costs an extra depth pass, so if your world is too heavy on mobile, open **VRSL > Control Panel** and turn off **Use Depth Texture On Android And iOS**. Projections and disco balls are then hidden on mobile only.

### Do I still need the depth light?

Not with SDK 3.9.0 or newer, unless projections should also show in PC mirrors. If a dark ball still appears under your world, remove the depth light.

## Switch from the original VRSL

The two packages contain the same assets, so they cannot be installed side by side.

1. Back up your project and close Unity.
2. Add **Open VRSL**. This removes **VR Stage Lighting** from the project. If it is still listed, remove it yourself.
3. Open the project.

Your scenes, prefabs and materials keep their references. Two things to watch for:

- **Add-ons** that depend on `com.acchosen.vr-stage-lighting`, such as VRSL GI, are not supported yet.
- **Custom shaders** that include files from `Packages/com.acchosen.vr-stage-lighting/` need the path `Packages/com.m4xxx.open-vrsl/`.

## Help

- **Guides**: the [original wiki](https://github.com/AcChosen/VR-Stage-Lighting/wiki) covers setup, fixtures and the DMX grid, and still applies.
- **Problems and ideas**: [open an issue](https://github.com/M4XXX/open-vrsl/issues).
- **What's new**: see the [changelog](https://github.com/M4XXX/open-vrsl/blob/main/CHANGELOG.md).

## Credits

VRSL was created by [AcChosen](https://github.com/AcChosen), who you can support on [Patreon](https://www.patreon.com/ac_chosen). Thanks to everyone who [contributed to VRSL](https://github.com/AcChosen/VR-Stage-Lighting/graphs/contributors), and to towneh, Miniontoby and fundale for changes included in this fork.

Released under the [MIT License](https://github.com/M4XXX/open-vrsl/blob/main/LICENSE).
