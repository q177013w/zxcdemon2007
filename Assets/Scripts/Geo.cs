using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// Mesh batches use vertex colours. Alpha stores an emissive mask.
public sealed class Geo {
    public static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    public static Transform Node(string name,Transform root,Vector3 p=default) {
        var t=new GameObject(name).transform;
        t.SetParent(root,false);t.localPosition=p;return t;
    }
    public static Color32 C(int c,int glow=0)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)glow);
    public const int Gold=0xe6a953, Ink=0x251821, Hide=0x643229, Red=0x992d21, Bone=0xf5dfb3, Teal=0x187883;
    readonly List<Vector3> pos=new(), normals=new();
    readonly List<Color32> colors=new();
    readonly List<Vector2> uv=new();
    readonly List<int> tris=new();
    public void Point(Vector3 p,Vector3 n,Color32 c,float wave=0){
        pos.Add(p);normals.Add(n);colors.Add(c);uv.Add(new Vector2(wave,0));
    }
    public void Leaf(Vector3 p,Vector3 n,Color32 c,float u,float v){
        pos.Add(p);normals.Add(n);colors.Add(c);uv.Add(new Vector2(u,v));
    }
    public void Face(int a,int b,int c){tris.Add(a);tris.Add(b);tris.Add(c);}
    public int Count=>pos.Count;
    public void Box(Vector3 p,Vector3 size,int c,int glow=0){
        for(int i=0;i<6;i++){
            Vector3 n=i%3==0?Vector3.right:i%3==1?Vector3.up:Vector3.forward;
            n*=i<3?1:-1;
            var a=i%3==0?Vector3.up:Vector3.right;var b=Vector3.Cross(n,a);
            int k=Count;
            for(int j=0;j<4;j++)Point(p+Vector3.Scale(size*.5f,n+(j<2?-a:a)+(j==1||j==2?b:-b)),n,C(c,glow));
            Face(k,k+2,k+1);Face(k,k+3,k+2);
        }
    }
    public void Ball(Vector3 p, Vector3 radii,int c,int nr=12,int glow=0,float tilt=0){
        var rot=Quaternion.Euler(tilt,0,0);
        int k=Count;
        int ny=nr/2+1;
        for(int j=0;j<=ny;j++){
            float y=PI*(j/(float)ny-.5f);
            for(int i=0;i<nr;i++){
                float a=i*2*PI/nr;
                Vector3 n=V(Cos(a)*Cos(y),Sin(y),Sin(a)*Cos(y));
                Point(p+rot*Vector3.Scale(n,radii),rot*V(n.x/radii.x,n.y/radii.y,n.z/radii.z).normalized,C(c,glow));
                if(j==0)continue;
                int u=k+(j-1)*nr+i,v=k+(j-1)*nr+(i+1)%nr;
                Face(u,u+nr,v);Face(v,u+nr,v+nr);
            }
        }
    }
    public void Rod(Vector3 start,Vector3 end,float r,float s,int c,int glow=0,int nr=10){
        var d=(end-start).normalized;
        var a=Vector3.Cross(d,Abs(d.y)>.9f?Vector3.right:Vector3.up).normalized;
        var b=Vector3.Cross(d,a);
        int k=Count;
        for(int i=0;i<nr;i++){
            var n=a*Cos(i*PI*2/nr)+b*Sin(i*PI*2/nr);
            var slope=(n+d*((r-s)/Vector3.Distance(start,end))).normalized;
            Point(start+r*n,slope,C(c,glow));Point(end+s*n,slope,C(c,glow));
            int u=k+i*2,v=k+(i+1)%nr*2;
            Face(u,v,u+1);Face(v,v+1,u+1);
            if(i>=2){Face(k,u,u-2);Face(k+1,u-1,u+1);}
        }
    }
    public void Ring(Vector3 p,float radius,float w,int c,int glow=0,bool vertical=false,int n=48){
        Vector3 At(int i)=>p+radius*V(Cos(2*PI*i/n),vertical?Sin(2*PI*i/n):0,vertical?0:Sin(2*PI*i/n));
        for(int i=0;i<n;i++)Rod(At(i),At(i+1),w,w,c,glow,5);
    }
    static Material shared;
    public Transform Bake(string name,Transform root,Vector3 offset=default,bool unique=false){
        var t=Node(name,root,offset);
        var mesh=new Mesh{name=name,indexFormat=Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
        mesh.SetVertices(pos);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetUVs(0,uv);
        mesh.SetTriangles(tris,0);if(Application.isPlaying)mesh.UploadMeshData(true);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        if(!shared)shared=new Material(Resources.Load<Shader>("Felt"));
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=unique?new Material(shared):shared;
        return t;
    }
}

