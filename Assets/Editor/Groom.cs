using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
public static partial class FreeRideEditor {
    static partial void Groom(SkinnedMeshRenderer horse){
        R.InitState(8051);
        var source=Asset<Mesh>("Horse.asset");
        var mesh=new Mesh{name="Гнедой • грива и оголовье",indexFormat=IndexFormat.UInt32};
        var pts=new List<Vector3>();var normals=new List<Vector3>();var rest=new List<Vector3>();
        var tex=new List<Vector2>();var bone=new List<BoneWeight>();
        var colors=new List<Color32>();var faces=new List<int>();
        var p0=source.vertices;var n0=source.normals;var uv0=source.uv2;var col=source.colors32;
        var bw=source.boneWeights;var tris=source.triangles;
        int[] remap=new int[p0.Length];
        void Pt(Vector3 p,Vector3 n,Color32 c,BoneWeight b,Vector2 st){
            pts.Add(p);rest.Add(p);normals.Add(n);colors.Add(c);tex.Add(st);bone.Add(b);
        }
        void Face(int a,int b,int c){faces.Add(a);faces.Add(b);faces.Add(c);}
        for(int i=0;i<p0.Length;i++){
            remap[i]=-1;var p=p0[i];var c=col[i];
            if(c.a==1&&bw[i].boneIndex0!=3)continue;
            // Tilt the ears independently. The ear base follows the skull while the poll flexes.
            if(c.a==5&&p.y>2.112f&&Abs(p.x)>.06f){
                float k=Clamp01((p.y-2.112f)/.15f);
                p.x+=Sign(p.x)*k*(p.x>0?.019f:.006f);
                p.z+=k*(p.x>0?-.029f:.009f);
                p.y-=k*(p.x>0?.014f:.006f);
            }
            if(c.a==7&&p.z>1.50f)p.z-=.015f;
            remap[i]=pts.Count;
            Pt(p,n0[i],c,bw[i],uv0[i]);
        }
        for(int i=0;i<tris.Length;i+=3){
            int a=remap[tris[i]],b=remap[tris[i+1]],c=remap[tris[i+2]];
            if(a>=0&&b>=0&&c>=0)Face(a,b,c);
        }
        BoneWeight Joint(int n)=>new BoneWeight{boneIndex0=n,weight0=1};
        BoneWeight Blend(int a,int b,float f){
            f=SmoothStep(0,1,f);
            if(f>.5f){(a,b)=(b,a);f=1-f;}
            return new BoneWeight{boneIndex0=a,weight0=1-f,boneIndex1=b,weight1=f};
        }
        // Curved, tapered locks. A second finer layer breaks the silhouette.
        void Hair(System.Func<float,Vector3> path,float radius,Color32 tint,BoneWeight weights,int steps){
            int start=pts.Count;
            Vector3 prev=Vector3.forward;
            for(int j=0;j<=steps;j++){
                float uStep=(float)j/steps;
                float f=uStep*(.58f+.42f*uStep);
                var p=path(f);
                var dir=(path(Min(f+.015f,1))-path(Max(0,f-.015f))).normalized;
                var across=Vector3.Cross(dir,Vector3.up);
                if(across.sqrMagnitude<.015f)across=Vector3.Cross(dir,Vector3.right);
                across=Vector3.ProjectOnPlane(j==0?across:prev,dir).normalized;
                prev=across;
                var outwards=Vector3.Cross(across,dir);
                float r=radius*(.07f+.93f*Pow(1-f*f,.88f));
                for(int s=0;s<4;s++){
                    float a=PI*.5f*s;
                    Vector3 n=Cos(a)*across+Sin(a)*outwards;
                    Pt(p+r*(Cos(a)*across+.63f*Sin(a)*outwards),n,tint,weights,new Vector2(s/3f,f));
                    if(j==0)continue;
                    int m=start+j*4+s,l=start+j*4+(s+1)%4;
                    Face(m-4,m,l);Face(m-4,l,l-4);
                }
            }
        }
        float Crest(float z){
            float[] heights={1.682f,1.687f,1.711f,1.757f,1.798f,1.839f,1.881f,1.924f,1.966f,2.015f,2.056f,2.086f,2.104f,2.119f};
            float j=Clamp((z-.35f)/.05f,0,12.99f);
            return Lerp(heights[(int)j],heights[(int)j+1],j%1);
        }
        for(int i=0;i<478;i++){
            float z=R.Range(.377f,.954f);
            float k=Clamp01((z-.376f)/.578f);
            float x=R.Range(-.029f,.027f);
            float y=Crest(z)-.016f;
            float lift=R.Range(.043f,.088f)*(1-.31f*k);
            bool fine=i>=230;
            float wide=(fine?R.Range(.0011f,.0033f):R.Range(.0048f,.0112f));
            float dir=R.value<.948f?-1:1;
            float side=R.Range(.138f,.222f)*(dir>0?.22f:1)*(.99f-.14f*k);
            float drop=R.Range(.145f,.278f)*(dir>0?.53f:1)*(1-.3f*k);
            float lag=R.Range(.194f,.354f)*(dir>0?1.17f:1);
            float wave=R.Range(0,2*PI);
            var tint=C(new[]{0x302019,0x211c1a,0x372522,0x261d1e,0x443028,0x1e1a19,0x493733}[R.Range(0,7)],9);
            Vector3 Lock(float u){
                float a=Sin(PI*u);
                float flow=Sin(6.7f*u+wave);
                return V(x+dir*(side*(1-Pow(1-u,2.2f))+.015f*flow*u+.023f*Sin(16*z)*u),
                    y+lift*Sin(PI*Pow(u,.82f))-.016f*u-drop*u*u+.011f*flow*a,
                    z-lag*Pow(u,1.2f)-a*.048f+.013f*u*flow);
            }
            var b=z<.896f?Blend(0,1,(y+z*.44f-1.602f)/.41f):Blend(1,2,(z-.895f)/.24f);
            Hair(Lock,wide,tint,b,fine?10:17);
        }
        for(int i=0;i<68;i++){
            float x=R.Range(-.057f,.055f),width=R.Range(.0017f,.008f),end=R.Range(.209f,.302f);
            float dy=R.Range(.037f,.069f),a=R.value*6.28f;
            Hair(u=>V(x+.043f*u+.022f*Sin(a+4*u)*u,2.101f+dy*Sin(PI*u)-.114f*u*u,1.025f+end*u),
                width,C(i%2==0?0x2d201d:0x382622,9),Joint(2),13);
        }
        // The browband follows the headstall over the poll, just behind the ears.
        var tack=new Geo();
        Vector3 Band(float a,float z){
            return V(.152f*Sin(a),1.977f+.158f*Cos(a),z+.069f*(1-Cos(a)));
        }
        for(int j=0;j<40;j++){
            float a=(j-20)*.076f,b=(j-19)*.076f;
            Vector3 n=V(Sin(a),Cos(a),-.19f).normalized;
            tack.Rod(Band(a,.961f),Band(b,.961f),.019f,.019f,0x592c1a,2,10);
            foreach(float z in new[]{.95f,.973f}){
                tack.Rod(Band(a,z)+.014f*n,Band(b,z)+.014f*n,.0021f,.0021f,0xcf9546,6,6);
            }
            if(j%4==0)tack.Ball(Band(a,.96f)+n*.0185f,V(.006f,.006f,.006f),0xe3aa55,8,6);
        }
        tack.Ball(V(0,2.159f,.953f),V(.019f,.0095f,.019f),0xdda04c,14,6);
        tack.Ball(V(0,2.167f,.95f),V(.0115f,.006f,.0115f),0x1e7772,12,2);
        var temp=tack.Bake("Оголовье",null);
        var obj=temp.GetComponent<MeshFilter>().sharedMesh;
        int offset=pts.Count;
        var tc=obj.colors32;var tn=obj.normals;var tv=obj.vertices;
        for(int i=0;i<tv.Length;i++)Pt(tv[i],tn[i],tc[i],Blend(1,2,(tv[i].z-.895f)/.24f),new Vector2(tv[i].x,tv[i].y));
        foreach(int i in obj.triangles)faces.Add(i+offset);
        Object.DestroyImmediate(temp.gameObject);Object.DestroyImmediate(obj);
        mesh.SetVertices(pts);mesh.SetNormals(normals);mesh.SetColors(colors);
        mesh.SetUVs(0,rest);mesh.SetUVs(1,tex);mesh.SetTriangles(faces,0);
        mesh.boneWeights=bone.ToArray();mesh.bindposes=source.bindposes;mesh.RecalculateBounds();
        horse.sharedMesh=mesh;
    }
}
