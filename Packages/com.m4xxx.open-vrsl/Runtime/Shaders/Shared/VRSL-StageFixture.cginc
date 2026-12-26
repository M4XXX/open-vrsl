#ifndef VRSL_STAGE_FIXTURE
#define VRSL_STAGE_FIXTURE
//Shared by all stage effect fixtures: pixel tube, hybrid strobe, beam bar, beam mover, matrix panel, kinetic lights and effect machines.
//Movement and lamp colors are calculated per vertex. The meshes store the number of the lamp and the moving part of each vertex.
//Lamps of a housing: uv0.x = lamp number, uv0.y = 1 (0 = housing). Moving part: uv1.x (0 = fixed).
//
//DMX channels:
//Tube:     1-3 RGB, 4-19 dimmer of each pixel
//Strobe:   1 tilt, 2 plate dimmer, 3 plate strobe, 4-6 RGB, 7 plate pattern, 8 line dimmer, 9 line strobe, 10 line pattern, 11 pattern speed, 13 movement speed
//Beam bar: 1 tilt, 2 zoom, 3 dimmer, 4 strobe, 5-7 RGB, 8 pattern, 9 pattern speed, 13 movement speed
//Head:     1-2 pan, 3-4 tilt, 5 zoom, 6 dimmer, 7 strobe, 8-10 RGB, 11 prism rotation, 12 prism, 13 movement speed
//Matrix:   1 dimmer, 2 strobe, 3-5 RGB, 6 pattern, 7 pattern speed, 8 character
//Kinetic:  1 height, 2 dimmer, 3 strobe, 4-6 RGB
//Effect:   1 amount, 2-4 RGB, 5 height

#include "UnityCG.cginc"
#define VRSL_FLARE
#include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-Defines.cginc"
#ifdef VRSL_AUDIOLINK
    #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/AudioLink/Shared/VRSL-AudioLink-Functions.cginc"
#else
    #include "Packages/com.m4xxx.open-vrsl/Runtime/Shaders/Shared/VRSL-DMXFunctions.cginc"
#endif

float4 _Pivot;
float _Pattern, _LinePattern, _PatternSpeed, _Character, _Prism, _PrismSpeed;
float _DropMin, _DropMax, _Height;
float _SweepTilt, _SweepPan, _SweepSpeed, _SweepSpread, _TiltOffset, _PanOffset, _HeightFromMusic;
sampler2D _FontTex;

float StageHash(float n)
{
    return frac(sin(n * 12.9898 + 4.1414) * 43758.5453);
}

//////////////////////////////////////// Input: DMX or AudioLink ////////////////////////////////////////
#ifdef VRSL_AUDIOLINK
    float StageMusic(float band, float delay)
    {
        return AudioLinkLerp3_g5(band, clamp(getDelay() + delay, 0.0, 126.0));
    }
    float StageMusicSmooth()
    {
        return checkIfAudioLink() > 0 ? saturate(AudioLinkData(ALPASS_FILTEREDAUDIOLINK + uint2(3, (uint)getBand())).r * getBandMultiplier()) : 1.0;
    }
    float StageChannel(uint channel, float standby) { return standby; }
    float StageChannelSmooth(uint channel, float standby) { return standby; }
    float StageStrobe(uint channel) { return 1.0; }
    float StagePhase(uint channel) { return _Time.y * _PatternSpeed; }
    float StageSweep(float speed)
    {
        float3 center = unity_ObjectToWorld._m03_m13_m23;
        return fmod(_Time.y * _SweepSpeed * speed, 6.28318531) + (center.x + center.z) * _SweepSpread;
    }
