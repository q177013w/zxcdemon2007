using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
using Object=UnityEngine.Object;
public static partial class FreeRideEditor {
    static void Wilds(SteppeLand land){
        var plants=land.groves=Node("Вяз, полынь и тростник",land.transform).gameObject.AddComponent<Groves>();
        plants.foliage=Paint("Tamarisk");plants.foliage.enableInstancing=true;
        var shapes=new List<Mesh>();
        void Shape(string title,Geo g){
            var temp=g.Bake(title,null);shapes.Add(temp.GetComponent<MeshFilter>().sharedMesh);
            Object.DestroyImmediate(temp.gameObject);
        }
        Vector3 flat(float a)=>V(Cos(a),0,Sin(a));
        Vector3 up=Vector3.up;
        for(int variant=0;variant<2;variant++){
            var tree=new Geo();
            int bark=0x453526;
            void Crown(Vector3 p,float radius){
                for(int l=0;l<117;l++){
                    var r=R.insideUnitSphere;
                    var m=Vector3.Scale(r,V(1.34f,.78f,1))*radius;
                    var here=p+m;
                    Vector3 n=(r+up*.35f).normalized;
                    float a=R.value*6.28f;
                    Vector3 u=flat(a)*R.Range(.071f,.197f),v=(up+flat(a+1.57f)*R.Range(-1,1))*R.Range(.065f,.175f);
                    int k=tree.Count;
                    int c=variant==0?(r.y>.27f?0x9e9d47:0x626e30):(r.y>.31f?0xc1aa4e:0x7d792d);
                    if(R.value<.25f)c=0x4c572a;
                    float w=.05f+.07f*R.value;
                    tree.Point(here-u,n,C(c,115),w);
                    tree.Point(here-v,n,C(0x424425,65),w);
                    tree.Point(here+u,n,C(c,146),w);
                    tree.Point(here+v,n,C(c,247),w);
                    tree.Face(k,k+1,k+2);tree.Face(k,k+2,k+3);
                }
            }
            var fork=V(.25f,1.52f,.06f);
            tree.Rod(V(0,-.55f,0),fork,.41f,.254f,bark,0,9);
            for(int i=0;i<6;i++){
                var d=flat(i*2.4f);
                tree.Rod(fork*.47f,d*1.04f-up*.154f,.145f,.065f,bark,0,6);
                var elbow=fork+d*R.Range(.37f,1.53f)+up*R.Range(.61f,1.56f);
                var end=elbow+d*(i==0?.39f:R.Range(.49f,1.14f))+up*(i==0?1.69f:R.Range(.53f,1.46f))+Vector3.right*.46f;
                tree.Rod(fork,elbow,.177f,.108f,bark,0,7);
                tree.Rod(elbow,end,.116f,.066f,bark,0,7);
                for(int j=0;j<4;j++){
                    var q=end+flat(j*1.72f+i)*R.Range(.59f,1.44f)+up*R.Range(.31f,1.43f);
                    tree.Rod(end,q,.059f,.018f,bark,0,5);
                    Crown(q,R.Range(.73f,1.25f));
                    if(j%2==1){
                        var t=Vector3.Lerp(end,q,.44f)+flat(i+j)*.82f;
                        tree.Rod(end,t,.045f,.017f,bark,0,5);Crown(t,.81f);
                    }
                }
            }
            Shape("Вяз "+variant,tree);
        }
        var rock=new Geo();
        for(int i=0;i<10;i++){
            Vector3 p=i==0?Vector3.zero:flat(i*2.41f)*R.Range(.67f,1.91f);
            float s=i==0?1.06f:R.Range(.19f,.61f);
            int k=rock.Count;
            const int sides=9;
            for(int j=0;j<5;j++)for(int l=0;l<sides;l++){
                Vector3 v=flat(l*PI*2/sides);
                float y=j*.36f-.48f;
                var m=v*R.Range(.83f,1.16f)*(j==4?.33f:j==3?.76f:1)+up*y;
                int a=k+j*sides+l,b=k+j*sides+(l+1)%sides;
                rock.Point(p+Vector3.Scale(m,V(1,.83f,.77f))*s,(m+up*.13f).normalized,C(j>2?0x9f8465:0x5d5044));
                if(j>0){rock.Face(a-sides,a,b);rock.Face(a-sides,b,b-sides);}
                if(j==4&&l>1)rock.Face(k+36,a,a-1);
            }
        }
        Shape("Выходы песчаника",rock);
        var reeds=new Geo();
        for(int i=0;i<240;i++){
            var root=flat(R.value*PI*2)*R.value*1.8f-up*.34f;
            float h=R.Range(.81f,2.1f);
            var n=flat(i*.562f);
            var w=Vector3.Cross(n,up)*.033f;
            var top=root+up*h+Vector3.right*.28f+n*.19f;
            int k=reeds.Count;
            reeds.Point(root+w,n,C(0x555021));reeds.Point(root-w,n,C(0x555021));reeds.Point(top,n,C(0xc0ad4a,160),.19f);
            reeds.Face(k,k+1,k+2);
            if(i%6==0)reeds.Rod(top-up*.16f,top+up*.14f,.029f,.021f,0x775029,0,4);
        }
        Shape("Камыш",reeds);
        plants.species=shapes.ToArray();
        var sites=new List<Groves.Landmark>();
        void Add(float x,float z,int kind,float size){
            Vector3 p=land.Here(x,z);
            if(kind<3&&p.y<.23f)return;
            if(Abs(x)<4||x*x+z*z<680)return;
            sites.Add(new Groves.Landmark{point=p,shape=kind,scale=size,yaw=R.Range(0f,360f)});
        }
        Add(24,62,0,1.25f);Add(31,60,1,.76f);
        Add(-36,75,0,.91f);Add(-34,79,2,.89f);
        Add(-18,145,1,1.18f);Add(-26,155,0,.64f);
        Add(-30,163,0,.91f);Add(-24,146,2,.8f);
        Add(15,107,2,1.12f);Add(-52,212,1,.92f);Add(-44,209,0,1.24f);
        Add(-45,261,2,1.37f);
        for(int i=0;i<4800;i++){
            float x=R.Range(-3072f,3072),z=R.Range(-3072f,3072);
            if(x*x+z*z<50000)continue;
            bool tree=R.value<.33f;
            int n=tree?R.Range(1,6):R.Range(1,4);
            for(int j=0;j<n;j++)
                Add(x+R.Range(-17f,17),z+R.Range(-11f,11),tree?R.Range(0,2):2,R.Range(.47f,1.46f));
        }
        for(int i=0;i<62000;i++){
            float range=i<3100?442:3072;
            float x=R.Range(-range,range),z=R.Range(-range,range);
            float y=land.Height(x,z);
            if(y>-.19f&&y<.38f){
                for(int j=0;j<4;j++)Add(x+R.Range(-2f,2),z+R.Range(-1.5f,1.5f),3,R.Range(.43f,1.04f));
            }
            if(y>.52f&&y<2.31f&&R.value<.42f){
                int kind=R.value>.27f?R.Range(0,2):2;
                Add(x,z,kind,R.Range(.48f,1.29f));
            }
        }
        plants.sites=sites.ToArray();
    }
}
