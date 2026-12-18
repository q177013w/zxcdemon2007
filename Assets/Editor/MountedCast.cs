using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
using Object=UnityEngine.Object;

public static class MountedCast {
    const string Dir="Assets/Riders/";
    static readonly int[] coats={0,0x542a20,0xd1c4ac,0x874125,0x42383a,0xb47c55};
    static readonly int[] cloth={0,0x953029,0x9b2335,0x264f81,0x244759,0x253966};
    static Material Palette(int id){
        string path=Dir+Stable.Names[id]+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        bool create=!mat;
        if(create)mat=new Material(AssetDatabase.LoadAssetAtPath<Shader>(Dir+"SteppeMounted.shader"));
        mat.SetColor("_Horse",C(coats[id],255));mat.SetColor("_Cloth",C(cloth[id],255));
        foreach(var pair in new[]{("_Face","Riders/Face"),("_Hair","Riders/Hair"),("_Hide","Visuals/Weave"),("_Silk","Khan/Textures/Khan_Brocade")})
            mat.SetTexture(pair.Item1,AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/"+pair.Item2+".png"));
        if(create)AssetDatabase.CreateAsset(mat,path);else EditorUtility.SetDirty(mat);
        return mat;
    }
    static Mesh Read(string id,Transform root,Transform[] bones){
        string path=Dir+id+".asset";
        var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool create=!m;
        if(create)m=new Mesh();
        using var r=new BinaryReader(File.OpenRead("Assets/Editor/Riders/"+id+".bytes"));
        int n=r.ReadInt32(),tc=r.ReadInt32();
        var pos=new Vector3[n];var tri=new int[tc*3];
        var st=new List<Vector2>(n);var info=new List<Vector4>(n);
        var colors=new Color32[n];var weights=new BoneWeight[n];
        float F()=>r.ReadSingle();
        for(int i=0;i<n;i++){
            pos[i]=V(F(),F(),F());
            colors[i]=new Color(F(),F(),F(),1);
            info.Add(new Vector4(F(),F(),F(),F()));
            int a=(int)F(),b=(int)F();float v=F();
            if(v>.5f){v=1-v;(a,b)=(b,a);}
            weights[i]=new BoneWeight{boneIndex0=a,weight0=1-v,boneIndex1=b,weight1=v};
            st.Add(new Vector2(F(),F()));
        }
        for(int i=0;i<tri.Length;i++)tri[i]=r.ReadInt32();
        m.Clear(false);m.name=id;m.vertices=pos;m.triangles=tri;
        m.RecalculateNormals();
        m.colors32=colors;m.SetUVs(0,pos);m.SetUVs(1,st);m.SetUVs(2,info);
        m.boneWeights=weights;
        var bindPose=new Matrix4x4[bones.Length];
        for(int i=0;i<bones.Length;i++)bindPose[i]=bones[i].worldToLocalMatrix*root.localToWorldMatrix;
        m.bindposes=bindPose;m.RecalculateBounds();
        if(create)AssetDatabase.CreateAsset(m,path);else EditorUtility.SetDirty(m);
        Debug.Log("MOUNT "+id+" "+m.vertexCount+" verts, "+tc+" triangles");
        return m;
    }
    public static void Install(){
        var scene=EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var game=Object.FindFirstObjectByType<Mongol>();
        var cast=game.Mounts;
        var meshes=new Dictionary<string,Mesh>();
        for(int i=1;i<=5;i++){
            var root=cast[i].root;var rig=cast[i].rig;
            for(int j=root.childCount-1;j>=0;j--){
                var child=root.GetChild(j);
                if(child.GetComponent<SkinnedMeshRenderer>()||child.GetComponent<LineRenderer>()||child==rig.joints[0])
                    Object.DestroyImmediate(child.gameObject);
            }
            var b=Stable.Bones(root,false);
            rig.joints=b;rig.reins=new LineRenderer[0];rig.imported=true;
            if(i==1)b[27].SetParent(b[21],true);
            if(i==1)b[27].position=root.TransformPoint(V(.62f,2.88f,0));
            if(i==2)rig.effectPoint=Node("Ember",b[25],b[25].InverseTransformPoint(root.TransformPoint(V(-.47f,1.66f,.29f))));
            var mat=Palette(i);
            void Wear(string name){
                var ren=Node(name,root).gameObject.AddComponent<SkinnedMeshRenderer>();
                if(!meshes.ContainsKey(name))meshes[name]=Read(name,root,b);
                ren.sharedMesh=meshes[name];
                ren.bones=b;ren.rootBone=b[0];ren.sharedMaterial=mat;ren.quality=SkinQuality.Bone2;
                ren.localBounds=new Bounds(new Vector3(0,.5f,0),new Vector3(3.2f,4.7f,5.25f));
            }
            if(i==1){Wear("Saddle");Wear("Banner");}
            else if(i==2){Wear("Saddle");Wear("Archer");Wear("Ailana");}
            else Wear("Blue");
            rig.Pose(0,0,0,0);EditorUtility.SetDirty(rig);
        }
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Preview();
        for(int i=1;i<=3;i++)File.Copy("../../work/Icon"+i+".png","Assets/Resources/Icon"+i+".png",true);
        AssetDatabase.Refresh();
    }
    public static void Preview(){
        EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var game=Object.FindFirstObjectByType<Mongol>();
        var field=game.transform.Find("Степь");
        foreach(Transform a in field){
            if(a.GetComponent<SteppeRig>() || a.childCount>3&&a.name!="Ставка хана" ||a.name.Contains("Старец")||a.name.Contains("Знамёна"))a.gameObject.SetActive(false);
        }
        var look=Node("Review",null);
        var cam=look.gameObject.AddComponent<Camera>();
        cam.nearClipPlane=.04f;cam.farClipPlane=280;
        QualitySettings.shadowDistance=28;
        var fill=Node("Fill",null).gameObject.AddComponent<Light>();
        fill.type=LightType.Directional;fill.transform.rotation=Quaternion.Euler(26,35,0);fill.intensity=.44f;fill.color=new Color(.97f,.88f,.8f);
        void Frame(string name,Vector3 point,Vector3 target,float fov,int w,int h){
            cam.fieldOfView=fov;look.position=point;look.LookAt(target);
            var baked=new List<(SkinnedMeshRenderer original,GameObject copy,Mesh mesh)>();
            foreach(var r in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None)){
                if(!r.enabled)continue;
                var mesh=new Mesh();r.BakeMesh(mesh);
                var clone=Node("Pose",r.transform).gameObject;
                clone.AddComponent<MeshFilter>().sharedMesh=mesh;
                clone.AddComponent<MeshRenderer>().sharedMaterial=r.sharedMaterial;
                r.enabled=false;baked.Add((r,clone,mesh));
            }
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
            var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
            File.WriteAllBytes(Path.GetFullPath("../../work/"+name+".png"),tex.EncodeToPNG());
            cam.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(tex);
            foreach(var item in baked){item.original.enabled=true;Object.DestroyImmediate(item.copy);Object.DestroyImmediate(item.mesh);}
        }
        var cast=game.Mounts;
        for(int i=1;i<=5;i++){
            var t=cast[i].root;t.SetParent(null,true);t.gameObject.SetActive(true);
            t.SetPositionAndRotation(V(0,0,30),Quaternion.Euler(0,137,0));
            cast[i].rig.Pose(0,0,0,24);
            if(i<=3){
                string title=i==1?"Banner":i==2?"Aylana":"Blue";
                Frame(title,V(0,2.28f,25.9f),V(i==1?0:.28f,i==1?2.36f:2.082f,30),i==1?42:25,1500,1140);
                if(i==2){
                    t.rotation=Quaternion.Euler(0,225,0);
                    cast[i].rig.Pose(0,0,0,-28);
                    Frame("ArcherView",V(0,2.04f,25.38f),V(-.35f,1.896f,30),26,1440,1080);
                }
                if(i!=3){
                    t.rotation=Quaternion.Euler(0,163,0);
                    cast[i].rig.Pose(0,0,0,11);
                    Frame("Icon"+i,V(0,2.43f,27.5f),V(-.01f,i==1?2.505f:2.38f,30),i==1?16:12,512,512);
                    if(i==2){
                        t.rotation=Quaternion.Euler(0,201,0);cast[i].rig.Pose(0,0,0,-13);
                        Frame("Icon3",V(0,2.43f,27.5f),V(-.01f,2.38f,30),12,512,512);
                    }
                }
            }
            t.gameObject.SetActive(false);
        }
        int[] order={3,1,2,4,5};
        for(int j=0;j<order.Length;j++){
            int i=order[j];var t=cast[i].root;t.gameObject.SetActive(true);
            t.SetPositionAndRotation(V(-4.3f+2.18f*j,0,30+.28f*j),Quaternion.Euler(0,143-j*3,0));
            cast[i].rig.Pose(0,0,0,18);
        }
        Frame("Cavalry",V(0,1.56f,17.4f),V(.29f,1.82f,30),25,2200,1060);
        cast[1].root.gameObject.SetActive(false);
        for(int j=0;j<4;j++){
            int i=j+2;var t=cast[i].root;
            t.SetPositionAndRotation(V(-3.3f+2.18f*j,0,30+.48f*j),Quaternion.Euler(0,125-j*3,0));
            cast[i].rig.Pose(.32f+j*1.72f,1,j==0?-1:0,12);
        }
        Frame("Gallop",V(0,1.02f,18.75f),V(.4f,1.41f,30),26,1760,874);
    }
}
