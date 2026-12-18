using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
using Object=UnityEngine.Object;
public static class Stable {
    const string Art="Assets/Visuals/";
    public static readonly string[] Names={"Bay","Khan","Aylana","Copper","Raven","Dun","Bull","Elder"};
    static int[] coats={0x72371c,0x542619,0xd3c2a3,0x97411c,0x302a2b,0x976441,0x352320,0x934519};
    static int[] fabrics={0x812d18,0x16416a,0x91191d,0x18505a,0x32304e,0x51231a,0x3e241e,0x8c2118};
    public static Transform[] Bones(Transform root,bool bull){
        var b=new Transform[29];
        void Bone(int i,string title,int parent,Vector3 position){
            var obj=Node(title, parent<0?root:b[parent]);
            obj.position=root.TransformPoint(position);b[i]=obj;
        }
        Bone(0,"Spine",-1,V(0,1.235f,0));
        Bone(1,"Neck",0,V(0,1.47f,.551f));
        Bone(2,"Skull",1,bull?V(0,1.393f,.98f):V(0,1.958f,1.045f));
        Bone(3,"Tail",0,V(0,1.465f,-.882f));
        for(int i=0;i<4;i++){
            int k=4+4*i;
            bool fore=i<2;
            float x=(i%2==0?-1:1)*(fore?.216f:.204f);
            string id=(fore?"Fore":"Hind")+(x<0?".L":".R");
            Bone(k,id,0,V(x,1.245f,fore?.573f:-.665f));
            Bone(k+1,fore?"Elbow":"Stifle",k,V(x,.912f,fore?.516f:-.502f));
            Bone(k+2,fore?"Carpus":"Hock",k+1,V(x,fore?.551f:.6f,fore?.631f:-.76f));
            Bone(k+3,"Fetlock",k+2,V(x,.169f,fore?.59f:-.72f));
        }
        Bone(20,"Saddle",0,V(0,1.675f,-.051f));
        Bone(21,"Trunk",20,V(0,1.801f,-.051f));
        Bone(22,"Head",21,V(0,2.273f,-.021f));
        for(int j=0;j<2;j++){
            float s=j==0?1:-1;int k=23+j*2;
            Bone(k,j==0?"Arm.R":"Arm.L",21,V(.21f*s,2.17f,-.051f));
            Bone(k+1,"Elbow",k,V(.261f*s,1.944f,.044f));
        }
        Bone(27,"Hem",20,V(0,1.772f,-.155f));
        Bone(28,"Plaits",22,V(0,2.418f,-.079f));
        return b;
    }
    static BoneWeight Weight(Vector3 p,int forced,bool bull){
        float x=Abs(p.x),y=p.y,z=p.z;
        BoneWeight Mix(int a,int b,float u){
            u=SmoothStep(0,1,Clamp01(u));
            if(u>.5f){(a,b)=(b,a);u=1-u;}
            return new BoneWeight{boneIndex0=a,weight0=1-u,boneIndex1=b,weight1=u};
        }
        if(forced>=0)return Mix(forced,0,0);
        if(forced==-2)return Mix(20,2,(z-.36f)/.92f);
        if(forced==-3)return Mix(20,21,(y-.04f)/.2f);
        if(bull&&z>.786f)return Mix(0,2,(z-.78f)/.34f);
        if(!bull&&y>1.27f&&z>.28f){
            if(z>.889f)return Mix(1,2,(z-.895f)/.24f);
            return Mix(0,1,(y+z*.44f-1.602f)/.41f);
        }
        if(y<1.346f&&Abs(z)>.26f){
            bool fore=z>0;
            int k=(fore?4:12)+(p.x>0?4:0);
            if(y>1.014f)return Mix(0,k,(1.346f-y)/.325f*Clamp01((x-.013f)/.175f)*Clamp01((Abs(z)-.26f)/.18f));
            if(y>.744f)return Mix(k,k+1,(1.014f-y)/.241f);
            if(y>.324f)return Mix(k+1,k+2,((fore?.64f:.707f)-y)/.176f);
            return Mix(k+2,k+3,(.252f-y)/.135f);
        }
        return Mix(0,0,0);
    }
    static Mesh Import(string name,Transform root,Transform[] bones,bool person){
        string path=Art+name+".asset";
        var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(existing && !replacing)return existing;
        using var r=new BinaryReader(File.OpenRead("Assets/Editor/Models/"+name+".bytes"));
        int n=r.ReadInt32(),tc=r.ReadInt32();
        var pos=new Vector3[n];var nor=new Vector3[n];var tri=new int[tc*3];
        var rest=new List<Vector3>(n);var st=new List<Vector2>(n);
        var colors=new Color32[n];var weights=new BoneWeight[n];
        Vector3 ReadVec()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        for(int i=0;i<n;i++){
            var p=ReadVec();nor[i]=ReadVec();
            var c=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
            int bind=r.ReadSByte();
            colors[i]=c;rest.Add(p);
            if(c.a>=9)st.Add(new Vector2(.5f+p.x/(c.a==10?.181f:.196f),(p.y-.626f)/.212f));
            else{
                float u=(p.x+.54f*p.z)*1.95f;
                if(bind==-3)u=Atan2(p.x,p.z)*.36f;
                st.Add(new Vector2(u,p.y*1.91f));
            }
            weights[i]=Weight(p,bind,name=="Bull");
            pos[i]=person?p+V(0,1.675f,-.051f):p;
        }
        for(int j=0;j<tri.Length;j++)tri[j]=r.ReadInt32();
        var mesh=existing?existing:new Mesh();
        mesh.Clear(false);mesh.name=name;mesh.vertices=pos;mesh.normals=nor;
        mesh.colors32=colors;mesh.triangles=tri;
        mesh.SetUVs(0,rest);mesh.SetUVs(1,st);mesh.boneWeights=weights;
        var bindPose=new Matrix4x4[bones.Length];
        for(int i=0;i<bones.Length;i++)bindPose[i]=bones[i].worldToLocalMatrix*root.localToWorldMatrix;
        mesh.bindposes=bindPose;mesh.RecalculateBounds();
        if(existing){
            EditorUtility.SetDirty(existing);
            return existing;
        }
        AssetDatabase.CreateAsset(mesh,path);return mesh;
    }
    public static Material Palette(int id){
        string path=Art+Names[id]+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(mat)return mat;
        mat=new Material(AssetDatabase.LoadAssetAtPath<Shader>(Art+"SteppeSkin.shader"));
        mat.SetColor("_Coat",C(coats[id],255));mat.SetColor("_Cloth",C(fabrics[id],255));
        foreach(var pair in new[]{("_Head","Faces"),("_Hide","Weave"),("_Land","Earth")})
            mat.SetTexture(pair.Item1,AssetDatabase.LoadAssetAtPath<Texture2D>(Art+pair.Item2+".png"));
        AssetDatabase.CreateAsset(mat,path);return mat;
    }
    public static Transform[] Create(Transform root,int id){
        var bones=Bones(root,id==6);
        void Wear(string name,bool costume){
            var ren=Node(name,root).gameObject.AddComponent<SkinnedMeshRenderer>();
            ren.sharedMesh=Import(name,root,bones,costume);
            ren.bones=bones;ren.rootBone=bones[0];ren.sharedMaterial=Palette(id);
            ren.quality=SkinQuality.Bone2;
            ren.localBounds=new Bounds(Vector3.zero,Vector3.one*5.4f);
        }
        if(id!=7)Wear(id==6?"Bull":"Horse",false);
        if(id>0&&id!=6)Wear(id==7?"Elder":id==2?"Aylana":id==1?"Khan":"Escort",true);
        var gait=root.gameObject.AddComponent<SteppeRig>();gait.joints=bones;gait.variant=id;
        if(id<=5){
            var mat=AssetDatabase.LoadAssetAtPath<Material>(Art+"Reins.mat");
            if(!mat){
                mat=new Material(Shader.Find("Standard"));mat.color=new Color(.181f,.073f,.031f);
                AssetDatabase.CreateAsset(mat,Art+"Reins.mat");
            }
            gait.reins=new LineRenderer[2];
            for(int i=0;i<2;i++){
                var line=Node("Rein",root).gameObject.AddComponent<LineRenderer>();
                line.useWorldSpace=true;line.positionCount=13;line.widthMultiplier=.018f;
                line.numCornerVertices=2;line.generateLightingData=true;
                line.sharedMaterial=mat;gait.reins[i]=line;
            }
            gait.Reins();
        }
        return bones;
    }
    static bool replacing;
    public static void Install(){
        replacing=true;
        var scene=EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var game=Object.FindFirstObjectByType<Mongol>();
        Prairie.Dress(game.transform.Find("Степь"));
        var cast=game.Mounts;
        for(int i=0;i<cast.Length;i++){
            var m=cast[i];
            if(m.rig)continue;
            for(int n=m.root.childCount-1;n>=0;n--){
                var obj=m.root.GetChild(n);
                if(obj!=m.charm)Object.DestroyImmediate(obj.gameObject);
            }
            Create(m.root,i);m.rig=m.root.GetComponent<SteppeRig>();
            m.rig.Pose(0,0,0,0);
        }
        if(!game.Elder.Find("Musician")){
            for(int n=game.Elder.childCount-1;n>=0;n--){
                var child=game.Elder.GetChild(n);
                if(!child.name.Contains("круг"))Object.DestroyImmediate(child.gameObject);
            }
            var music=Node("Musician",game.Elder,V(0,-.766f,0));
            Create(music,7);game.SetElder(music.GetComponent<SteppeRig>());
        }
        replacing=false;
        EditorUtility.SetDirty(game);
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
    public static void ReimportModels(){
        replacing=true;
        var scene=EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var rigs=Object.FindObjectsByType<SteppeRig>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        var fixedMeshes=new HashSet<string>();
        foreach(var rig in rigs)foreach(var skin in rig.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
            if(rig.imported||!fixedMeshes.Add(skin.name))continue;
            var m=Import(skin.name,rig.transform,rig.joints,skin.name!="Horse"&&skin.name!="Bull");
            Debug.Log("REBOUND "+skin.name+" "+m.vertexCount+" "+m.boneWeights.Length);
        }
        replacing=false;
        AssetDatabase.SaveAssets();
    }
    public static void Check(){ReimportModels();Preview();}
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
        var group=Node("Отряд",null);
        Transform[] first=null;
        for(int i=0;i<4;i++){
            var t=Node(Names[i+2],group);
            var rig=Create(t,i+2);
            if(i==0)first=rig;
            t.SetPositionAndRotation(V(-3.55f+2.42f*i,0,30+.28f*i),Quaternion.Euler(0,132-i*3,0));
        }
        foreach(var rig in group.GetComponentsInChildren<SteppeRig>())rig.Pose(0,0,0,0);
        var fill=Node("Fill",null).gameObject.AddComponent<Light>();
        fill.type=LightType.Directional;fill.transform.rotation=Quaternion.Euler(26,35,0);fill.intensity=.34f;fill.color=new Color(.97f,.88f,.8f);
        void Frame(string name,Vector3 point,Vector3 target,float fov,int w,int h){
            cam.fieldOfView=fov;look.position=point;look.LookAt(target);
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            cam.targetTexture=rt;cam.Render();
            RenderTexture.active=rt;
            var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
            File.WriteAllBytes(Path.GetFullPath("../../work/"+name+".png"),tex.EncodeToPNG());
            cam.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);
            Object.DestroyImmediate(tex);
        }
        Frame("Cavalry",V(0,1.37f,20.1f),V(.3f,1.33f,30),29,1920,930);
        var heroine=first[0].parent;
        heroine.SetPositionAndRotation(V(-4,0,30),Quaternion.Euler(0,126,0));
        heroine.GetComponent<SteppeRig>().Pose(0,0,0,32);
        Frame("Aylana",V(-3.70f,2.19f,26.24f),V(-3.48f,2.035f,30),26,1640,1152);
        group.gameObject.SetActive(false);
        var bull=Node("Дух",null);Create(bull,6);
        bull.SetPositionAndRotation(V(0,0,30),Quaternion.Euler(0,133,0));
        Frame("Spirit",V(0,1.1f,24.5f),V(.24f,1.13f,30),32,1440,880);
        bull.gameObject.SetActive(false);
        group.gameObject.SetActive(true);
        var cast=group.GetComponentsInChildren<SteppeRig>();
        Directory.CreateDirectory("../../work/gaits");
        for(int i=0;i<4;i++)game.strides[i].Reset(i);
        for(int frame=0;frame<144;frame++){
            float t=frame/24f, speed=7.4f, z=20+t*speed;
            for(int i=0;i<4;i++){
                var g=game.strides[i];g.Tick(speed,1/24f);
                var tr=cast[i].transform;
                tr.SetPositionAndRotation(V((i-1.5f)*2.12f+g.side,0,z+g.lead+Sin(i*1.41f)*1.45f),Quaternion.Euler(0,g.lean,0));
                cast[i].Pose(g.phase,g.effort,0,i==0?-12:0,g.lean);
            }
            if(frame<72)Frame("gaits/f"+frame.ToString("D3"),V(-6.3f+t*1.14f,1.28f,z+9.7f),V(0,1.37f,z),32,1152,648);
            else Frame("gaits/f"+frame.ToString("D3"),V(-10.2f,1.33f,z+4.8f-(t-3)*2.97f),V(-2.61f,1.37f,z+.22f),30,1152,648);
        }
        AssetDatabase.SaveAssets();
    }
}

