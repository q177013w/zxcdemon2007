using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
using Object=UnityEngine.Object;
public static partial class FreeRideEditor {
    static void Camp(SteppeLand land){
        var camp=Node("Лагерь у озера",land.transform,land.Here(0,0));
        var g=new Geo();
        const int cloth=0xe6d5b7,wood=0x5d3525,red=0x902616,brass=0xcd9139;
        Vector3 Up(float h)=>Vector3.up*h;
        void Band(float h,float depth,float r,int c)=>g.Rod(Up(h),Up(h+depth),r,r,c,0,72);
        Band(-.2f,2.04f,3,cloth);
        g.Rod(Up(1.81f),Up(2.94f),3.12f,.58f,0xf3ddba,0,72);
        for(int i=0;i<36;i++){
            float a=PI*i/18;
            Vector3 u=V(Sin(a),0,Cos(a));
            g.Rod(u*3.114f+Up(1.811f),u*.58f+Up(2.952f),.014f,.011f,i%6==0?wood:0xbca484);
            if(i%3==0)g.Rod(u*3+Up(.03f),u*3+Up(1.8f),.016f,.016f,wood);
            for(int j=0;j<4;j++){
                Vector3 At(int n){
                    float angle=a+(j+n)*PI/72;
                    return V(Sin(angle)*3.056f,(j+n)%2==0?1.528f:1.689f,Cos(angle)*3.056f);
                }
                g.Rod(At(0),At(1),.012f,.012f,brass,0,5);
            }
        }
        Band(.03f,.23f,3.019f,red);Band(.22f,.026f,3.025f,brass);
        Band(1.46f,.28f,3.044f,red);Band(1.491f,.017f,3.05f,brass);
        Band(1.712f,.017f,3.05f,brass);Band(1.757f,.057f,3.122f,wood);
        Band(.64f,.034f,3.028f,wood);Band(1.27f,.034f,3.028f,wood);
        Band(2.92f,.184f,.625f,red);Band(3.094f,.045f,.664f,wood);
        Band(3.143f,.012f,.592f,0x211c16);
        g.Box(V(0,.92f,-3.024f),V(1.64f,1.89f,.18f),wood);
        g.Box(V(0,.91f,-3.129f),V(1.54f,1.8f,.065f),red);
        g.Box(V(0,.86f,-3.179f),V(1.23f,1.67f,.053f),0x255954);
        for(int j=0;j<2;j++)for(int k=0;k<3;k++){
            float x=j*.592f-.296f,y=.337f+.525f*k;
            g.Box(V(x,y,-3.209f),V(.54f,.476f,.042f),0x1a3636);
            g.Box(V(x,y,-3.232f),V(.469f,.416f,.033f),0x29716c);
            g.Ring(V(x,y,-3.256f),.172f,.014f,brass,0,true,4);
            g.Ring(V(x,y,-3.256f),.092f,.011f,brass,0,true,8);
        }
        for(int j=-1;j<2;j++)g.Box(V(j*.617f,.86f,-3.244f),V(.031f,1.75f,.025f),brass);
        g.Box(V(0,.036f,-3.26f),V(1.71f,.108f,.42f),wood);
        g.Box(V(0,1.888f,-3.138f),V(1.84f,.14f,.34f),wood);
        var yurt=g.Bake("Юрта",camp,default,true);
        var mat=yurt.GetComponent<MeshRenderer>().sharedMaterial;
        mat.SetTexture("_Earth",land.ground);mat.SetFloat("_Surface",2);
        var poses=new[]{V(7,1,7.4f),V(-8.1f,.91f,5.4f),V(-12.2f,.81f,-3.4f),V(5.1f,.9f,-6.8f),V(-3.3f,1.06f,-11.3f),V(13.1f,.74f,1.5f)};
        land.shelters=new Transform[poses.Length];
        for(int i=0;i<poses.Length;i++){
            var p=poses[i];var t=i==0?yurt:Object.Instantiate(yurt,camp);
            land.shelters[i]=t;t.name="Юрта "+(i+1);
            t.localPosition=V(p.x,0,p.z);t.localScale=Vector3.one*p.y;
            t.localRotation=Quaternion.Euler(0,Atan2(p.x,p.z)*Rad2Deg+R.Range(-16,16),0);
        }
        var hearth=new Geo();
        hearth.Rod(V(0,-.05f,0),Up(.027f),.78f,.73f,0x36211c,0,32);
        var f=new Geo();
        for(int i=0;i<17;i++){
            float a=PI*i*2/17;
            Vector3 v=V(Cos(a),0,Sin(a));
            hearth.Ball(v*.71f+Up(.054f),V(.159f,R.Range(.111f,.197f),.164f),i%2==0?0x49382e:0x735347,8);
            hearth.Rod(v*.52f+Up(.068f),v*.089f+Up(.34f),.068f,.048f,0x302020);
            f.Rod(v*.29f+Up(.045f),v*.175f+V(.117f,R.Range(.37f,.93f),0),.122f,.006f,i%2==0?0xff5d14:0xffbd3d,255);
        }
        for(int i=0;i<3;i++){
            float a=PI*2*i/3;
            hearth.Rod(V(Cos(a),0,Sin(a))*.93f,V(-.12f*Cos(a),1.79f,-.12f*Sin(a)),.03f,.024f,wood);
        }
        hearth.Rod(Up(1.17f),Up(1.67f),.014f,.014f,0x1a1111);
        hearth.Ring(Up(.95f),.248f,.018f,0x201916,0,true,22);
        hearth.Ball(Up(.84f),V(.263f,.171f,.263f),0x29211d,22);
        hearth.Ring(Up(.955f),.233f,.037f,0x36251f);
        land.fire=hearth.Bake("Очаг и котелок",camp,V(2.89f,0,4.52f));
        land.flame=f.Bake("Пламя",land.fire,default,true);
        land.flame.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        land.coals=Node("Свет",land.fire,Up(.51f)).gameObject.AddComponent<Light>();
        land.coals.color=new Color(1,.34f,.086f);land.coals.range=5;land.coals.intensity=2.6f;
        var plume=Node("Дым",land.fire).gameObject.AddComponent<ParticleSystem>();
        plume.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=plume.main;main.startLifetime=7;main.startSpeed=0;main.startSize=.32f;main.maxParticles=110;
        main.startColor=new Color(.69f,.603f,.54f,.22f);
        var emission=plume.emission;emission.rateOverTime=12;
        var shape=plume.shape;shape.enabled=false;
        var vel=plume.velocityOverLifetime;vel.enabled=true;vel.space=ParticleSystemSimulationSpace.World;
        vel.x=.48f;vel.y=1.24f;vel.z=.16f;
        var growth=plume.sizeOverLifetime;growth.enabled=true;growth.size=new ParticleSystem.MinMaxCurve(9,AnimationCurve.Linear(0,.17f,1,1));
        var noise=plume.noise;noise.enabled=true;noise.strength=.42f;noise.frequency=.54f;
        var alpha=plume.colorOverLifetime;alpha.enabled=true;
        var grad=new Gradient();
        grad.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.13f),new GradientAlphaKey(0,1)});
        alpha.color=grad;
        plume.GetComponent<ParticleSystemRenderer>().sharedMaterial=Paint("Smoke");
    }
}
