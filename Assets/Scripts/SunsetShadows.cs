using UnityEngine;
using static UnityEngine.Mathf;

// Local light map, snapped to texel centres. Includes ground contact, long evening shadows
// and grazing shadows from trees outside the range of Unity's real time cascades.
public sealed class SunsetShadows {
    const int Size=1024;
    const float Scale=3;
    readonly Texture2D texture=new Texture2D(Size,Size,TextureFormat.R8,false,true){
        wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,name="Тени степи",hideFlags=HideFlags.HideAndDontSave};
    readonly byte[] shade=new byte[Size*Size];
    Vector2 origin;
    public void Begin(Vector3 rider){
        System.Array.Clear(shade,0,shade.Length);
        origin=new Vector2(Round(rider.x*Scale)-Size/2,Round(rider.z*Scale)-Size/2);
    }
    void Oval(Vector3 p,float shift,float width,float depth,int density){
        float cx=(p.x+shift*.25f)*Scale-origin.x;
        float cy=(p.z-shift)*Scale-origin.y;
        float rx=Max(.5f,width*Scale),ry=Max(.5f,depth*Scale);
        int lo=Max(0,FloorToInt(cx-rx-.27f*ry)),hi=Min(Size-1,CeilToInt(cx+rx+.27f*ry));
        int bottom=Max(0,FloorToInt(cy-ry)),top=Min(Size-1,CeilToInt(cy+ry));
        for(int j=bottom;j<=top;j++){
            float v=(j-cy)/ry;
            for(int i=lo;i<=hi;i++){
                float u=(i-cx+.25f*(j-cy))/rx;
                float r=1-u*u-v*v;
                if(r<=0)continue;
                int index=j*Size+i;
                int weight=(int)(density*Min(1,r*2.7f));
                if(shade[index]<weight)shade[index]=(byte)weight;
            }
        }
    }
    public void Cast(Vector3 p,float s,int shape){
        if(shape==0||shape==1){
            Oval(p,.1f,1.63f*s,1.6f*s,130);
            Oval(p,5*s,.52f*s,6.7f*s,130);
            Oval(p,12*s,2.4f*s,5*s,117);
            Oval(p,16*s,3.8f*s,6.5f*s,101);
            Oval(p+new Vector3(1.7f*s,0,0),18*s,2.4f*s,6.3f*s,109);
        }else if(shape==2){
            Oval(p,.23f*s,1.89f*s,1.8f*s,152);
            Oval(p,1.88f*s,1.09f*s,2.65f*s,120);
        }else if(shape==3){
            Oval(p,.6f*s,1.45f*s,2.15f*s,73);
        }else if(shape==4){
            Oval(p,0,4*s,3.96f*s,171);
            Oval(p,3.92f*s,3.35f*s,8.35f*s,124);
        }
    }
    public void Finish(){
        texture.LoadRawTextureData(shade);texture.Apply(false,false);
        Shader.SetGlobalTexture("_TreeShade",texture);
        Shader.SetGlobalVector("_ShadowArea",new Vector4((.5f-origin.x)/Size,(.5f-origin.y)/Size,Scale/Size,1));
    }
    public void Release(){
        if(Application.isPlaying)Object.Destroy(texture);else Object.DestroyImmediate(texture);
        Shader.SetGlobalVector("_ShadowArea",Vector4.zero);
    }
}