#else
    //The channel is counted from 0, starting at the first channel of the fixture. Without DMX, the standby value is used.
    float StageChannel(uint channel, float standby)
    {
        return isDMX() == 1 ? getValueAtCoords(getDMXChannel() + channel, _Udon_DMXGridRenderTexture) : standby;
    }
    float StageChannelSmooth(uint channel, float standby)
    {
        return isDMX() == 1 ? getValueAtCoords(getDMXChannel() + channel, _Udon_DMXGridRenderTextureMovement) : standby;
    }
    float StageStrobe(uint channel)
    {
        return isDMX() == 1 && isStrobe() == 1 ? getValueAtCoords(getDMXChannel() + channel, _Udon_DMXGridStrobeOutput) : 1.0;
    }
    //0 stops the pattern, 1 to 127 runs it forward and 128 to 255 backward.
    float StagePhase(uint channel)
    {
        float phase = _Time.y * _PatternSpeed;
        if(isDMX() == 1)
        {
            phase = getValueAtCoordsRaw(getDMXChannel() + channel, _Udon_DMXGridSpinTimer) * 4.0;
            phase = getValueAtCoords(getDMXChannel() + channel, _Udon_DMXGridRenderTexture) > 0.5 ? -phase : phase;
        }
        return phase;
    }
#endif

float3 StageRGB(uint channel)
{
    return float3(StageChannel(channel, 1.0), StageChannel(channel + 1, 1.0), StageChannel(channel + 2, 1.0));
}
float StageDimmer(uint channel)
{
    float dimmer = StageChannel(channel, 1.0);
    return dimmer * dimmer;
}
//Splits a channel into steps, such as 8 patterns of 32 values each.
float StageStep(uint channel, float count, float standby)
{
    float value = StageChannel(channel, -1.0);
    return value < 0.0 ? standby : clamp(floor(value * 255.0 / 256.0 * count + 0.02), 0.0, count - 1.0);
}
float3 StageTint()
{
    float3 tint = getEmissionColor().rgb;
    return tint / max(1.0, max(tint.r, max(tint.g, tint.b))); //Keeps the hue of very bright colors
}
float StageMaster()
{
    return getGlobalIntensity() * getFinalIntensity() * _UniversalIntensity;
}

