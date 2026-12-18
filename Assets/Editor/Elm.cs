using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
public static partial class FreeRideEditor {
    // Leaf clusters with a connected midrib, alternate side shoots and pointed tips.
    static Texture2D ElmMask(){
        const int W=256;
        var pixels=new Color32[W*W];
        Vector2 Axis(float a)=>new Vector2(Cos(a),Sin(a));
        void Stroke(Vector2 a,Vector2 b,float radius,bool leaf){
            Vector2 v=b-a;
            float len=v.magnitude;
            Vector2 n=v/len;
            int value=leaf?R.Range(120,246):48;
            int top=Min(W-1,CeilToInt(Max(a.y,b.y)+radius+1));
            int right=Min(W-1,CeilToInt(Max(a.x,b.x)+radius+1));
            for(int y=Max(0,FloorToInt(Min(a.y,b.y)-radius-1));y<=top;y++)
                for(int x=Max(0,FloorToInt(Min(a.x,b.x)-radius-1));x<=right;x++){
                    float t=((x-a.x)*n.x+(y-a.y)*n.y)/len;
                    if(t<0||t>1)continue;
                    float d=((x-a.x)*n.y-(y-a.y)*n.x);
                    float w=leaf?radius*Pow(Sin(PI*Pow(t,.83f)),.82f):Lerp(radius,.52f,t);
                    if(Abs(d)>w)continue;
                    int c=leaf?RoundToInt(value*(d>0?.96f:.72f)+19*t+(Abs(d)<.62f?18:0)):value;
                    pixels[x+y*W]=new Color32((byte)Min(c,255),0,0,255);
                }
        }
        void Twig(Vector2 a,Vector2 b,int depth){
            Stroke(a,b,depth==2?2.45f:1.04f,false);
            var v=b-a;float angle=Atan2(v.y,v.x);
            for(int j=0;j<(depth==2?10:12);j++){
                float t=.09f+j*(depth==2?.085f:.076f);
                var p=a+v*t;
                float q=angle+(j%2==0?1:-1)*R.Range(.56f,1.26f);
                if(depth==2)Twig(p,p+Axis(q)*Lerp(109,28,t),1);
                else Stroke(p,p+Axis(q)*R.Range(17f,32f),R.Range(4.3f,9f),true);
            }
            Stroke(b,b+v.normalized*23,6,true);
        }
        Twig(new Vector2(128,0),new Vector2(121,222),2);
        var tex=new Texture2D(W,W,TextureFormat.RGBA32,true,true){
            name="Мелкая листва вяза",wrapMode=TextureWrapMode.Clamp,anisoLevel=2,filterMode=FilterMode.Trilinear};
        tex.SetPixels32(pixels);tex.Apply();return tex;
    }
    static Mesh Elm(int type){
        R.InitState(618+type*647);
        var tree=new Geo();
        Vector3 flat(float a)=>V(Cos(a),0,Sin(a));
        var up=Vector3.up;
        var lean=type==0?V(.34f,0,.09f):V(-.56f,0,.17f);
        void Branch(Vector3 a,Vector3 b,float ra,float rb,int sides){
            Vector3 axis=(b-a).normalized;
            Vector3 e=Vector3.Cross(axis,Abs(axis.y)<.8f?up:Vector3.forward).normalized;
            Vector3 f=Vector3.Cross(axis,e);
            Vector3 bend=(R.insideUnitSphere+.32f*up)*Vector3.Distance(a,b)*.109f;
            int rings=ra>.11f?5:3;
            int index=tree.Count;
            for(int k=0;k<=rings;k++){
                float t=k/(float)rings;
                Vector3 p=Vector3.Lerp(a-axis*ra*.29f,b+axis*rb*.32f,t)+bend*Sin(t*PI);
                float r=Lerp(ra,rb,t);
                for(int j=0;j<sides;j++){
                    float angle=2*PI*j/sides;
                    var n=e*Cos(angle)+f*Sin(angle);
                    tree.Point(p+n*r*(.98f+.096f*Sin(angle*3.1f+t)),n,C(j%3==0?0x493326:0x544132));
                    if(k==0)continue;
                    int m=index+sides*k+j,l=index+sides*k+(j+1)%sides;
                    tree.Face(m-sides,l-sides,m);tree.Face(l-sides,l,m);
                }
            }
        }
        void Spray(Vector3 p,Vector3 dir,float size){
            Vector3 basePoint=p-dir*.23f;
            for(int j=0;j<9;j++){
                Vector3 d=(dir*.62f+R.insideUnitSphere*1.38f+up*.18f).normalized;
                Vector3 n=(d+up*.39f+R.insideUnitSphere*.39f).normalized;
                Vector3 end=basePoint+d*size*R.Range(.71f,1.22f);
                var w=Vector3.Cross(d,R.onUnitSphere).normalized*size*R.Range(.279f,.436f);
                int k=tree.Count;
                int light=type==0?(d.y>.38f?0xabb653:0x829344):(d.y>.39f?0xb7af54:0x858338);
                if(R.value<.19f)light=0x657635;
                var low=C(type==0?0x445125:0x545624,255);
                tree.Leaf(basePoint-w,n,low,0,0);
                tree.Leaf(basePoint+w,n,low,1,0);
                tree.Leaf(end+w,n,C(light,255),1,1);
                tree.Leaf(end-w,n,C(light,255),0,1);
                tree.Face(k,k+1,k+2);tree.Face(k,k+2,k+3);
            }
        }
        Vector3 foot=V(0,-.84f,0),mid=lean*.36f+up*1.06f;
        Vector3 fork=lean+up*(type==0?2.11f:1.49f);
        Branch(foot,mid,.476f,.271f,12);
        Branch(mid,fork,.302f,.212f,11);
        for(int i=0;i<6;i++)Branch(mid*.61f,flat(i*2.39f)*R.Range(.7f,1.43f)-up*.31f,.153f,.047f,7);
        for(int i=0;i<8;i++){
            float a=i*2.4f;
            Vector3 d=flat(a);
            var origin=Vector3.Lerp(mid,fork,R.Range(.19f,1));
            float height=(i==0?3.74f:R.Range(1.38f,3.38f))*(type==0?1:.76f);
            var elbow=origin+up*(height*.58f)+d*R.Range(.38f,.97f);
            var tip=elbow+up*(height*.42f)+d*(i==0?.23f:R.Range(.61f,1.83f))+lean*.71f;
            Branch(origin,elbow,.179f,.098f,8);Branch(elbow,tip,.11f,.058f,7);
            for(int j=0;j<5;j++){
                var stem=Vector3.Lerp(elbow,tip,Min(1,.23f+j*.225f));
                var axis=flat(a+j*1.76f);
                var q=stem+axis*R.Range(.57f,1.26f)+up*R.Range(.38f,1.17f);
                Branch(stem,q,.053f,.018f,5);
                for(int l=0;l<5;l++){
                    var vec=(flat(a+j*1.76f+l*2.41f)+axis*.54f+up*R.Range(-.52f,1.46f)).normalized;
                    var from=Vector3.Lerp(stem,q,Min(1,.48f+l*.16f));
                    var to=from+vec*R.Range(.39f,.91f);
                    Branch(from,to,.019f,.007f,4);Spray(to,vec,R.Range(.63f,1.12f));
                }
            }
        }
        var temp=tree.Bake("Вяз "+(type+1),null);
        var mesh=temp.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(temp.gameObject);
        return mesh;
    }
}
