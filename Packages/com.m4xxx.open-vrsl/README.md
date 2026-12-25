# Open VRSL

Stage lighting for VRChat worlds, controlled by DMX or AudioLink.

Open VRSL is an **unofficial community fork** of [VR Stage Lighting (VRSL)](https://github.com/AcChosen/VR-Stage-Lighting) by AcChosen. It is not made or supported by AcChosen. Please report problems with this fork [here](https://github.com/M4XXX/open-vrsl/issues), not in the original project or its Discord.

## What's included

DMX lights are controlled live from lighting software. AudioLink lights react to the music without extra software: choose a frequency band and a delay, and use a fixed color, ColorChord, AudioLink theme colors or colors from a texture.

<table>
<tr><th width="50%">PC</th><th width="50%">Quest, Android and iOS</th></tr>
<tr><td colspan="2"><b>Moving spotlight</b> (DMX, AudioLink)<br>Moves, zooms and projects gobos (light patterns) with a visible beam. Use it for sharp beams and shapes on the floor or crowd.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/spotlight-pc.jpg" width="420" alt="Moving spotlight on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/spotlight-mobile.jpg" width="420" alt="Moving spotlight on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Moving washlight</b> (DMX, AudioLink)<br>Moves and zooms with a wide, soft beam. Use it to fill a stage with color.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/washlight-pc.jpg" width="420" alt="Moving washlight on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/washlight-mobile.jpg" width="420" alt="Moving washlight on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Laser</b> (DMX, AudioLink)<br>A cone or flat fan of beams. Set the beam count, thickness, width, length and scrolling. Custom laser meshes are included.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/laser-pc.jpg" width="420" alt="Laser on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/laser-mobile.jpg" width="420" alt="Laser on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Par light</b> (DMX, AudioLink)<br>A fixed light with a soft round projection. Use it to color walls, floors and stage edges.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/parlight-pc.jpg" width="420" alt="Par light on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/parlight-mobile.jpg" width="420" alt="Par light on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Blinder</b> (DMX, AudioLink)<br>A bright fixed light with a lens flare and a wide projection. Use it to light up the crowd on a drop.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/blinder-pc.jpg" width="420" alt="Blinder on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/blinder-mobile.jpg" width="420" alt="Blinder on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>6x4 strobe</b> (DMX, AudioLink)<br>A panel of 24 lamps with color and strobe control. With AudioLink, it flashes on loud beats.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/strobe-pc.jpg" width="420" alt="6x4 strobe on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/strobe-mobile.jpg" width="420" alt="6x4 strobe on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Flasher</b> (DMX, AudioLink)<br>A small flash with a lens flare, controlled by one DMX channel. Use many of them for sparkle effects.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/flasher-pc.jpg" width="420" alt="Flasher on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/flasher-mobile.jpg" width="420" alt="Flasher on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Light bar</b> (DMX, AudioLink)<br>A glowing bar in one color. Use it to outline stages, booths and trusses.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/lightbar-pc.jpg" width="420" alt="Light bar on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/lightbar-mobile.jpg" width="420" alt="Light bar on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Multi light bar</b> (DMX, AudioLink)<br>A bar with one color and 12 lamps that dim separately. With AudioLink, choose a pattern by changing the material: chase, from the center, level meter or bass to treble.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/multibar-pc.jpg" width="420" alt="Multi light bar on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/multibar-mobile.jpg" width="420" alt="Multi light bar on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Disco ball</b> (DMX, AudioLink)<br>Projects rotating dots onto the whole room, controlled by one DMX channel.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/discoball-pc.jpg" width="420" alt="Disco ball on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/discoball-mobile.jpg" width="420" alt="Disco ball on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Surface shader example</b> (DMX)<br>Makes your own meshes glow with DMX, for example signs, screens or floors.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/surface-pc.jpg" width="420" alt="Surface shader example on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/surface-mobile.jpg" width="420" alt="Surface shader example on Quest, Android and iOS"></td></tr>
<tr><td colspan="2"><b>Truss</b> (Static mesh)<br>A truss piece to hang your fixtures on. The lights in the picture are washlights.</td></tr>
<tr><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/truss-pc.jpg" width="420" alt="Truss on PC"></td><td><img src="https://raw.githubusercontent.com/M4XXX/open-vrsl/main/docs/media/fixtures/truss-mobile.jpg" width="420" alt="Truss on Quest, Android and iOS"></td></tr>
</table>

The pictures were rendered in Unity from the included prefabs with the same settings. PC uses HDR, bloom and color grading. The mobile pictures use the mobile shaders without HDR and post-processing. They are not screenshots from a headset or phone.

On mobile, projections and disco balls are drawn without HDR. They look flatter on surfaces with strong patterns.

Also included:

- **Control panel**: players can change the brightness and quality of each light type. The world creator can lock the quality settings.
- **DMX grid readers**: horizontal, vertical and legacy grids, up to 9 universes, and an OSC reader to test your show in the Unity editor.
- **Stencil masks**: box, sphere, cylinder and capsule shapes that hide beams and projections, for example to keep light out of a room.
- **Export**: your fixture list as JSON, MVR or PDF.
- **Example scenes** for DMX and AudioLink.

## Install

You need Unity 2022.3 and the VRChat Worlds SDK, version 3.9.0 or newer for the full Android and iOS support. AudioLink is installed automatically.

1. Open the [Open VRSL listing](https://m4xxx.github.io/open-vrsl/) and click **Add to VCC**, or add `https://m4xxx.github.io/open-vrsl/index.json` as a community repository.
2. Enable pre-release packages in the VCC settings. Open VRSL is in beta.
3. Add **Open VRSL** to your world project.

## Switch from the original VRSL

The two packages contain the same assets, so they cannot be installed side by side.

1. Back up your project and close Unity.
2. Add **Open VRSL**. This removes **VR Stage Lighting** from the project. If it is still listed, remove it yourself.
3. Open the project.

Your scenes, prefabs and materials keep their references. Two things to watch for:

- **Add-ons** that depend on `com.acchosen.vr-stage-lighting`, such as VRSL GI, are not supported yet.
- **Custom shaders** that include files from `Packages/com.acchosen.vr-stage-lighting/` need the path `Packages/com.m4xxx.open-vrsl/`.

## Android and iOS

You can build the same scene for PC, Android and iOS. The example scenes build for all three, but **mobile has not been tested on real devices yet**. Try your world on a Quest or phone before you publish it, and [report problems](https://github.com/M4XXX/open-vrsl/issues).

| Feature | PC | Android and iOS |
|---|---|---|
| Light beams | Yes | Yes, without noise |
| Projections, disco balls | Yes | Yes, with SDK 3.9.0 or newer |
| Projections in mirrors | With a depth light | No |

Your scene needs the VRSL control panel prefab. It requests the depth texture that projections are drawn with. This costs an extra depth pass, so if your world is too heavy on mobile, open **VRSL > Control Panel** and turn off **Use Depth Texture On Android And iOS**. Projections and disco balls are then hidden on mobile only.

### Do I still need the depth light?

Not with SDK 3.9.0 or newer, unless projections should also show in PC mirrors. If a dark ball still appears under your world, remove the depth light.

## Export your DMX patch

Use **VRSL > Save Patch Data**, then **VRSL > Export** to write the fixture list as JSON, MVR or PDF. Channels used by the GPU readback add-on are included.

## Documentation

The [original wiki](https://github.com/AcChosen/VR-Stage-Lighting/wiki) covers setup, fixtures and the DMX grid, and still applies. To send DMX data you need a grid node, for example the open source [HNode](https://github.com/Happyrobot33/HNode) or AcChosen's paid [Grid Node](https://gumroad.com/l/xYaPu).

Changes are listed in the [changelog](https://github.com/M4XXX/open-vrsl/blob/main/CHANGELOG.md).

## Credits

VRSL was created by [AcChosen](https://github.com/AcChosen), who you can support on [Patreon](https://www.patreon.com/ac_chosen). Thanks to everyone who [contributed to VRSL](https://github.com/AcChosen/VR-Stage-Lighting/graphs/contributors), and to towneh, Miniontoby and fundale for changes included in this fork.

Released under the [MIT License](https://github.com/M4XXX/open-vrsl/blob/main/LICENSE).
