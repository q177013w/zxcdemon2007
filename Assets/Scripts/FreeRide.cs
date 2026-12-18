using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Management;
using static UnityEngine.Mathf;
using static Geo;
using static Seat;

public sealed class FreeRide:MonoBehaviour {
    public SteppeLand land;
    public SteppeRig horse;
    public Camera preview;
    [Header("Поездка")]
    [Range(4,14)] public float topSpeed=10;
    [Range(2,10)] public float cruiseSpeed=7.6f;
    [Range(1.95f,2.85f)] public float eyeHeight=2.52f;
    [Range(15,80)] public float turnRate=41;
    [Header("2-DOF")]
    [Range(0,1.3f)] public float pitchGain=1,rollGain=1;
    [Range(.6f,1.3f)] public float cadence=1;
    [Header("Звук")]
    [Range(0,1)] public float gallopVolume=.78f,songVolume=.31f;
    [Header("Степь • свет и окружение")]
    [Range(90,2400)] public float eveningSeconds=720;
    [Range(0,1)] public float worldVolume=.64f;
    Evening evening;
    Seat seat;
    Sound sound;
    Overlay hud;
    XRManagerSettings xr;
    bool test,ready,vrError,cruise;
    Vector3 pos;
    float heading,speed,turn,az,el,seatY,travel;
    IEnumerator Start(){
        test=Flag("-test");
        if(test)Application.runInBackground=true;
        QualitySettings.shadowDistance=74;
        Application.targetFrameRate=90;
        QualitySettings.antiAliasing=4;

        seat=new Seat(transform);
        preview.gameObject.SetActive(false);
        bool requestVR=Flag("-vr");
#if UNITY_EDITOR
        if(UnityEditor.SessionState.GetBool("Mongol.Stand",false)){
            UnityEditor.SessionState.EraseBool("Mongol.Stand");
            requestVR=true;
            if(!FindFirstObjectByType<MOZA.MozaWheelManager>())Node("MOZA",null).gameObject.AddComponent<MOZA.MozaWheelManager>();
        }
#endif
        if(requestVR&&!test){
            xr=XRGeneralSettings.Instance?.Manager;
            if(xr!=null){
                yield return xr.InitializeLoader();
                if(xr.activeLoader){xr.StartSubsystems();seat.vr=true;}
            }
            vrError=!seat.vr;
        }
        evening=new Evening(this,seat.eye);
        sound=new Sound(seat.eye);
        sound.BeginSong(0);
        hud=new Overlay(seat);
        Home();ready=true;
        if(seat.vr||Flag("-light"))SetDetail(true);
        if(test)yield return Check();
    }
    void Halt(){
        seat?.Stop();speed=turn=0;cruise=false;
    }
    void Home(){
        Halt();pos=land.Here(0,0);seatY=pos.y;
        heading=az=el=travel=0;
        seat.phase=0;Pose(1);
    }
    void Update(){
        if(!ready||test)return;
        if(Down(Key.Escape)){Halt();Application.Quit();return;}
        seat.Read(false);
        float dt=Min(.05f,Time.deltaTime);
        if(Down(Key.R)){Home();sound.Mix(0,cadence,true,gallopVolume,songVolume,1);return;}
        if(!seat.headValid||!Application.isFocused||Down(Key.F9)){
            Halt();sound.Mix(0,cadence,true,gallopVolume,songVolume,1);
            hud.Status(seat,0,"");return;
        }
        if(Down(Key.T))evening.Next();
        if(Down(Key.F6))SetDetail(land.grasses[2].gameObject.activeSelf);
        if(Down(Key.P))cruise=!cruise;
        if(seat.brake>.03f)cruise=false;
        if(!seat.vr){
            var mouse=Mouse.current;
            if(mouse!=null&&mouse.rightButton.isPressed){
                var delta=mouse.delta.ReadValue();
                az=Clamp(az+delta.x*.138f,-175,175);
                el=Clamp(el-delta.y*.138f,-53,63);
            }else{
                az=MoveTowards(az,0,dt*138);el=MoveTowards(el,0,dt*85);
            }
        }
        Ride(dt,Max(seat.gas*topSpeed,cruise?cruiseSpeed:0),seat.brake,seat.steer);
        Pose(dt);
        hud.Status(seat,speed,vrError?"OpenXR недоступен. Режим ПК.":"");
    }
    void SetDetail(bool light){
        QualitySettings.antiAliasing=light?2:4;
        QualitySettings.shadowDistance=light?37:74;
        land.grasses[2].gameObject.SetActive(!light);
    }
    void Ride(float dt,float target,float brake,float steer){
        turn=Lerp(turn,steer,1-Exp(-6.5f*dt));
        heading=Repeat(heading+turn*turnRate*dt*Lerp(1.28f,.73f,speed/topSpeed),360f);
        float want=MoveTowards(speed,brake>.03f?0:target,(brake>.03f?3+brake*6:target>speed?3.7f:2.6f)*dt);
        var step=V(Sin(heading*Deg2Rad),0,Cos(heading*Deg2Rad))*want*dt;
        Vector3 q=land.Move(pos,step);
        float meters=Vector2.Distance(new Vector2(q.x,q.z),new Vector2(pos.x,pos.z));
        float actual=Min(want,meters/Max(.0001f,dt));
        float accel=Clamp((actual-speed)/Max(.001f,dt),-6,5);
        speed=actual;travel+=meters;pos=q;
        seat.cadence=cadence;seat.rollGain=rollGain;seat.pitchGain=pitchGain;
        seat.Motion(dt,speed,accel,turn);
        sound.Mix(speed,cadence,true,gallopVolume,songVolume,dt);
    }
    void Pose(float dt){
        land.Follow(pos);
        Quaternion yaw=Quaternion.Euler(0,heading,0);
        Vector3 d=yaw*Vector3.forward*1.52f;
        float grade=(land.Height(pos.x+d.x,pos.z+d.z)-land.Height(pos.x-d.x,pos.z-d.z))/3.04f;
        horse.transform.SetPositionAndRotation(pos,yaw*Quaternion.Euler(-Atan(grade)*Rad2Deg,0,-turn*3*speed/topSpeed));
        horse.Pose(seat.phase,Clamp01(speed/8),0,0);
        seatY=Lerp(seatY,pos.y,1-Exp(-18*dt));
        float bob=seat.vr?0:.026f*Sin(seat.phase)*Clamp01(speed/8);
        seat.basis.SetPositionAndRotation(V(pos.x,seatY+eyeHeight+bob,pos.z),yaw);
        if(!seat.vr)seat.eye.localRotation=Quaternion.Euler(el+5,az,0);
        evening.Tick(dt,pos,yaw*Vector3.forward,speed,seat.phase,!land.grasses[2].gameObject.activeSelf,test);
    }
    void OnApplicationFocus(bool focus){if(!focus&&!test)Halt();}
    void OnApplicationPause(bool paused){if(paused&&!test)Halt();}
    void OnDestroy(){
        seat?.Stop();
        evening?.Close();
        if(xr!=null&&xr.activeLoader){xr.StopSubsystems();xr.DeinitializeLoader();}
    }
    // A desktop-only deterministic smoke test. Never arms the motion platform.
    IEnumerator Check(){
        yield return null;
        yield return null;
        var cam=seat.eye.GetComponent<Camera>();
        void Snap(string name,float x,float z,float yaw,float tilt){
            pos=land.Here(x,z);seatY=pos.y;heading=yaw;el=tilt-5;
            Pose(1);
            string path=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../"+name+".png"));
            Capture(cam,path,1792,1008);
        }
        Snap("SteppeCamp",0,0,0,5);
        for(int i=0;i<120;i++)Ride(1f/60,8,0,0);
        yield return null;
        sound.Status();
        for(int i=0;i<8200;i++){Ride(.05f,8,0,0);if(i%25==0)land.groves.Follow(pos);}
        Debug.Log($"Route {pos} distance={travel:F1} speed={speed:F2} live={seat.live}");
        bool ok=travel>3200&&pos.z>3200&&!seat.live;
        for(int i=0;i<100;i++)Ride(.02f,8,0,1);
        ok&=heading>20&&pos.x>1;
        for(int i=0;i<60;i++)Ride(.02f,0,1,0);
        ok&=speed<.1f;
        Home();
        pos=land.Here(-9,120);heading=270;
        for(int i=0;i<100;i++)Ride(.05f,8,0,0);
        ok&=pos.y>=-.121f&&pos.x> -34;
        Home();
        Snap("SteppeHill",0,61,-22,7);
        Snap("SteppeWater",-37,241,-28,5);
        Snap("SteppeGold",27,355,-22,5);
        Snap("SteppeMeadow",24,72,48,8);
        Snap("SteppeValley",-8,90,-18,6);
        Snap("SteppeRange",0,1460,25,5);
        Snap("SteppeElms",18,50,26,-6);
        Snap("SteppeClouds",22,109,-79,-18);
        Snap("SteppeMane",0,0,0,26);
        evening.Preview(.505f);
        Snap("Rose",0,61,-22,4);
        Snap("Shallows",-14,120,-26,13);
        evening.Preview(1);
        Snap("Moon",-16,131,19,-7);
        Snap("NightCamp",0,0,15,7);
        SetDetail(true);
        Snap("LightVR",0,61,-22,5);
        SetDetail(false);evening.Preview(0);
        Home();ok&=pos.z==0&&!seat.live;
        for(int i=0;i<120;i++)Ride(1f/60,8,0,0);
        for(int i=0;i<80;i++){
            Ride(1f/60,8,0,0);Pose(1f/60);yield return null;
        }
        sound.Status();
        Debug.Log($"Input {pos} pitch={seat.pitch:F2} roll={seat.roll:F2}");
        Debug.Log(ok?"STEPPE PASS":"STEPPE FAILED");
        Application.Quit(ok?0:1);
    }
    public static void Capture(Camera camera,string path,int width,int height){
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;
        camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,width,height),0,0);
        System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
        camera.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
        if(Application.isPlaying)Destroy(tex);else DestroyImmediate(tex);
    }
}
