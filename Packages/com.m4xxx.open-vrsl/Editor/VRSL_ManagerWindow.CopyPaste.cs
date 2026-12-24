using UnityEngine;
using UnityEngine.UI;
using System.Threading;
using VRSL;

#if UDONSHARP
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon;
#endif

#if UNITY_EDITOR && !COMPILER_UDONSHARP
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine.UIElements;
using System.IO;

#if UDONSHARP
using UdonSharpEditor;
using VRC.Udon.Common;
using VRC.Udon.Common.Interfaces;
#endif

#endif


#if UNITY_EDITOR && !COMPILER_UDONSHARP
namespace VRSL.EditorScripts
{
public partial class VRSL_ManagerWindow
{
    private void CopyPasteFunctionAudioLinkNoBandLaser(AudioLinkListItem copyTofixture, AudioLinkListItem copyFromfixture)
    {
        if(panel == null)
        {
            return;
        }
        if(copyTofixture.laser != null)
        {
            copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
            copyTofixture.P_coneFlatness = copyFromfixture.P_coneFlatness;
            copyTofixture.P_coneXRotation = copyFromfixture.P_coneXRotation;
            copyTofixture.P_coneYRotation = copyFromfixture.P_coneYRotation;
            copyTofixture.P_coneZRotation = copyFromfixture.P_coneZRotation;
            copyTofixture.P_laserCount = copyFromfixture.P_laserCount;
            copyTofixture.P_laserScroll = copyFromfixture.P_laserScroll;
            copyTofixture.P_laserThickness = copyFromfixture.P_laserThickness;
        }
       // copyTofixture.P_band = copyFromfixture.P_band;
        copyTofixture.P_coneLength = copyFromfixture.P_coneLength;
       // copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
       // copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
        copyTofixture.P_bandMultiplier = copyFromfixture.P_bandMultiplier;
        copyTofixture.P_finalIntensity = copyFromfixture.P_finalIntensity;
        copyTofixture.P_globalIntensity = copyFromfixture.P_globalIntensity;
       // copyTofixture.P_coneFlatness = copyFromfixture.P_coneFlatness;
       // copyTofixture.P_coneXRotation = copyFromfixture.P_coneXRotation;
       // copyTofixture.P_coneYRotation = copyFromfixture.P_coneYRotation;
        //copyTofixture.P_coneZRotation = copyFromfixture.P_coneZRotation;
        copyTofixture.P_lightColorTint = copyFromfixture.P_lightColorTint;
       // copyTofixture.P_maxConeLength = copyFromfixture.P_maxConeLength;
        //copyTofixture.P_delay = copyFromfixture.P_delay;
        copyTofixture.P_enableAudioLink = copyFromfixture.P_enableAudioLink;
        copyTofixture.P_enableColorChord = copyFromfixture.P_enableColorChord;
        //copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
      //  copyTofixture.P_selectGOBO = copyFromfixture.P_selectGOBO;
       // copyTofixture.P_laserCount = copyFromfixture.P_laserCount;
      //  copyTofixture.P_laserScroll = copyFromfixture.P_laserScroll;
      //  copyTofixture.P_laserThickness = copyFromfixture.P_laserThickness;
        copyTofixture.P_textureSamplingCoordinates = copyFromfixture.P_textureSamplingCoordinates;
        copyTofixture.P_themeColorTarget = copyFromfixture.P_themeColorTarget;
        copyTofixture.P_enableThemeColorSampling = copyFromfixture.P_enableThemeColorSampling;
        copyTofixture.P_enableColorTextureSampling = copyFromfixture.P_enableColorTextureSampling;
        //copyTofixture.P_spinSpeed = copyFromfixture.P_spinSpeed;
        Debug.Log("VRSL Control Panel: Applying Changes!");
        ApplyChangesToFixtures(true, false, false);
        ResetItems(false);
        Repaint();
    }
    private void CopyPasteFunctionAudioLinkNoBandFixture(AudioLinkListItem copyTofixture, AudioLinkListItem copyFromfixture)
    {
        if(panel == null)
        {
            return;
        }
        if(copyTofixture.light != null)
        {
            copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
            copyTofixture.P_coneLength = copyFromfixture.P_coneLength;
            copyTofixture.P_maxConeLength = copyFromfixture.P_maxConeLength;
            copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
            copyTofixture.P_selectGOBO = copyFromfixture.P_selectGOBO;
            copyTofixture.P_spinSpeed = copyFromfixture.P_spinSpeed;
        }
       // copyTofixture.P_band = copyFromfixture.P_band;


       // copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
        copyTofixture.P_bandMultiplier = copyFromfixture.P_bandMultiplier;
        copyTofixture.P_finalIntensity = copyFromfixture.P_finalIntensity;
        copyTofixture.P_globalIntensity = copyFromfixture.P_globalIntensity;
       // copyTofixture.P_coneFlatness = copyFromfixture.P_coneFlatness;
        //copyTofixture.P_coneXRotation = copyFromfixture.P_coneXRotation;
       // copyTofixture.P_coneYRotation = copyFromfixture.P_coneYRotation;
       // copyTofixture.P_coneZRotation = copyFromfixture.P_coneZRotation;
        copyTofixture.P_lightColorTint = copyFromfixture.P_lightColorTint;

        //copyTofixture.P_delay = copyFromfixture.P_delay;
        copyTofixture.P_enableAudioLink = copyFromfixture.P_enableAudioLink;
        copyTofixture.P_enableColorChord = copyFromfixture.P_enableColorChord;

        //copyTofixture.P_laserCount = copyFromfixture.P_laserCount;
       // copyTofixture.P_laserScroll = copyFromfixture.P_laserScroll;
       // copyTofixture.P_laserThickness = copyFromfixture.P_laserThickness;
        copyTofixture.P_textureSamplingCoordinates = copyFromfixture.P_textureSamplingCoordinates;
        copyTofixture.P_themeColorTarget = copyFromfixture.P_themeColorTarget;
        copyTofixture.P_enableThemeColorSampling = copyFromfixture.P_enableThemeColorSampling;
        copyTofixture.P_enableColorTextureSampling = copyFromfixture.P_enableColorTextureSampling;

        Debug.Log("VRSL Control Panel: Applying Changes!");
        ApplyChangesToFixtures(true, false, false);
        ResetItems(false);
        Repaint();
    }
        private void CopyPasteFunctionAudioLinkLaser(AudioLinkListItem copyTofixture, AudioLinkListItem copyFromfixture)
    {
        if(panel == null)
        {
            return;
        }
        if(copyTofixture.laser != null)
        {
            copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
            copyTofixture.P_coneFlatness = copyFromfixture.P_coneFlatness;
            copyTofixture.P_coneXRotation = copyFromfixture.P_coneXRotation;
            copyTofixture.P_coneYRotation = copyFromfixture.P_coneYRotation;
            copyTofixture.P_coneZRotation = copyFromfixture.P_coneZRotation;
            copyTofixture.P_laserCount = copyFromfixture.P_laserCount;
            copyTofixture.P_laserScroll = copyFromfixture.P_laserScroll;
            copyTofixture.P_laserThickness = copyFromfixture.P_laserThickness;
        }
        copyTofixture.P_band = copyFromfixture.P_band;
        copyTofixture.P_coneLength = copyFromfixture.P_coneLength;

       // copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
        copyTofixture.P_bandMultiplier = copyFromfixture.P_bandMultiplier;
        copyTofixture.P_finalIntensity = copyFromfixture.P_finalIntensity;
        copyTofixture.P_globalIntensity = copyFromfixture.P_globalIntensity;

        copyTofixture.P_lightColorTint = copyFromfixture.P_lightColorTint;
       // copyTofixture.P_maxConeLength = copyFromfixture.P_maxConeLength;
        copyTofixture.P_delay = copyFromfixture.P_delay;
        copyTofixture.P_enableAudioLink = copyFromfixture.P_enableAudioLink;
        copyTofixture.P_enableColorChord = copyFromfixture.P_enableColorChord;
        copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
        //copyTofixture.P_selectGOBO = copyFromfixture.P_selectGOBO;

        copyTofixture.P_textureSamplingCoordinates = copyFromfixture.P_textureSamplingCoordinates;
        copyTofixture.P_themeColorTarget = copyFromfixture.P_themeColorTarget;
        copyTofixture.P_enableThemeColorSampling = copyFromfixture.P_enableThemeColorSampling;
        copyTofixture.P_enableColorTextureSampling = copyFromfixture.P_enableColorTextureSampling;
      //  copyTofixture.P_spinSpeed = copyFromfixture.P_spinSpeed;
        Debug.Log("VRSL Control Panel: Applying Changes!");
        ApplyChangesToFixtures(true, false, false);
        ResetItems(false);
        Repaint();
    }
    private void CopyPasteFunctionAudioLinkFixture(AudioLinkListItem copyTofixture, AudioLinkListItem copyFromfixture)
    {
        if(panel == null)
        {
            return;
        }
        if(copyTofixture.light != null)
        {
            copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
            copyTofixture.P_coneLength = copyFromfixture.P_coneLength;
            copyTofixture.P_maxConeLength = copyFromfixture.P_maxConeLength;
            copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
            copyTofixture.P_selectGOBO = copyFromfixture.P_selectGOBO;
            copyTofixture.P_spinSpeed = copyFromfixture.P_spinSpeed;
        }
        copyTofixture.P_band = copyFromfixture.P_band;
      //  copyTofixture.P_coneLength = copyFromfixture.P_coneLength;
      //  copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
      //  copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
        copyTofixture.P_bandMultiplier = copyFromfixture.P_bandMultiplier;
        copyTofixture.P_finalIntensity = copyFromfixture.P_finalIntensity;
        copyTofixture.P_globalIntensity = copyFromfixture.P_globalIntensity;
       // copyTofixture.P_coneFlatness = copyFromfixture.P_coneFlatness;
       // copyTofixture.P_coneXRotation = copyFromfixture.P_coneXRotation;
        //copyTofixture.P_coneYRotation = copyFromfixture.P_coneYRotation;
       // copyTofixture.P_coneZRotation = copyFromfixture.P_coneZRotation;
        copyTofixture.P_lightColorTint = copyFromfixture.P_lightColorTint;
       // copyTofixture.P_maxConeLength = copyFromfixture.P_maxConeLength;
        copyTofixture.P_delay = copyFromfixture.P_delay;
        copyTofixture.P_enableAudioLink = copyFromfixture.P_enableAudioLink;
        copyTofixture.P_enableColorChord = copyFromfixture.P_enableColorChord;
       // copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
       // copyTofixture.P_selectGOBO = copyFromfixture.P_selectGOBO;
     //   copyTofixture.P_laserCount = copyFromfixture.P_laserCount;
        //copyTofixture.P_laserScroll = copyFromfixture.P_laserScroll;
       // copyTofixture.P_laserThickness = copyFromfixture.P_laserThickness;
        copyTofixture.P_textureSamplingCoordinates = copyFromfixture.P_textureSamplingCoordinates;
        copyTofixture.P_themeColorTarget = copyFromfixture.P_themeColorTarget;
        copyTofixture.P_enableThemeColorSampling = copyFromfixture.P_enableThemeColorSampling;
        copyTofixture.P_enableColorTextureSampling = copyFromfixture.P_enableColorTextureSampling;
       // copyTofixture.P_spinSpeed = copyFromfixture.P_spinSpeed;
        Debug.Log("VRSL Control Panel: Applying Changes!");
        ApplyChangesToFixtures(true, false, false);
        ResetItems(false);
        Repaint();
    }

