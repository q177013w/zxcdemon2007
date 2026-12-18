using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;

public sealed class Evening {
    readonly FreeRide ride;
    readonly Light sun;
    readonly Color ambient,side,soil;
    readonly LakeView lake;
    readonly Vector4[] circles=new Vector4[4];
    readonly Transform eye;
    readonly SteppeLand land;
    readonly FieldSound audio;
    readonly SteppeFx fx;
    readonly Cranes flight;
    int mode,step,slot;
    float dusk,timer;
    public Evening(FreeRide r,Transform camera){
        ride=r;eye=camera;land=r.land;sun=RenderSettings.sun;
        ambient=RenderSettings.ambientSkyColor;side=RenderSettings.ambientEquatorColor;soil=RenderSettings.ambientGroundColor;
        lake=new LakeView(r.transform,camera.GetComponent<Camera>(),land);
        audio=new FieldSound(r.transform,land);
        fx=new SteppeFx(r.transform,land);
        flight=Cranes.Create(r.transform,land);
    }
    public void Next(){
        mode=(mode+1)%4;
        if(mode==0)timer=0;
        Debug.Log("Light mode "+mode);
    }
    public void Preview(float value){dusk=value;}
    public void Tick(float dt,Vector3 rider,Vector3 direction,float speed,float phase,bool low,bool test){
        timer+=dt;
        float cycle=.5f-.5f*Cos((timer/Max(90,ride.eveningSeconds))*2*PI);
        float target=mode==0?cycle:mode==1?0:mode==2?.505f:1;
        if(!test)dusk=MoveTowards(dusk,target,dt*.35f);
        float night=SmoothStep(0,1,(dusk-.34f)/.65f);
        float wind=.57f+.26f*Sin(Time.time*.48f)+.17f*Sin(Time.time*1.173f+.21f);
        var fire=land.fire.position;
        Shader.SetGlobalVector("_RiderXZ",new Vector4(rider.x,rider.z,direction.x,direction.z));
        Shader.SetGlobalVector("_Embers",new Vector4(fire.x,fire.y,fire.z,(.21f+.41f*night)*land.coals.intensity*.4f));
        Shader.SetGlobalFloat("_Dusk",dusk);Shader.SetGlobalFloat("_Gust",wind*land.wind);
        sun.transform.rotation=Quaternion.LookRotation(V(.246f+.1f*dusk,-.245f+.15f*dusk,-.966f));
        sun.color=Color.Lerp(Color.Lerp(new Color(1,.776f,.514f),new Color(1,.456f,.267f),dusk*1.8f),new Color(.44f,.56f,1),night);
        sun.intensity=1.48f-1.11f*dusk;
        RenderSettings.ambientSkyColor=Color.Lerp(ambient,new Color(.266f,.357f,.594f),dusk);
        RenderSettings.ambientEquatorColor=Color.Lerp(side,new Color(.19f,.201f,.329f),dusk);
        RenderSettings.ambientGroundColor=Color.Lerp(soil,new Color(.065f,.084f,.166f),dusk);
        RenderSettings.fogColor=Color.Lerp(new Color(.83f,.607f,.412f),new Color(.252f,.249f,.398f),dusk);
        int beat=FloorToInt(phase/PI);
        bool hoof=beat!=step&&speed>.7f;step=beat;
        if(hoof && rider.y<.22f){
            Vector3 p=rider+direction*.52f+Vector3.Cross(Vector3.up,direction)*((beat%2==0?1:-1)*.243f);
            circles[slot]=new Vector4(p.x,p.z,Time.time,1);
            slot=(slot+1)%4;
        }
        Shader.SetGlobalVectorArray("_HoofRipples",circles);
        flight.Follow(rider,night);
        fx.Tick(dt,rider,direction,wind,night,low,hoof,speed);
        audio.Tick(dt,rider,eye,wind,night,speed,hoof,ride.worldVolume);
        lake.Render(rider,low,test&&dt>.9f);
    }
    public void Close(){
        lake.Release();fx.Release();audio.Close();
        Shader.SetGlobalFloat("_Dusk",0);Shader.SetGlobalFloat("_Gust",0);
        Shader.SetGlobalVector("_Embers",Vector4.zero);Shader.SetGlobalVector("_RiderXZ",Vector4.zero);
    }
}
