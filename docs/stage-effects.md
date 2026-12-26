# Stage effects

Channels and settings of the lights in the `Stage Effects` prefab folders. The easiest way to place them is **VRSL > Control Panel**.

## DMX

- **Moving lights need a start channel of 1, 14, 27 and so on (steps of 13).** This applies to the hybrid strobe, beam bar and beam mover, because the movement speed is read from the last channel of a block of 13. The kinetic lights use the speed of the block they are in.
- Strobe, dimmer and color channels work like those of the other fixtures.
- Pattern channels have 8 steps of 32 values. Pattern speed: 0 stops, 1 to 127 runs forward, 128 to 255 runs backward.

| Channel | Pixel tube (19) | Hybrid strobe (13) | Beam bar (13) | Beam mover (13) | Matrix panel (8) | Kinetic ball, tube (6) | CO2, sparks, flame, confetti (5) |
|---|---|---|---|---|---|---|---|
| 1 | Red | Tilt | Tilt | Pan | Dimmer | Height | Amount |
| 2 | Green | Plate dimmer | Zoom | Fine pan | Strobe | Dimmer | Red |
| 3 | Blue | Plate strobe | Dimmer | Tilt | Red | Strobe | Green |
| 4 | Pixel 1 | Red | Strobe | Fine tilt | Green | Red | Blue |
| 5 | Pixel 2 | Green | Red | Zoom | Blue | Green | Height |
| 6 | Pixel 3 | Blue | Green | Dimmer | Pattern | Blue | |
| 7 | Pixel 4 | Plate pattern | Blue | Strobe | Pattern speed | | |
| 8 | Pixel 5 | Line dimmer | Pattern | Red | Character | | |
| 9 | Pixel 6 | Line strobe | Pattern speed | Green | | | |
| 10 | Pixel 7 | Line pattern | Not used | Blue | | | |
| 11 | Pixel 8 | Pattern speed | Not used | Prism rotation | | | |
| 12 | Pixel 9 | Not used | Not used | Prism | | | |
| 13 | Pixel 10 | Movement speed | Movement speed | Movement speed | | | |
| 14 to 19 | Pixel 11 to 16 | | | | | | |

### Patterns

| Value | Hybrid strobe, beam bar | Matrix panel |
|---|---|---|
| 0 to 31 | All lamps | All lamps |
| 32 to 63 | Chase | Character |
| 64 to 95 | From the center | Rings |
| 96 to 127 | Back and forth | Rows |
| 128 to 159 | Alternate | Columns |
| 160 to 191 | Random | Checkerboard |
| 192 to 223 | Wave | Sparkle |
| 224 to 255 | Fill | Diagonal wave |

**Prism:** 0 to 31 is one beam, 32 to 95 gives 3 beams. Each further step of 32 adds one, up to 8 beams from 224.

**Character:** space, numbers, capital letters and common symbols. The value is (ASCII code - 32) x 4, for example A = 132, B = 136, 0 = 64.

## AudioLink

Set the color, frequency band and delay in the inspector. The pattern is set in the material: chase, from the center, level meter, bass to treble or flash. The matrix panel has rings, a level meter, columns and characters.

To use different patterns or characters in one scene, duplicate the material and give it to the renderers of that light. Add the new material to the fixture materials of the VRSL control panel, so that its brightness slider also works for it.

CO2, sparks and flames start when the music in the chosen band is loud. If they fire too rarely or too often, change the band multiplier.