    private void CopyPasteFunction(DMXListItem copyTofixture, DMXListItem copyFromfixture)
    {
        if(panel == null)
        {
            return;
        }
        copyTofixture.P_enableDMXChannels = copyFromfixture.P_enableDMXChannels;
        copyTofixture.P_enableFineChannels = copyFromfixture.P_enableFineChannels;
        copyTofixture.P_coneLength = copyFromfixture.P_coneLength;
        copyTofixture.P_coneWidth = copyFromfixture.P_coneWidth;
        copyTofixture.P_enableAutoSpin = copyFromfixture.P_enableAutoSpin;
        copyTofixture.P_enableStrobe = copyFromfixture.P_enableStrobe;
        copyTofixture.P_finalIntensity = copyFromfixture.P_finalIntensity;
        copyTofixture.P_globalIntensity = copyFromfixture.P_globalIntensity;
        copyTofixture.P_invertPan = copyFromfixture.P_invertPan;
        copyTofixture.P_invertTilt = copyFromfixture.P_invertTilt;
        copyTofixture.P_isUpsideDown = copyFromfixture.P_isUpsideDown;
        copyTofixture.P_legacyGoboRange = copyFromfixture.P_legacyGoboRange;
        copyTofixture.P_lightColorTint = copyFromfixture.P_lightColorTint;
        copyTofixture.P_maxConeLength = copyFromfixture.P_maxConeLength;
        copyTofixture.P_maxMinPan = copyFromfixture.P_maxMinPan;
        copyTofixture.P_maxMinTilt = copyFromfixture.P_maxMinTilt;
        copyTofixture.P_nineUniverseMode = copyFromfixture.P_nineUniverseMode;
        copyTofixture.P_panOffsetBlueGreen = copyFromfixture.P_panOffsetBlueGreen;
        copyTofixture.P_selectGOBO = copyFromfixture.P_selectGOBO;
        copyTofixture.P_tiltOffsetBlue = copyFromfixture.P_tiltOffsetBlue;
        if(panel.isUsingDMX)
        {
            MassApplyExtendedUniverseStatus();
        }
        Debug.Log("VRSL Control Panel: Applying Changes!");
        ApplyChangesToFixtures(true, false, false);
        ResetItems(false);
        Repaint();
    }
}
}
#endif
