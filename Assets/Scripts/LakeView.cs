using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;

// Draw only a coarse bank and nearby vegetation into the reflection.
// Projection is world-space so the ripples remain on the surface for both eyes.
public sealed class LakeView {
    readonly Camera mirror,eye;
    readonly Transform coast;
    readonly RenderTexture buffer;
    readonly SteppeLand land;
    readonly Mesh mesh;
    readonly Material material;
    float last=-2;
    Vector3 previous;
    float yaw;
    public LakeView(Transform root,Camera main,SteppeLand world){
        land=world;eye=main;
        mirror=Node("Озёра • отражение",root).gameObject.AddComponent<Camera>();
        mirror.enabled=false;
        mirror.stereoTargetEye=StereoTargetEyeMask.None;
        mirror.allowMSAA=false;mirror.allowHDR=false;
        mirror.useOcclusionCulling=false;mirror.cullingMask=(1<<28)|(1<<29);
        mirror.clearFlags=CameraClearFlags.SolidColor;mirror.backgroundColor=Color.clear;
        mirror.nearClipPlane=.16f;mirror.farClipPlane=1260;
        mirror.fieldOfView=91;mirror.aspect=2;
        buffer=new RenderTexture(768,384,16,RenderTextureFormat.ARGB32){name="Берег",wrapMode=TextureWrapMode.Clamp};
        buffer.Create();mirror.targetTexture=buffer;
        eye.cullingMask&=~(1<<29);
        coast=Node("Дальний берег",root);
        coast.gameObject.layer=29;
        const int W=161;
        var pos=new Vector3[W*W];var tri=new int[(W-1)*(W-1)*6];
        int k=0;
        float Axis(int i){int a=Abs(i-80);return Sign(i-80)*(Min(a,39)*3+Clamp(a-39,0,24)*13+Max(a-63,0)*57);}
        for(int z=0;z<W;z++)for(int x=0;x<W;x++){
            int i=z*W+x;pos[i]=V(Axis(x),0,Axis(z));
            if(z==0||x==0)continue;
            tri[k++]=i-W-1;tri[k++]=i-1;tri[k++]=i;
            tri[k++]=i-W-1;tri[k++]=i;tri[k++]=i-W;
        }
        mesh=new Mesh{name="Рельеф в воде",vertices=pos,triangles=tri,bounds=new Bounds(V(0,100,0),V(2900,240,2900))};
        coast.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var mr=coast.gameObject.AddComponent<MeshRenderer>();
        mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        material=new Material(Resources.Load<Shader>("Shore"));
        mr.sharedMaterial=material;
    }
    public void Render(Vector3 rider,bool low,bool force=false){
        float gain=1-SmoothStep(0,1,(rider.y-14)/27);
        if(low)gain*=1-SmoothStep(0,1,(rider.y-4)/13);
        Shader.SetGlobalFloat("_BankStrength",gain);
        if(gain<=0){last=-1;return;}
        Vector3 p=eye.transform.position;float heading=eye.transform.eulerAngles.y;
        float changed=Abs(DeltaAngle(heading,yaw));
        if(!force && changed<16&& (p-previous).sqrMagnitude<4&&Time.time-last<(low?.15f:.066f))return;
        if(!force && changed<6 && (p-previous).sqrMagnitude<.015f&&Time.time-last<.38f)return;
        previous=p;yaw=heading;last=Time.time;
        coast.position=V(3*Round(p.x/3),0,3*Round(p.z/3));
        mirror.transform.SetPositionAndRotation(V(p.x,-p.y,p.z),Quaternion.Euler(-18,heading,0));
        mirror.Render();
        Shader.SetGlobalTexture("_BankMap",buffer);
        Shader.SetGlobalMatrix("_BankVP",mirror.projectionMatrix*mirror.worldToCameraMatrix);
    }
    public void Release(){
        Shader.SetGlobalFloat("_BankStrength",0);
        if(mirror)mirror.targetTexture=null;
        buffer.Release();Object.Destroy(buffer);Object.Destroy(mesh);Object.Destroy(material);
    }
}
