using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.Hands.OpenXR;
using UnityEngine.XR.OpenXR.Features.Interactions;

public static class MongolBuild
{
    const string ScenePath = "Assets/Steppe.unity";
    [MenuItem("Steppe/Play Quest 3 + MOZA")]
    static void PlayStand() => Play(true);
    [MenuItem("Steppe/Play Desktop")]
    static void PlayPC() => Play(false);
    static void Play(bool stand){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(ScenePath);
        SessionState.SetBool("Mongol.Stand",stand);
        EditorApplication.EnterPlaymode();
    }
    [MenuItem("Steppe/Configure Windows VR")]
    public static void Setup()
    {
        const BuildTargetGroup g = BuildTargetGroup.Standalone;
        PlayerSettings.productName = "Steppe";
        PlayerSettings.companyName = "Steppe";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.runInBackground = false;
        PlayerSettings.SetApiCompatibilityLevel(UnityEditor.Build.NamedBuildTarget.Standalone, ApiCompatibilityLevel.NET_Unity_4_8);
        var key = XRGeneralSettings.k_SettingsKey;
        if(!EditorBuildSettings.TryGetConfigObject(key, out XRGeneralSettingsPerBuildTarget root))
        {
            root = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(root,"Assets/XRConfig.asset");
            EditorBuildSettings.AddConfigObject(key,root,true);
        }
        if(!root.HasSettingsForBuildTarget(g)) root.CreateDefaultSettingsForBuildTarget(g);
        if(!root.HasManagerSettingsForBuildTarget(g)) root.CreateDefaultManagerSettingsForBuildTarget(g);
        var settings = root.SettingsForBuildTarget(g);
        settings.InitManagerOnStart = false;
        if(!XRPackageMetadataStore.AssignLoader(root.ManagerSettingsForBuildTarget(g),typeof(OpenXRLoader).FullName,g)
            && root.ManagerSettingsForBuildTarget(g).activeLoaders.Count == 0) throw new Exception("OpenXR missing");
        var type=typeof(FeatureHelpers).Assembly.GetType("UnityEditor.XR.OpenXR.OpenXRPackageSettings");
        type.GetMethod("GetOrCreateInstance").Invoke(null,null);
        FeatureHelpers.RefreshFeatures(g);
        var xr=OpenXRSettings.GetSettingsForBuildTargetGroup(g);
        var hands=xr.GetFeature<HandTracking>();
        hands.enabled=true;
        var touch=xr.GetFeature<OculusTouchControllerProfile>();
        touch.enabled=true;
        EditorUtility.SetDirty(hands);
        EditorUtility.SetDirty(touch);
        EditorUtility.SetDirty(xr);
        EditorUtility.SetDirty(settings);
        EditorUtility.SetDirty(root);
        if(!System.IO.File.Exists(ScenePath)){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene,ScenePath);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        AssetDatabase.SaveAssets();
        Debug.Log("MONGOL XR HANDS READY");
    }
    [MenuItem("Steppe/Build Windows x64")]
    public static void Build(){
        var path=Environment.GetEnvironmentVariable("MONGOL_BUILD") ?? "Build/Steppe.exe";
        var report=BuildPipeline.BuildPlayer(new[]{ScenePath},path,BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Player build failed");
    }
}
