using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Geo;
using Object=UnityEngine.Object;
public static partial class FreeRideEditor {
    static Material Paint(string key)=>new Material(Resources.Load<Shader>(key)){name=key};
    static T Asset<T>(string file) where T:Object=>AssetDatabase.LoadAssetAtPath<T>(Art+file);
    public static void Make(){
        MongolBuild.Setup();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var ride=Node("Вольная степь",null).gameObject.AddComponent<FreeRide>();
        var land=ride.land=Node("Степь",null).gameObject.AddComponent<SteppeLand>();
        land.ground=Asset<Texture2D>("Earth.png");
        land.sky=Resources.Load<Texture2D>("Sunset");
        land.relief=Resources.Load<TextAsset>("Relief");
        land.Bind();
        Random.InitState(658);
        Ground(land);Camp(land);Wilds(land);
        var root=Node("Гнедой",null,land.Here(0,0));
        var rig=ride.horse=root.gameObject.AddComponent<SteppeRig>();
        rig.joints=Bones(root,false);
        var skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh=Asset<Mesh>("Horse.asset");
        skin.sharedMaterial=Asset<Material>("Bay.mat");
        skin.bones=rig.joints;skin.rootBone=rig.joints[0];
        skin.localBounds=new Bounds(Vector3.zero,Vector3.one*5.4f);
        rig.reins=new LineRenderer[2];
        for(int i=0;i<2;i++){
            var line=rig.reins[i]=Node("Повод",root).gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace=true;line.positionCount=13;line.widthMultiplier=.018f;
            line.generateLightingData=true;line.sharedMaterial=Asset<Material>("Reins.mat");
        }
        rig.Pose(0,0,0,0);
        var sun=Node("Вечернее солнце",null).gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=1.48f;sun.color=new Color(1,.776f,.514f);
        sun.transform.rotation=Quaternion.LookRotation(V(.246f,-.243f,-.966f));
        sun.shadows=LightShadows.Soft;sun.shadowBias=.032f;sun.shadowNormalBias=.21f;
        sun.shadowStrength=.87f;
        var sky=Paint("Daybreak");
        RenderSettings.skybox=sky;RenderSettings.sun=sun;
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.641f,.668f,.763f);
        RenderSettings.ambientEquatorColor=new Color(.54f,.485f,.423f);
        RenderSettings.ambientGroundColor=new Color(.285f,.231f,.184f);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogColor=new Color(.83f,.607f,.412f);RenderSettings.fogDensity=.0022f;
        QualitySettings.shadowDistance=74;QualitySettings.antiAliasing=4;
        var cam=ride.preview=Node("Preview",ride.transform,root.position+Vector3.up*ride.eyeHeight).gameObject.AddComponent<Camera>();
        cam.transform.rotation=Quaternion.Euler(5,0,0);cam.fieldOfView=63;cam.farClipPlane=4400;cam.nearClipPlane=.035f;
        const string folder="Assets/Land/";
        if(!AssetDatabase.IsValidFolder("Assets/Land"))AssetDatabase.CreateFolder("Assets","Land");
        int index=0;
        void Save(Object obj,string ext){
            if(obj&&!AssetDatabase.Contains(obj))AssetDatabase.CreateAsset(obj,folder+"Steppe"+(index++).ToString("D2")+ext);
        }
        Save(sky,".mat");
        foreach(var mf in land.GetComponentsInChildren<MeshFilter>())Save(mf.sharedMesh,".asset");
        foreach(var renderer in land.GetComponentsInChildren<Renderer>())Save(renderer.sharedMaterial,".mat");
        foreach(var mesh in land.groves.species)Save(mesh,".asset");
        Save(land.groves.foliage,".mat");
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene,"Assets/Steppe.unity");
        SaveRevision();
    }
    public static void Inspect(){
        if(!Object.FindFirstObjectByType<FreeRide>())EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var ride=Object.FindFirstObjectByType<FreeRide>();
        var land=ride.land;land.Bind();
        void Frame(string id,float x,float z,float yaw,float pitch){
            Vector3 p=land.Here(x,z);land.Follow(p);
            ride.horse.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));ride.horse.Pose(0,0,0,0);
            ride.preview.transform.SetPositionAndRotation(p+Vector3.up*ride.eyeHeight,Quaternion.Euler(pitch,yaw,0));
            FreeRide.Capture(ride.preview,"../../work/"+id+".png",1152,648);
        }
        Frame("Farm",0,0,0,5);
        Frame("Look",0,61,-22,7);
        Frame("Shore",-37,241,-28,5);
        Frame("Range",0,1460,25,5);
        Frame("Grass",24,72,48,8);
        Debug.Log("LANDSCAPE CAPTURE DONE");
    }
}
