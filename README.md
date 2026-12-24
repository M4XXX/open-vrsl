# Open VRSL

Stage lighting for VRChat worlds, controlled by DMX or AudioLink.

Open VRSL is an **unofficial community fork** of [VR Stage Lighting (VRSL)](https://github.com/AcChosen/VR-Stage-Lighting) by AcChosen. It is not made or supported by AcChosen. Please report problems with this fork [here](https://github.com/M4XXX/open-vrsl/issues), not in the original project or its Discord.

![Lights in action](https://user-images.githubusercontent.com/107726700/194073714-4685c990-a23b-474d-b2a5-beff83d9e8c8.gif)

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
