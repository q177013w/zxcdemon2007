using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
public static partial class FreeRideEditor {
    static Transform PlaceMesh(string name,Transform root,Vector3 p,Mesh mesh,Material mat){
        var t=Node(name,root,p);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=t.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        return t;
    }
    static void Ground(SteppeLand land){
        const int half=228,W=half*2+1;
        float Axis(int i){
            int d=Abs(i-half);
            float a=1.5f*Min(d,80)+3*Clamp(d-80,0,48)+9*Clamp(d-128,0,36)+27*Clamp(d-164,0,36)+81*Max(d-200,0);
            return i<half?-a:a;
        }
        var vertices=new Vector3[W*W];
        var indices=new List<int>();
        for(int z=0;z<W;z++)for(int x=0;x<W;x++){
            int i=z*W+x;
            vertices[i]=V(Axis(x),0,Axis(z));
            if(x*z==0)continue;
            indices.Add(i-W-1);indices.Add(i-1);indices.Add(i);
            indices.Add(i-W-1);indices.Add(i);indices.Add(i-W);
        }
        var ground=new Mesh{name="Рельеф",indexFormat=IndexFormat.UInt32,vertices=vertices,triangles=indices.ToArray(),bounds=new Bounds(V(0,100,0),V(7700,236,7700))};
        land.hills=PlaceMesh("Земля и озёра",land.transform,Vector3.zero,ground,Paint("Hills"));
        land.grasses=new Transform[3];
        for(int level=0;level<3;level++){
            var mat=Paint("Stipa");
            mat.enableInstancing=true;
            mat.SetFloat("_Range",new float[]{23,51,100}[level]);
            mat.SetFloat("_Near",new float[]{-5,13,31}[level]);
            int size=SteppeLand.span[level];
            var mesh=Meadow(level,size);
            var layer=land.grasses[level]=Node(new[]{"Ковыль и тюльпаны","Разнотравье","Луга"}[level],land.transform);
            for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++)
                PlaceMesh("Куртина",layer,V(i*size,0,j*size),mesh,mat);
        }
    }
    static Mesh Meadow(int level,int size){
        var pos=new List<Vector3>();var indices=new List<int>();var uv=new List<Vector2>();var colors=new List<Color32>();
        Vector3 p=Vector3.zero;
        Vector2 Angle(float angle)=>new Vector2(Cos(angle),Sin(angle));
        void Point(float y,Vector2 d,Color32 c){
            pos.Add(p+Vector3.up*y);uv.Add(d);colors.Add(c);
        }
        void Face(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
        float half=size*.5f;
        Vector3 Root()=>V(R.Range(-half,half),0,R.Range(-half,half));
        int tufts=new int[]{1210,820,705}[level];
        float width=new float[]{.018f,.062f,.136f}[level];
        Color32 baseColor=C(0x190000),mid=C(0x990000),tip=C(0xff0000),awn=C(0xffff00,160);
        for(int j=0;j<tufts;j++){
            Vector3 center=Root();
            float growth=R.Range(.22f,.61f);
            for(int l=0;l<(level==0?8:6);l++){
                p=center+Root()*(.246f/size);
                bool seed=l==0||R.value<.071f;
                float length=growth*R.Range(.64f,1.32f)*(seed?1.26f:1);
                float angle=R.value*6.28f;
                var w=Angle(angle)*width*R.Range(.57f,1.42f)*(seed?.57f:1);
                var bend=Angle(angle+1.57f)*length*R.Range(.14f,.57f);
                int i=pos.Count;
                Point(0,-w*1.35f,baseColor);Point(0,w*1.35f,baseColor);
                if(level>0&&!seed){
                    Point(length,bend,tip);Face(i,i+1,i+2);continue;
                }
                Point(length*.56f,bend*.29f-w*.84f,mid);
                Point(length*.56f,bend*.29f+w*.84f,mid);
                Point(length,bend,seed?awn:tip);
                Face(i,i+1,i+2);Face(i+2,i+1,i+3);Face(i+2,i+3,i+4);
                if(seed){
                    Point(length*1.11f,bend*1.22f-w*1.31f,awn);Point(length*1.11f,bend*1.22f+w*1.31f,awn);
                    Point(length*1.28f,bend*1.66f,awn);
                    Face(i+4,i+5,i+6);Face(i+6,i+5,i+7);
                }
            }
        }
        // Low dense fescue fills the exposed gaps between the tall seed stems.
        for(int j=0;j<(level==0?1630:level==1?1030:710);j++){
            p=Root();float a=R.value*6.283185f;
            float w=level==0?.042f:level==1?.114f:.21f;
            float h=R.Range(.115f,.327f);
            for(int g=0;g<3;g++){
                var d=Angle(a+g*2.0944f);
                var along=Angle(a+1.57f+g*2.0944f);
                int o=pos.Count;
                Point(0,-w*d,baseColor);Point(0,w*d,baseColor);
                Point(h*R.Range(.68f,1.23f),along*h*R.Range(.32f,.92f),C(0xbc0000));Face(o,o+1,o+2);
            }
        }
        if(level<2)for(int j=0;j<(level==0?68:59);j++){
            Vector3 center=Root();
            int col=new[]{0xc73016,0xbe1c09,0xefaf29,0xffefca,0x866ba5}[R.Range(0,5)];
            for(int l=0;l<8;l++){
                p=center+Root()*(1.9f/size);
                float s=level==0?1:1.55f;
                float h=R.Range(.33f,.71f);
                Vector2 v=Angle(R.value*6.28f)*.006f*s;
                Vector2 d=Angle(R.value*6.28f)*.132f;
                int i=pos.Count;
                Point(0,-v,C(0x1d330b,255));Point(0,v,C(0x1d330b,255));
                Point(h,d,C(0x719233,255));Face(i,i+1,i+2);
                for(int k=0;k<5;k++){
                    var a=Angle((k+.5f)*PI*.4f)*s;
                    var b=Angle((k-.5f)*PI*.4f)*s;
                    i=pos.Count;
                    Point(h-.018f,d,C(0x74200a,255));
                    Point(h+.033f*s,d+a*.036f,C(col,255));
                    Point(h+.033f*s,d+b*.036f,C(col,255));
                    Point(h+.064f*s,d+(a+b)*.025f,C(col,255));
                    Face(i,i+1,i+2);Face(i+2,i+1,i+3);
                }
            }
        }
        var mesh=new Mesh{name="Травы "+level,indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(pos);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);
        mesh.bounds=new Bounds(V(0,100,0),V(size+5,232,size+5));
        return mesh;
    }
}
