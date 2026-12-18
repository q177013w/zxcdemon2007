using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
public static class Prairie {
    public static void Dress(Transform field){
        var earth=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Visuals/Earth.png");
        var done=new Dictionary<Mesh,Mesh>();
        int patch=0;
        foreach(var f in field.GetComponentsInChildren<MeshFilter>(true)){
            if(!f.sharedMesh)continue;
            string name=f.sharedMesh.name;
            int mode=name.Contains("Охристая")?1:name.Contains("Юрта")?2:name.Contains("Камни")?3:0;
            if(mode!=0){
                string path="Assets/Visuals/Terrain"+mode+".mat";
                var m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!m){
                    m=new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Resources/Felt.shader"));
                    m.SetTexture("_Earth",earth);m.SetFloat("_Surface",mode);
                    AssetDatabase.CreateAsset(m,path);
                }
                f.GetComponent<Renderer>().sharedMaterial=m;
            }
            if(!name.Contains("Ковыль"))continue;
            var old=f.sharedMesh;
            if(!done.TryGetValue(old,out Mesh fresh)){
                string path="Assets/Visuals/Grass"+patch+".asset";patch++;
                fresh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(!fresh){
                    fresh=Object.Instantiate(old);
                    fresh.name="Stipa";
                    var v=fresh.vertices;
                    var col=fresh.colors32;
                    var uv=fresh.uv;
                    for(int i=0;i<v.Length;i+=3){
                        Vector3 p=(v[i]+v[i+1])*.5f;
                        float j=Sin(i*139.8f)*.5f+.5f;
                        float k=Clamp01((7-Abs(p.x))*.3f)*Clamp01((13-Abs(p.z))*.33f);
                        var width=(v[i+1]-p)*(.12f+.21f*j);
                        var delta=V(Sin(i)*.08f,0,Cos(i)*.09f);
                        v[i]=p+delta-width;v[i+1]=p+delta+width;
                        v[i+2]=p+delta+(v[i+2]-p)*(.75f+.26f*j)*(1-.68f*k);
                        uv[i+2]*=1-.67f*k;
                        col[i]=col[i+1]=C(j>.45f?0x603e19:0x555020);
                        col[i+2]=C(j>.77f?0xf9dc94:j>.4f?0xd4ae63:0xb19252);
                    }
                    fresh.vertices=v;fresh.colors32=col;fresh.uv=uv;
                    fresh.RecalculateBounds();
                    AssetDatabase.CreateAsset(fresh,path);
                }
                done.Add(old,fresh);
            }
            f.sharedMesh=fresh;
        }
        var sun=field.Find("Закат").GetComponent<Light>();
        sun.intensity=1.02f;sun.shadowStrength=.79f;
        sun.color=new Color(1,.782f,.581f);
        RenderSettings.fogDensity=.012f;
        RenderSettings.fogColor=new Color(.79f,.549f,.414f);
        RenderSettings.ambientSkyColor=new Color(.71f,.733f,.841f);
        RenderSettings.ambientEquatorColor=new Color(.594f,.479f,.457f);
        RenderSettings.ambientGroundColor=new Color(.381f,.261f,.227f);
    }
    public static void Refresh(){
        var scene=EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var game=Object.FindFirstObjectByType<Mongol>();
        Dress(game.transform.Find("Степь"));
        EditorUtility.SetDirty(game);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
    }
}
