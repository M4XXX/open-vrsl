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
    private void LoadMaterials()
    {
        string dmx_H_CRT_Color_Mat_path = AssetDatabase.GUIDToAssetPath("c23ee34d1d3977548829651c8cceea33");
        string dmx_V_CRT_Color_Mat_path = AssetDatabase.GUIDToAssetPath("d2a0ea204b6092d49971eacf996dcec3");
        string dmx_L_CRT_Color_Mat_path = AssetDatabase.GUIDToAssetPath("9a42fdd188c84e542be2a455485423a8");

        string dmx_H_CRT_Mvmt_Mat_path = AssetDatabase.GUIDToAssetPath("144ac9f77364a7d4ea6e607f40c31505");
        string dmx_V_CRT_Mvmt_Mat_path = AssetDatabase.GUIDToAssetPath("a949afd894bf9384bb57422931f130fc");
        string dmx_L_CRT_Mvmt_Mat_path = AssetDatabase.GUIDToAssetPath("e79b2b00c4751b74ea6dacd87a9f41dd");

        string dmx_H_CRT_Spin_Mat_path = AssetDatabase.GUIDToAssetPath("0de093d844c8ac146b98341787214c64");
        string dmx_V_CRT_Spin_Mat_path = AssetDatabase.GUIDToAssetPath("1e05cea1a32288a47b1612ca4725ae2e");
        string dmx_L_CRT_Spin_Mat_path = AssetDatabase.GUIDToAssetPath("d80a528643bc1c2418a6986cd3cf0141");

        string dmx_H_CRT_StrobeTime_Mat_path = AssetDatabase.GUIDToAssetPath("742ce52797fea8948a8f4c438b0c3b69");
        string dmx_V_CRT_StrobeTime_Mat_path = AssetDatabase.GUIDToAssetPath("05d3c32dd6873684283c962951dc067a");
        string dmx_L_CRT_StrobeTime_Mat_path = AssetDatabase.GUIDToAssetPath("0f235f1aadc897344a6c8b3301b6f79e");

        string dmx_H_CRT_StrobeOut_Mat_path = AssetDatabase.GUIDToAssetPath("038cddd0ea70e1d41ad37272c1e7c31c");
        string dmx_V_CRT_StrobeOut_Mat_path = AssetDatabase.GUIDToAssetPath("fafb9a56ddc548e4dafd9cb0befa0e2e");
        string dmx_L_CRT_StrobeOut_Mat_path = AssetDatabase.GUIDToAssetPath("8af3b80e2a7dd3e458aacc6701d4c657");

        string audiolink_CRT_InterpolationMat_path = AssetDatabase.GUIDToAssetPath("91f76b2e00433a141b2ad6ada0c59a80");

        //  switch(a)
        // {
            //horizontal
            // case 0:
                try{

                    dmx_H_CRT_Color_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_H_CRT_Color_Mat_path, typeof(Material));
                    dmx_H_CRT_Mvmt_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_H_CRT_Mvmt_Mat_path, typeof(Material));
                    dmx_H_CRT_Spin_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_H_CRT_Spin_Mat_path, typeof(Material));
                    dmx_H_CRT_StrobeTime_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_H_CRT_StrobeTime_Mat_path, typeof(Material));
                    dmx_H_CRT_StrobeOut_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_H_CRT_StrobeOut_Mat_path, typeof(Material));
                }
                catch(Exception e)      
                {
                    // loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();
                }
                // break;
            //vertical
            // case 1:
                try{

                    dmx_V_CRT_Color_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_V_CRT_Color_Mat_path, typeof(Material));
                    dmx_V_CRT_Mvmt_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_V_CRT_Mvmt_Mat_path, typeof(Material));
                    dmx_V_CRT_Spin_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_V_CRT_Spin_Mat_path, typeof(Material));
                    dmx_V_CRT_StrobeTime_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_V_CRT_StrobeTime_Mat_path, typeof(Material));
                    dmx_V_CRT_StrobeOut_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_V_CRT_StrobeOut_Mat_path, typeof(Material));
                }
                catch(Exception e)
                {
                    // loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
                // break;
            //legacy
            // case 2:
                try{

                    dmx_L_CRT_Color_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_L_CRT_Color_Mat_path, typeof(Material));
                    dmx_L_CRT_Mvmt_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_L_CRT_Mvmt_Mat_path, typeof(Material));
                    dmx_L_CRT_Spin_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_L_CRT_Spin_Mat_path, typeof(Material));
                    dmx_L_CRT_StrobeTime_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_L_CRT_StrobeTime_Mat_path, typeof(Material));
                    dmx_L_CRT_StrobeOut_Mat = (Material)AssetDatabase.LoadAssetAtPath(dmx_L_CRT_StrobeOut_Mat_path, typeof(Material));
                }
                catch(Exception e)
                {
                    // loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
                // break;
            //audiolink
            // case 3:
                try{

                    audiolink_CRT_InterpolationMat = (Material)AssetDatabase.LoadAssetAtPath(audiolink_CRT_InterpolationMat_path, typeof(Material));
                }
                catch(Exception e)
                {
                    // loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
            //     break;
            // default:
            //     break;
        // }
    }

    private bool LoadFixturePrefabs(int a)
    {
        bool loadSuccessful = true;

        string spot_h_path = AssetDatabase.GUIDToAssetPath("f5be3cfe3f15bfb4e9477904c5af9daf");
        string spot_v_path = AssetDatabase.GUIDToAssetPath("9a6d4144bda0d3c4ba95593af446b653");
        string spot_l_path = AssetDatabase.GUIDToAssetPath("d9cab657bd2dff14ea5425c2c4c4679e");
        string spot_a_path = AssetDatabase.GUIDToAssetPath("2aa50be2d32099842af2903a918a56f7");

        string wash_h_path = AssetDatabase.GUIDToAssetPath("b3e8ff051cc2d684aa255ceccce9b96f");
        string wash_v_path = AssetDatabase.GUIDToAssetPath("88bee1a0ddf090d4bb0721b30240c949");
        string wash_l_path = AssetDatabase.GUIDToAssetPath("41c8453c8957aec4292212174d351a36");
        string wash_a_path = AssetDatabase.GUIDToAssetPath("dd0fe316ce2ca824ead0901561087fd3");


        string blind_h_path, blind_v_path, blind_l_path, blind_a_path;
        string par_h_path, par_v_path, par_l_path, par_a_path;
        string bar_h_path, bar_v_path, bar_l_path, bar_a_path;
        string six_h_path, six_v_path, six_l_path;
        string multibar_h_path, multibar_v_path, multibar_l_path;
        if(legacyFixtures)
        {
            blind_h_path = AssetDatabase.GUIDToAssetPath("e9dde3e86ccb8ca4bb4ecbe35a6fa7b1");
            blind_v_path = AssetDatabase.GUIDToAssetPath("d7a8bacd5310e8e499962549ef931c57");
            blind_l_path = AssetDatabase.GUIDToAssetPath("9310469001d6cdf4db2145f9fddd7933");
            blind_a_path = AssetDatabase.GUIDToAssetPath("269647a339f4d1c47951638c83aa839b");

            par_h_path = AssetDatabase.GUIDToAssetPath("946b3c09cfa93244c90a4b0ac7764b44");
            par_v_path = AssetDatabase.GUIDToAssetPath("2ff8eb277ef9d7047b12d127b2eaeb36");
            par_l_path = AssetDatabase.GUIDToAssetPath("dd7cad5fc7f12624ea58efde5c3cd633");
            par_a_path = AssetDatabase.GUIDToAssetPath("161d81f8a11b22d42ae4e81f522939d3");

            bar_h_path = AssetDatabase.GUIDToAssetPath("96ffbd2a722ae324e892d303e2ee9a2a");
            bar_v_path = AssetDatabase.GUIDToAssetPath("b2a0b640363bc10408fb7a3803939fa0");
            bar_l_path = AssetDatabase.GUIDToAssetPath("b1b81594f59ca5d469ad06808051c682");
            bar_a_path = AssetDatabase.GUIDToAssetPath("c33f8d4d996a9ba47b86d420e4cdb05b");
            
            six_h_path = AssetDatabase.GUIDToAssetPath("46d1954298362974887b80dc3d70ee5f");
            six_v_path = AssetDatabase.GUIDToAssetPath("51b428740444288448e19c88c64d5311");
            six_l_path = AssetDatabase.GUIDToAssetPath("6f5c5d0af7e69e242ad56ac13882e04e");

            multibar_h_path = AssetDatabase.GUIDToAssetPath("c19e8fd46b4abdf49bb7b6cdc62acdde");
            multibar_v_path = AssetDatabase.GUIDToAssetPath("b8873da88b401dd4ab93b061c5ddf750");
            multibar_l_path = AssetDatabase.GUIDToAssetPath("dd68d30b9f0b34442aac2fb4540ae553");
        }
        else
        {
            //5channel modes
            blind_h_path = AssetDatabase.GUIDToAssetPath("5ae312c8e69488842994fd62a7609adc");
            blind_v_path = AssetDatabase.GUIDToAssetPath("94d6ff221dc5748458941750e422114f");
            blind_l_path = AssetDatabase.GUIDToAssetPath("9310469001d6cdf4db2145f9fddd7933");
            blind_a_path = AssetDatabase.GUIDToAssetPath("269647a339f4d1c47951638c83aa839b");

            par_h_path = AssetDatabase.GUIDToAssetPath("6a94fea4f85300a44b9e29ba54430110");
            par_v_path = AssetDatabase.GUIDToAssetPath("3b7bdfab2bd7abf4295be3356f6f3617");
            par_l_path = AssetDatabase.GUIDToAssetPath("dd7cad5fc7f12624ea58efde5c3cd633");
            par_a_path = AssetDatabase.GUIDToAssetPath("161d81f8a11b22d42ae4e81f522939d3");

            bar_h_path = AssetDatabase.GUIDToAssetPath("fbb24c41d42d23c4296c31f5aca73942");
            bar_v_path = AssetDatabase.GUIDToAssetPath("78bf4380452cfbe4aa8154e17a189b28");
            bar_l_path = AssetDatabase.GUIDToAssetPath("b1b81594f59ca5d469ad06808051c682");
            bar_a_path = AssetDatabase.GUIDToAssetPath("c33f8d4d996a9ba47b86d420e4cdb05b");

            six_h_path = AssetDatabase.GUIDToAssetPath("46d1954298362974887b80dc3d70ee5f");
            six_v_path = AssetDatabase.GUIDToAssetPath("51b428740444288448e19c88c64d5311");
            six_l_path = AssetDatabase.GUIDToAssetPath("6f5c5d0af7e69e242ad56ac13882e04e");

            multibar_h_path = AssetDatabase.GUIDToAssetPath("c19e8fd46b4abdf49bb7b6cdc62acdde");
            multibar_v_path = AssetDatabase.GUIDToAssetPath("b8873da88b401dd4ab93b061c5ddf750");
            multibar_l_path = AssetDatabase.GUIDToAssetPath("dd68d30b9f0b34442aac2fb4540ae553");

        }

        string flash_h_path = AssetDatabase.GUIDToAssetPath("6d00d693f1608ab49ad08d18dbe1fa02");
        string flash_v_path = AssetDatabase.GUIDToAssetPath("1c08f57da0cd0414c85f64b373431921");
        string flash_l_path = AssetDatabase.GUIDToAssetPath("a38b2f56984259247bded9aa1b1ee149");
        string flash_a_path = AssetDatabase.GUIDToAssetPath("092158b73b160384f904e33d35a09123");

        string disco_h_path = AssetDatabase.GUIDToAssetPath("22192b7ad03f22a4db578b035fdca38d");
        string disco_v_path = AssetDatabase.GUIDToAssetPath("8bb1407f1f0e2cc48b9bbf35ca1951a6");
        string disco_l_path = AssetDatabase.GUIDToAssetPath("65a96b17618e51548a669749173d48ff");
        string disco_a_path = AssetDatabase.GUIDToAssetPath("a7acda2f5fe7dfd4aaa49ec10a2d5586");

        string laser_h_path = AssetDatabase.GUIDToAssetPath("3d6c0b40980bcd34aba9183a62ecbd21");
        string laser_v_path = AssetDatabase.GUIDToAssetPath("55058c5ef8c22d04991b48a99a10acfe");
        string laser_l_path = AssetDatabase.GUIDToAssetPath("55ac9bf95dc63bb4fb6ba2095d73cde2");
        string laser_a_path = AssetDatabase.GUIDToAssetPath("75c269de381facb4cae616c67f83f519");


        




        switch(a)
        {
            //horizontal
            case 0:
                try{
                    spotlight_h = AssetDatabase.LoadAssetAtPath(spot_h_path, typeof(GameObject));
                    washlight_h = AssetDatabase.LoadAssetAtPath(wash_h_path, typeof(GameObject));
                    blinder_h = AssetDatabase.LoadAssetAtPath(blind_h_path, typeof(GameObject));
                    flasher_h = AssetDatabase.LoadAssetAtPath(flash_h_path, typeof(GameObject));
                    parlight_h = AssetDatabase.LoadAssetAtPath(par_h_path, typeof(GameObject));
                    lightbar_h = AssetDatabase.LoadAssetAtPath(bar_h_path, typeof(GameObject));
                    sixFour_h = AssetDatabase.LoadAssetAtPath(six_h_path, typeof(GameObject));
                    multiLightbar_h = AssetDatabase.LoadAssetAtPath(multibar_h_path, typeof(GameObject));
                    discoball_h = AssetDatabase.LoadAssetAtPath(disco_h_path, typeof(GameObject));
                    laser_h = AssetDatabase.LoadAssetAtPath(laser_h_path, typeof(GameObject));

                 
                }
                catch(Exception e)      
                {
                    loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();
                }
                break;
            //vertical
            case 1:
                try{
                    spotlight_v = AssetDatabase.LoadAssetAtPath(spot_v_path, typeof(GameObject));
                    washlight_v = AssetDatabase.LoadAssetAtPath(wash_v_path, typeof(GameObject));
                    blinder_v = AssetDatabase.LoadAssetAtPath(blind_v_path, typeof(GameObject));
                    flasher_v = AssetDatabase.LoadAssetAtPath(flash_v_path, typeof(GameObject));
                    parlight_v = AssetDatabase.LoadAssetAtPath(par_v_path, typeof(GameObject));
                    lightbar_v = AssetDatabase.LoadAssetAtPath(bar_v_path, typeof(GameObject));
                    sixFour_v = AssetDatabase.LoadAssetAtPath(six_v_path, typeof(GameObject));
                    multiLightbar_v = AssetDatabase.LoadAssetAtPath(multibar_v_path, typeof(GameObject));
                    discoball_v = AssetDatabase.LoadAssetAtPath(disco_v_path, typeof(GameObject));
                    laser_v = AssetDatabase.LoadAssetAtPath(laser_v_path, typeof(GameObject));
                }
                catch(Exception e)
                {
                    loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
                break;
            //legacy
            case 2:
                try{
                    spotlight_l = AssetDatabase.LoadAssetAtPath(spot_l_path, typeof(GameObject));
                    washlight_l = AssetDatabase.LoadAssetAtPath(wash_l_path, typeof(GameObject));
                    blinder_l = AssetDatabase.LoadAssetAtPath(blind_l_path, typeof(GameObject));
                    flasher_l = AssetDatabase.LoadAssetAtPath(flash_l_path, typeof(GameObject));
                    parlight_l = AssetDatabase.LoadAssetAtPath(par_l_path, typeof(GameObject));
                    lightbar_l = AssetDatabase.LoadAssetAtPath(bar_l_path, typeof(GameObject));
                    sixFour_l = AssetDatabase.LoadAssetAtPath(six_l_path, typeof(GameObject));
                    multiLightbar_l = AssetDatabase.LoadAssetAtPath(multibar_l_path, typeof(GameObject));
                    discoball_l = AssetDatabase.LoadAssetAtPath(disco_l_path, typeof(GameObject));
                    laser_l = AssetDatabase.LoadAssetAtPath(laser_l_path, typeof(GameObject));
                }
                catch(Exception e)
                {
                    loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
                break;
            //audiolink
            case 3:
                try{
                    spotlight_a = AssetDatabase.LoadAssetAtPath(spot_a_path, typeof(GameObject));
                    washlight_a = AssetDatabase.LoadAssetAtPath(wash_a_path, typeof(GameObject));
                    blinder_a = AssetDatabase.LoadAssetAtPath(blind_a_path, typeof(GameObject));
                    flasher_a = AssetDatabase.LoadAssetAtPath(flash_a_path, typeof(GameObject));
                    parlight_a = AssetDatabase.LoadAssetAtPath(par_a_path, typeof(GameObject));
                    lightbar_a = AssetDatabase.LoadAssetAtPath(bar_a_path, typeof(GameObject));
                    discoball_a = AssetDatabase.LoadAssetAtPath(disco_a_path, typeof(GameObject));
                    laser_a = AssetDatabase.LoadAssetAtPath(laser_a_path, typeof(GameObject));
                    sixFour_a = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("d947c5ccbcddc8c1e989bcd1e1d6ea8a"), typeof(GameObject));
                    multiLightbar_a = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath("7b08df2734ce45ac58fac53d1cbcea49"), typeof(GameObject));
                }
                catch(Exception e)
                {
                    loadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
                break;
            default:
                break;
        }

        if(hasDMXGI)
        {
            bool dmxGIloadSuccessful = true;
            string gi_spot_h_path = AssetDatabase.GUIDToAssetPath("c20cd40cd85b4b747a3998287dd4315c");
            string gi_spot_v_path = AssetDatabase.GUIDToAssetPath("7398a8df967e86343a17f8f8c9d029fd");
            string gi_spot_a_path = AssetDatabase.GUIDToAssetPath("47d88ad3422bdd348914b248f8f31f8c");

            string gi_wash_h_path = AssetDatabase.GUIDToAssetPath("8fc2a753a63d13b45a00dfe19eba9a57");
            string gi_wash_v_path = AssetDatabase.GUIDToAssetPath("57c3c125669558749824834e79a988f9");
            string gi_wash_a_path = AssetDatabase.GUIDToAssetPath("f6d1cef32f9700d428a781ad0dd85f58");

            string gi_blind_h_path = AssetDatabase.GUIDToAssetPath("339dc1942b2c0a748a00fc7aa50fca41");
            string gi_blind_v_path = AssetDatabase.GUIDToAssetPath("8a0855893cfd2fd40ab7eeabdc41677e");
            string gi_blind_a_path = AssetDatabase.GUIDToAssetPath("a616cb360164b324494bbebdc3aa2940");

            string gi_par_h_path = AssetDatabase.GUIDToAssetPath("8aea333a2600a55409ee9a1b6cba5edd");
            string gi_par_v_path = AssetDatabase.GUIDToAssetPath("30de11795f206c24c91d74a52e7c373b");
            string gi_par_a_path = AssetDatabase.GUIDToAssetPath("087a8c4137e1b214197a4c087d5a31fc");

            string gi_bar_h_path = AssetDatabase.GUIDToAssetPath("3da5fec912938ed45a84e7abd88efd3f");
            string gi_bar_v_path = AssetDatabase.GUIDToAssetPath("867d86b7458bfce478b2a589e88b0dac");
            string gi_bar_a_path = AssetDatabase.GUIDToAssetPath("2ba9a269d4a89d04aba7cbc83bb860f0");

            string gi_flash_h_path = AssetDatabase.GUIDToAssetPath("3bec86cdf8a5ea1459db2779371eeb4c");
            string gi_flash_v_path = AssetDatabase.GUIDToAssetPath("2d68c4597200c67409c35edc5499aff1");
            string gi_flash_a_path = AssetDatabase.GUIDToAssetPath("5a8fad0952385634d822ef1085856919");

                try{
                switch(a)
                {
                    case 0:
                        gi_spotlight_h = AssetDatabase.LoadAssetAtPath(gi_spot_h_path, typeof(GameObject));
                        gi_washlight_h = AssetDatabase.LoadAssetAtPath(gi_wash_h_path, typeof(GameObject));
                        gi_blinder_h = AssetDatabase.LoadAssetAtPath(gi_blind_h_path, typeof(GameObject));
                        gi_flasher_h = AssetDatabase.LoadAssetAtPath(gi_flash_h_path, typeof(GameObject));
                        gi_parlight_h = AssetDatabase.LoadAssetAtPath(gi_par_h_path, typeof(GameObject));
                        gi_lightbar_h = AssetDatabase.LoadAssetAtPath(gi_bar_h_path, typeof(GameObject));    
                        break;
                    case 1:
                        gi_spotlight_v = AssetDatabase.LoadAssetAtPath(gi_spot_v_path, typeof(GameObject));
                        gi_washlight_v = AssetDatabase.LoadAssetAtPath(gi_wash_v_path, typeof(GameObject));
                        gi_blinder_v = AssetDatabase.LoadAssetAtPath(gi_blind_v_path, typeof(GameObject));
                        gi_flasher_v = AssetDatabase.LoadAssetAtPath(gi_flash_v_path, typeof(GameObject));
                        gi_parlight_v = AssetDatabase.LoadAssetAtPath(gi_par_v_path, typeof(GameObject));
                        gi_lightbar_v = AssetDatabase.LoadAssetAtPath(gi_bar_v_path, typeof(GameObject));
                        break;
                    case 3:
                        gi_spotlight_a = AssetDatabase.LoadAssetAtPath(gi_spot_a_path, typeof(GameObject));
                        gi_washlight_a = AssetDatabase.LoadAssetAtPath(gi_wash_a_path, typeof(GameObject));
                        gi_blinder_a = AssetDatabase.LoadAssetAtPath(gi_blind_a_path, typeof(GameObject));
                        gi_flasher_a = AssetDatabase.LoadAssetAtPath(gi_flash_a_path, typeof(GameObject));
                        gi_parlight_a = AssetDatabase.LoadAssetAtPath(gi_par_a_path, typeof(GameObject));
                        gi_lightbar_a = AssetDatabase.LoadAssetAtPath(gi_bar_a_path, typeof(GameObject));
                        break;
                    default:
                        break;
                }   
                }
                catch(Exception e)
                {
                    dmxGIloadSuccessful = false;
                    Debug.Log("Could not load fixture prefab!");
                    e.ToString();                    
                }
            if(useGIPrefabs && dmxGIloadSuccessful)
            {
                spotlight_h = gi_spotlight_h;
                spotlight_v = gi_spotlight_v;
                spotlight_a = gi_spotlight_a;

                washlight_h = gi_washlight_h;
                washlight_v = gi_washlight_v;
                washlight_a = gi_washlight_a;

                blinder_h = gi_blinder_h;
                blinder_v = gi_blinder_v;
                blinder_a = gi_blinder_a;

                flasher_h = gi_flasher_h;
                flasher_v = gi_flasher_v;
                flasher_a = gi_flasher_a;       

                lightbar_h = gi_lightbar_h;
                lightbar_v = gi_lightbar_v;
                lightbar_a = gi_lightbar_a;

                parlight_h = gi_parlight_h;
                parlight_v = gi_parlight_v;
                parlight_a = gi_parlight_a;
            }

        }



        return loadSuccessful;
    }
}
}
#endif