//////////////////////////////////////// Patterns ////////////////////////////////////////
//Brightness of a lamp in a row of lamps. With AudioLink, the patterns follow the music.
float StageRowPattern(float pattern, float lamp, float count, float phase)
{
    float result = 1.0;
    float center = abs(lamp - (count - 1.0) * 0.5) / (count * 0.5);
    #ifdef VRSL_AUDIOLINK
    if(checkIfAudioLink() > 0)
    {
        //0 all lamps, 1 chase, 2 from the center, 3 level meter, 4 bass to treble, 5 flash
        float band = pattern > 3.5 && pattern < 4.5 ? floor(lamp / count * 4.0) : getBand();
        float delay = pattern > 0.5 && pattern < 1.5 ? lamp / count * 48.0 : (pattern > 1.5 && pattern < 2.5 ? center * 30.0 : 0.0);
        float level = StageMusic(band, delay);
        result = level * level;
        if(pattern > 2.5 && pattern < 3.5) { result = saturate(level * count - lamp); }
        else if(pattern > 4.5) { result = smoothstep(0.35, 0.7, level); }
        else if(pattern < 0.5) { result = level; }
        result = saturate(result * getBandMultiplier());
    }
    else
    #endif
    {
        //0 all lamps, 1 chase, 2 from the center, 3 back and forth, 4 alternate, 5 random, 6 wave, 7 fill
        float position = lamp / count;
        if(pattern > 6.5) { result = step(position, frac(phase)); }
        else if(pattern > 5.5) { result = 0.5 + 0.5 * sin((phase - position * 2.0) * 6.28318531); }
        else if(pattern > 4.5) { result = step(0.6, StageHash(lamp + fmod(floor(phase * 8.0), 512.0) * 17.0)); }
        else if(pattern > 3.5) { result = step(0.5, frac(phase + lamp * 0.5 + 0.01)); }
        else if(pattern > 2.5) { result = saturate(1.6 - abs(lamp - abs(frac(phase * 0.5) * 2.0 - 1.0) * (count - 1.0))); }
        else if(pattern > 1.5) { result = saturate(1.0 - frac(phase - center) * 2.5); }
        else if(pattern > 0.5) { result = saturate(1.0 - frac(phase - position) * 2.5); }
    }
    return result;
}
//8 x 8 lamps, counted from the top left. Characters are in ASCII order, from the space (0) to the underscore (63).
float StageMatrixPattern(float pattern, float lamp, float phase, float character)
{
    float row = floor((lamp + 0.5) / 8.0);
    float column = lamp - row * 8.0;
    float2 fromCenter = float2(column, row) - 3.5;
    float ring = length(fromCenter) / 5.0;
    float cellRow = floor((character + 0.5) / 8.0);
    float2 cell = float2(character - cellRow * 8.0, cellRow);
    float letter = tex2Dlod(_FontTex, float4((cell.x * 8.0 + column + 0.5) / 64.0, 1.0 - (cell.y * 8.0 + row + 0.5) / 64.0, 0, 0)).r;
    float result = 1.0;
    float music = 1.0;
    #ifdef VRSL_AUDIOLINK
    if(checkIfAudioLink() > 0)
    {
        //2 rings and 4 columns travel with the music, 3 is a level meter for each of the 4 bands.
        float delay = pattern > 1.5 && pattern < 2.5 ? ring * 32.0 : (pattern > 3.5 && pattern < 4.5 ? column * 5.0 : 0.0);
        bool meter = pattern > 2.5 && pattern < 3.5;
        float level = StageMusic(meter ? floor(column * 0.5 + 0.01) : getBand(), delay);
        music = meter ? saturate(level * 8.0 - (7.0 - row)) : level * level;
        music = saturate(music * getBandMultiplier());
        pattern = pattern > 1.5 && pattern < 4.5 ? 0.0 : pattern;
    }
    #endif
    //0 all lamps, 1 character, 2 rings, 3 rows, 4 columns, 5 checkerboard, 6 sparkle, 7 diagonal wave
    if(pattern > 6.5) { result = 0.5 + 0.5 * sin((phase - (column + row) / 14.0) * 6.28318531); result *= result; }
    else if(pattern > 5.5) { result = step(0.75, StageHash(lamp + fmod(floor(phase * 8.0), 512.0) * 67.0)); }
    else if(pattern > 4.5) { result = step(0.5, frac((column + row) * 0.5 + floor(phase * 2.0) * 0.5 + 0.01)); }
    else if(pattern > 3.5) { result = saturate(1.0 - frac(phase - column / 8.0) * 2.5); }
    else if(pattern > 2.5) { result = saturate(1.0 - frac(phase - row / 8.0) * 2.5); }
    else if(pattern > 1.5) { result = saturate(1.0 - frac(phase - ring) * 2.0); }
    else if(pattern > 0.5) { result = letter; }
    return result * music;
}

//////////////////////////////////////// Lamp colors ////////////////////////////////////////
float3 StageLamp(float lamp)
{
    float3 light = 1.0;
    #if defined(_FIXTURE_TUBE)
        light = StageRGB(0) * StageDimmer(3 + (uint)(lamp + 0.5)) * StageTint();
        #ifdef VRSL_DMX
            light *= isDMX() == 1 ? 1.0 : StageRowPattern(_Pattern, lamp, 16.0, _Time.y * _PatternSpeed);
        #else
            light *= StageRowPattern(_Pattern, lamp, 16.0, _Time.y * _PatternSpeed);
        #endif
    #elif defined(_FIXTURE_STROBE)
        float phase = StagePhase(10);
        float3 plates = StageRGB(3) * StageDimmer(1) * StageStrobe(2) * StageRowPattern(StageStep(6, 8.0, _Pattern), fmod(lamp, 6.0), 6.0, phase) * StageTint();
        float3 whiteLine = StageDimmer(7) * StageStrobe(8) * StageRowPattern(StageStep(9, 8.0, _LinePattern), lamp - 12.0, 12.0, phase);
        light = lamp > 11.5 ? whiteLine : plates;
    #elif defined(_FIXTURE_BEAMBAR)
        light = StageRGB(4) * StageDimmer(2) * StageStrobe(3) * StageRowPattern(StageStep(7, 8.0, _Pattern), lamp, 10.0, StagePhase(8)) * StageTint();
    #elif defined(_FIXTURE_HEAD)
        light = StageRGB(7) * StageDimmer(5) * StageStrobe(6) * StageRowPattern(_Pattern, 0.0, 1.0, 0.0) * StageTint();
    #elif defined(_FIXTURE_MATRIX)
        light = StageRGB(2) * StageDimmer(0) * StageStrobe(1) * StageMatrixPattern(StageStep(5, 8.0, _Pattern), lamp, StagePhase(6), StageStep(7, 64.0, _Character)) * StageTint();
    #elif defined(_FIXTURE_KINETIC)
        light = StageRGB(3) * StageDimmer(1) * StageStrobe(2) * StageRowPattern(_Pattern, 7.0 - lamp, 8.0, _Time.y * _PatternSpeed) * StageTint();
    #else
        light = 0.0;
    #endif
    return light * StageMaster();
}

