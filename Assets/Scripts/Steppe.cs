using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;

[System.Serializable] public class Steppe {
    public Transform field, shop, tea, camp, skyLight, lantern;
    public static float Trail(float z)=>4.5f*Sin(z*(PI/54));
    public static float H(float x,float z){
        float t=Clamp01((Abs(x)-9)/38); z=54*Sin(z*PI/54);
        return (Sin(.114f*x+z*.063f)+Sin(x*.034f-z*.035f)+1.4f*Mathf.PerlinNoise(x*.047f+21,z*.041f+11))*t*2.7f;
    }
    public Steppe(Transform root){
        R.InitState(143);
        field=Node("Степь",root);
        shop=Node("Магазин",root);
        var sky=new Material(Resources.Load<Shader>("Horizon"));
        sky.mainTexture=Resources.Load<Texture2D>("Sunset");
        RenderSettings.skybox=sky;
        skyLight=Node("Закат",field);
        skyLight.rotation=Quaternion.Euler(19,148,0);
        var sun=skyLight.gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=1.48f;sun.color=new Color(1,.74f,.48f);
        sun.shadows=LightShadows.Soft;sun.shadowStrength=.87f;sun.shadowBias=.04f;
        QualitySettings.shadowDistance=48;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.69f,.70f,.84f);
        RenderSettings.ambientEquatorColor=new Color(.64f,.51f,.46f);
        RenderSettings.ambientGroundColor=new Color(.34f,.23f,.22f);
        RenderSettings.fogMode=FogMode.ExponentialSquared;
        RenderSettings.fogColor=new Color(.88f,.616f,.44f);
        RenderSettings.fogDensity=.010f;
        Terrain();Camp();Shop();
    }
    void Terrain(){
        var ground=new Geo();
        int w=241;
        for(int j=0;j<=490;j++){
            float z=j-135;
            for(int i=0;i<w;i++){
                float x=i-120;
                float r=PerlinNoise(x*.18f+39,Sin(z*PI/54)*4+30);
                var color=Color.Lerp(C(0x59462b),C(0xbc8b4a),r);
                color=Color.Lerp(color,C(0xb68b60),Clamp01(2.4f-Abs(x-Trail(z))+r-.5f));
                Color32 cc=color;cc.a=0;
                ground.Point(V(x,H(x,z),z),V(H(x-.5f,z)-H(x+.5f,z),1,H(x,z-.5f)-H(x,z+.5f)).normalized,cc);
                if(i==0||j==0)continue;
                int k=j*w+i;ground.Face(k-w-1,k-1,k);ground.Face(k-w-1,k,k-w);
            }
        }
        ground.Bake("Охристая земля",field);
        for(int j=-2;j<5;j++){
            var g=new Geo();
            for(int i=0;i<7200;i++){
                float x=R.Range(-1f,1f);x=x*(11+Abs(x)*25);
                float z=R.Range(0f,18f)+18*j;
                float dist=Abs(x-Trail(z));
                float h=R.Range(.08f,.48f)*(.3f+PerlinNoise(x*.32f+32,z*.3f+61));
                if(dist<1.6f+R.value*.6f)h*=.13f;
                
                int tip=R.value>.27f?0xe0aa54:0xf9d889;
                int baseCol=R.value>.54f?0x63401b:0x796126;
                Vector3 p=V(x,H(x,z)-.028f,z);
                for(int l=0;l<3;l++){
                    int k=g.Count;
                    var a=V(R.Range(-.09f,.09f),0,R.Range(-.07f,.07f));
                    g.Point(p-a,Vector3.up,C(baseCol));g.Point(p+a,Vector3.up,C(baseCol));
                    g.Point(p+V(R.Range(-.11f,.19f),h*R.Range(.65f,1.3f),R.Range(-.11f,.11f)),Vector3.up,C(tip),h);
                    g.Face(k,k+1,k+2);
                }
            }
            var tuft=g.Bake("Ковыль",field,default,true).GetComponent<MeshRenderer>();
            tuft.sharedMaterial.SetFloat("_Wind",.19f);tuft.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; if(j>=-1)for(int m=1;m<=2;m++)Object.Instantiate(tuft.transform,field).localPosition=Vector3.forward*108*m;
        }
        var rocks=new Geo();
        for(int i=0;i<570;i++){
            float z=R.Range(-18f,90f),x=R.Range(-49f,49f);
            if(Abs(x)<8)continue;
            rocks.Ball(V(x,H(x,z),z),V(.9f,.62f,.78f)*R.Range(.2f,1.4f),0x76604d,7);
        }
        var boulders=rocks.Bake("Камни",field);for(int m=1;m<=2;m++)Object.Instantiate(boulders,field).localPosition=Vector3.forward*108*m;
    }
    void Camp(){
        camp=Node("Ставка хана",field);
        var g=new Geo();
        g.Rod(V(0,0,0),V(0,1.8f,0),3,3,0xe9dabc,0,40);
        g.Rod(V(0,1.8f,0),V(0,3,0),3.12f,.58f,Bone,0,40);
        for(int i=0;i<40;i++){
            float t=PI*i/20;var u=V(Sin(t),0,Cos(t));
            g.Rod(u*3.13f+Vector3.up*1.8f,u*.58f+Vector3.up*3,.017f,.012f,Hide);
            if(i%2==0)g.Rod(u*3.01f,u*3.01f+Vector3.up*1.8f,.025f,.022f,Hide);
        }
        foreach(float h in new[]{.1f,1.55f,1.76f})
            g.Rod(V(0,h,0),V(0,h+.1f,0),3.045f,3.045f,Red,0,40);
        g.Rod(V(0,3,0),V(0,3.24f,0),.63f,.59f,Red);
        g.Box(V(0,.88f,-3.02f),V(1.38f,1.76f,.13f),0x66371c);
        g.Box(V(0,.79f,-3.10f),V(1.13f,1.58f,.05f),Teal);
        for(int i=0;i<2;i++)for(int k=0;k<3;k++){
            float x=i*.52f-.26f,y=.28f+.47f*k;
            g.Ring(V(x,y,-3.15f),.208f,.022f,Gold,0,true,4);
        }
        var yurt=g.Bake("Юрта",camp,V(-6.9f,0,7));
        yurt.localRotation=Quaternion.Euler(0,-29,0);
        foreach(var p in new[]{V(7,0,9),V(8,0,-2),V(-7,0,-4),V(-8,0,16),V(8,0,18),V(0,0,-11)}){
            var t=Object.Instantiate(yurt,camp);t.localPosition=p;t.localRotation=Quaternion.Euler(0,p.x*5,0);
        }
        var flags=new Geo();
        foreach(int s in new[]{-1,1}){
            for(int j=0;j<14;j++){
                float z=j==0?4:18*j;
                float x=Trail(z)+s*(j==0?3.5f:3.1f);
                var p=V(x,0,z);
                flags.Rod(p,p+Vector3.up*3.9f,.051f,.031f,Hide);
                flags.Ball(p+Vector3.up*3.94f,Vector3.one*.081f,Gold,10,120);
                flags.Box(p+V(s*.28f,2.93f,0),V(.56f,1.55f,.025f),s<0?Red:Teal);
                flags.Ring(p+V(s*.28f,3.12f,-.027f),.21f,.028f,Gold,80,true,4);
                for(int l=0;l<6;l++)flags.Box(p+V(s*(.055f+l*.09f),2.05f,0),V(.055f,.3f+.08f*Sin(l),.02f),Gold);
            }
        }
        flags.Bake("Знамёна",field);
        var fire=new Geo();
        for(int i=0;i<13;i++){
            float a=PI*i*2/13;
            fire.Ball(V(Cos(a),0,Sin(a))*.62f,V(.18f,.18f,.18f),0x544035,8);
            fire.Rod(V(Cos(a),0,Sin(a))*.34f,V(0,R.Range(.28f,.8f),0),.17f,.008f,i%2==0?0xff5d14:0xffbd3d,255);
        }
        lantern=fire.Bake("Костёр",camp,V(2.3f,0,4.7f));
        var campLight=Node("Огонь",lantern,Vector3.up*.71f).gameObject.AddComponent<Light>();
        campLight.color=new Color(1,.37f,.09f);campLight.range=5;campLight.intensity=3;
    }
    void Shop(){
        var g=new Geo();
        g.Box(V(0,-.05f,0),V(9,.1f,10),0x72787a);
        g.Box(V(0,3.5f,0),V(9,.1f,10),0xe2dfd8);
        for(int i=-3;i<=3;i++)g.Box(V(i,3.41f,0),V(.25f,.015f,9),0xf3ffff,244);
        int[] cols={0x1e514e,0x972d26,0xd78b28,0x29547c,0xeee1bc};
        for(int side=0;side<2;side++){
            float z=side==0?.66f:-1.85f;
            g.Box(V(0,1.22f,z+.31f),V(9,2.44f,.13f),0x353639);
            for(int k=0;k<6;k++){
                float y=.26f+.38f*k;
                g.Box(V(0,y,z),V(9,.043f,.61f),0xcacac5);
                g.Box(V(0,y,z-.31f),V(9,.048f,.025f),Teal);
                for(int j=-24;j<=24;j++){
                    var p=V(j*.181f,y+.161f,z-.118f);
                    if(j==0&&k==3&&side==0){tea=Tea(shop,p);continue;}
                    int col=cols[(Abs(j)/3+k)%5];
                    g.Box(p,V(.16f,.274f,.18f),col);
                    g.Box(p+V(0,.03f,-.092f),V(.123f,.092f,.006f),Bone);
                    g.Ring(p+V(0,.03f,-.099f),.037f,.009f,Red,0,true,4);
                    g.Box(p+V(0,-.16f,-.212f),V(.1f,.033f,.006f),Bone);
                }
            }
        }
        g.Bake("Полки",shop);
        var l=Node("Свет",shop,V(0,2.8f,-.38f)).gameObject.AddComponent<Light>();l.intensity=2;l.range=7;
    }
    Transform Tea(Transform r,Vector3 p){
        var g=new Geo();
        g.Box(Vector3.zero,V(.17f,.274f,.18f),0x143c42);
        foreach(float y in new[]{-.12f,-.10f,.12f,.10f})g.Box(V(0,y,-.092f),V(.17f,.006f,.005f),Gold,128);
        g.Ring(V(0,0,-.096f),.064f,.006f,Gold,160,true,4);
        g.Ring(V(0,0,-.096f),.032f,.005f,Gold,160,true);
        return g.Bake("Чай",r,p+V(0,0,-.128f));
    }
}




