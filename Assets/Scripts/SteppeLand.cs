using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;

[ExecuteAlways]
public sealed class SteppeLand:MonoBehaviour {
    public Groves groves;
    public Texture2D ground,sky;
    public TextAsset relief;
    public Transform hills;
    public Transform[] grasses;
    public Transform[] shelters;
    public Transform fire,flame;
    public Light coals;
    [Range(0,2)] public float wind=1;
    public const float Period=6144;
    Texture2D map;
    byte[] data;
    void OnEnable(){if(relief)Bind();}
    void OnDisable(){
        if(map){if(Application.isPlaying)Destroy(map);else DestroyImmediate(map);}
        data=null;
    }
    public void Bind(){
        if(!map){
            data=relief.bytes;
            map=new Texture2D(2048,2048,TextureFormat.RGBA32,false,true){
                wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear,
                name="Высота, влажность, свет",hideFlags=HideFlags.HideAndDontSave};
            map.LoadRawTextureData(data);map.Apply(false,true);
        }
        Shader.SetGlobalTexture("_AtlasLand",map);
        Shader.SetGlobalTexture("_Clouds",sky);
        Shader.SetGlobalTexture("_Field",ground);
        Shader.SetGlobalFloat("_PrairieWind",wind);
    }
    float Read(int i,int j){
        int k=((i&2047)+((j&2047)<<11))*4;
        return data[k]-16+data[k+1]/255f;
    }
    public float Height(float x,float z){
        if(data==null)Bind();
        float u=x/3+1024,v=z/3+1024;
        int i=FloorToInt(u),j=FloorToInt(v);
        return Lerp(Lerp(Read(i,j),Read(i+1,j),u-i),Lerp(Read(i,j+1),Read(i+1,j+1),u-i),v-j);
    }
    public Vector3 Here(float x,float z)=>V(x,Height(x,z),z);
    // Same spacing and diagonal as the triangles in Pasture.Ground.
    // Far trees need the rendered height rather than a denser sample beneath the triangles.
    public float SurfaceY(float x,float z,Vector3 centre){
        void Sample(float a,float c,out float lo,out float hi){
            float d=Abs(a-c);
            float step=d<120?1.5f:d<264?3:d<588?9:d<1560?27:81;
            float start=d<120?0:d<264?120:d<588?264:d<1560?588:1560;
            float edge=start+step*Floor((d-start)/step);
            lo=a>=c?c+edge:c-edge-step;
            hi=lo+step;
        }
        Sample(x,centre.x,out float x0,out float x1);
        Sample(z,centre.z,out float z0,out float z1);
        float a=(x-x0)/(x1-x0),b=(z-z0)/(z1-z0);
        float H(float u,float v)=>Max(0,Height(u,v));
        return H(x0,z0)*(1-Max(a,b))+H(x1,z1)*Min(a,b)+(a>b?H(x1,z0):H(x0,z1))*Abs(a-b);
    }
    public static readonly int[] span={12,24,48};
    public void Follow(Vector3 rider){
        Shader.SetGlobalFloat("_PrairieWind",wind);
        var centre=V(3*Round(rider.x/3),0,3*Round(rider.z/3));
        bool shifted=hills.position!=centre;
        hills.position=centre;
        if(groves)groves.Follow(rider,shifted);
        for(int i=0;i<grasses.Length;i++){
            int s=span[i];
            var p=V(s*Round(rider.x/s),0,s*Round(rider.z/s));
            if(grasses[i].position!=p)grasses[i].position=p;
        }
        float t=Time.time;
        if(flame)flame.localScale=V(1,.95f+.12f*Sin(t*12)+.07f*Sin(t*19),1);
        if(coals)coals.intensity=2.4f+.41f*Sin(t*12)+.38f*Cos(t*21);
    }
    public Vector3 Move(Vector3 p,Vector3 velocity){
        Vector3 q=p+velocity;
        if(q.x*q.x+q.z*q.z<900){
            foreach(var item in shelters)Avoid(ref q,item.position,3.8f*item.localScale.x);
            Avoid(ref q,fire.position,1.52f);
        }
        if(groves)groves.Avoid(ref q);
        q.y=Height(q.x,q.z);
        if(q.y<-.12f){
            Vector3 n=V(Height(p.x+.6f,p.z)-Height(p.x-.6f,p.z),0,Height(p.x,p.z+.6f)-Height(p.x,p.z-.6f)).normalized;
            var slide=p+Vector3.ProjectOnPlane(velocity,n);
            slide.y=Height(slide.x,slide.z);
            return slide.y>=-.12f?slide:p;
        }
        return q;
    }
    static void Avoid(ref Vector3 q,Vector3 center,float r){
        var d=q-center;d.y=0;
        if(d.sqrMagnitude<r*r)q=center+r*d.normalized;
    }
}
