using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using static Geo;
using Object=UnityEngine.Object;

public static partial class FreeRideEditor {
    static T Keep<T>(T obj,string path) where T:Object{
        T old=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!old){AssetDatabase.CreateAsset(obj,path);return obj;}
        EditorUtility.CopySerialized(obj,old);
        EditorUtility.SetDirty(old);
        return old;
    }
    public static void SaveRevision(){
        var ride=Dress();
        var horse=ride.horse.GetComponent<SkinnedMeshRenderer>();
        horse.sharedMesh=Keep(horse.sharedMesh,"Assets/Visuals/SteppeBay.asset");
        var land=ride.land;
        var grove=land.groves;
        for(int i=0;i<2;i++)grove.species[i]=Keep(grove.species[i],"Assets/Land/Steppe"+(16+i)+".asset");
        var sprig=Keep((Texture2D)grove.foliage.GetTexture("_Sprig"),"Assets/Land/ElmLeaves.asset");
        grove.foliage.SetTexture("_Sprig",sprig);
        grove.foliage=Keep(grove.foliage,"Assets/Land/Steppe20.mat");
        for(int i=0;i<3;i++){
            var items=land.grasses[i].GetComponentsInChildren<MeshFilter>();
            var mesh=Keep(items[0].sharedMesh,"Assets/Land/Steppe0"+(2+i)+".asset");
            foreach(var mf in items)mf.sharedMesh=mesh;
        }
        EditorUtility.SetDirty(horse);EditorUtility.SetDirty(grove);
        EditorSceneManager.MarkSceneDirty(ride.gameObject.scene);
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(ride.gameObject.scene);
        Debug.Log("ART STORED: "+horse.sharedMesh.vertexCount+" horse vertices");
        if(Application.isBatchMode)TestCover();
    }
    public static void TestCover(){
        EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var ride=Object.FindFirstObjectByType<FreeRide>();
        var land=ride.land;
        var cam=ride.preview;
        var p=land.Here(3,24);
        land.Follow(p);
        cam.transform.SetPositionAndRotation(p+Vector3.up*.29f,Quaternion.Euler(2,0,0));
        cam.fieldOfView=36;
        var bar=GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.transform.localScale=V(2.4f,.23f,.12f);
        bar.transform.position=land.Here(3,29)+Vector3.up*.115f;
        var material=new Material(Shader.Find("Unlit/Color"));material.color=Color.magenta;
        bar.GetComponent<MeshRenderer>().sharedMaterial=material;
        foreach(int aa in new[]{1,4}){
            int Count(bool visible,float altitude){
                bar.transform.position=land.Here(3,29)+Vector3.up*altitude;
                foreach(var layer in land.grasses)layer.gameObject.SetActive(visible);
                var target=RenderTexture.GetTemporary(640,360,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,aa);
                var previous=RenderTexture.active;
                cam.targetTexture=target;cam.Render();RenderTexture.active=target;
                var tex=new Texture2D(640,360,TextureFormat.RGB24,false);
                tex.ReadPixels(new Rect(0,0,640,360),0,0);
                int n=0;foreach(var c in tex.GetPixels32())if(c.r>175&&c.b>175&&c.g<57)n++;
                cam.targetTexture=null;RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(tex);
                return n;
            }
            int control=Count(false,.115f),occluded=Count(true,.115f),high=Count(true,1.14f);
            Debug.Log($"OCCLUSION MSAA {aa} reference={control}, behind={occluded}, above={high}");
            if(control<200||occluded>control*.14f||high<control*.45f)throw new System.Exception("Occlusion regression");
        }
        Object.DestroyImmediate(bar);Object.DestroyImmediate(material);
    }
}