//////////////////////////////////////// Movement ////////////////////////////////////////
float3 StageRotateX(float3 p, float angle)
{
    float s, c;
    sincos(angle, s, c);
    return float3(p.x, p.y * c - p.z * s, p.y * s + p.z * c);
}
float3 StageRotateY(float3 p, float angle)
{
    float s, c;
    sincos(angle, s, c);
    return float3(p.x * c + p.z * s, p.y, p.z * c - p.x * s);
}
//Angles in radians.
float StageTilt()
{
    #ifdef VRSL_AUDIOLINK
        float tilt = _TiltOffset + sin(StageSweep(1.0)) * _SweepTilt;
    #else
        #if defined(_FIXTURE_HEAD)
            float value = StageChannelSmooth(2, 0.5) + (allowFineChannels() == 1 ? StageChannelSmooth(3, 0.0) / 256.0 : 0.0);
        #else
            float value = StageChannelSmooth(0, 0.5);
        #endif
        float tilt = (value * 2.0 - 1.0) * abs(getMinMaxTilt());
        tilt = (checkTiltInvertZ() == 1 ? -tilt : tilt) + getOffsetX();
    #endif
    return radians(tilt);
}
float StagePan()
{
    #ifdef VRSL_AUDIOLINK
        float pan = _PanOffset + sin(StageSweep(0.61)) * _SweepPan;
    #else
        float value = StageChannelSmooth(0, 0.5) + (allowFineChannels() == 1 ? StageChannelSmooth(1, 0.0) / 256.0 : 0.0);
        float pan = (value * 2.0 - 1.0) * abs(getMinMaxPan());
        pan = (checkPanInvertY() == 1 ? -pan : pan) + getOffsetY();
    #endif
    return radians(pan);
}
float StageDrop()
{
    #ifdef VRSL_AUDIOLINK
        float height = 0.5 + 0.5 * sin(StageSweep(1.0));
        height = lerp(height, StageMusicSmooth(), _HeightFromMusic);
    #else
        float height = StageChannelSmooth(0, 1.0 - saturate(getOffsetX() / 90.0));
    #endif
    return lerp(_DropMax, _DropMin, height);
}
//Moves a position and a direction of the fixture. Only call it for moving parts.
void StageMove(inout float3 position, inout float3 direction, float part)
{
    #if defined(_FIXTURE_STROBE) || defined(_FIXTURE_BEAMBAR)
        float tilt = -StageTilt();
        position = part > 0.5 ? StageRotateX(position - _Pivot.xyz, tilt) + _Pivot.xyz : position;
        direction = part > 0.5 ? StageRotateX(direction, tilt) : direction;
    #elif defined(_FIXTURE_HEAD)
        float headTilt = StageTilt();
        float pan = StagePan();
        position = part > 1.5 ? StageRotateX(position - _Pivot.xyz, headTilt) + _Pivot.xyz : position;
        direction = part > 1.5 ? StageRotateX(direction, headTilt) : direction;
        position = part > 0.5 ? StageRotateY(position, pan) : position;
        direction = part > 0.5 ? StageRotateY(direction, pan) : direction;
    #elif defined(_FIXTURE_KINETIC)
        position.y -= part > 0.5 ? StageDrop() : 0.0;
    #endif
}
#endif
