using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using UnityEngine.XR.Hands;
using System.Collections.Generic;
using MOZA;
using static UnityEngine.Mathf;
using static Geo;
using Key=UnityEngine.InputSystem.Key;
using Hand=UnityEngine.XR.Hands.XRHand;
using Joint=UnityEngine.XR.Hands.XRHandJointID;

public class Seat {
    public static bool Down(Key key)=>Keyboard.current!=null&&Keyboard.current[key].wasPressedThisFrame;
    public static bool Held(Key key)=>Keyboard.current!=null&&Keyboard.current[key].isPressed;
    public static bool Flag(string s)=>System.Array.IndexOf(System.Environment.GetCommandLineArgs(),s)>=0;
    public readonly Transform basis,origin,eye;
    public bool vr,calibrated,tracked,holding,drawing,firing,available,diagnose,headValid=true;
    public Vector3 left,right;
    public float draw,steer,gas,brake,phase,pitch,roll;
    public float pitchGain=1,rollGain=1,cadence=1;
    public bool live=>sender.IsSending;
    readonly _4DOF.MotionTelemetrySender sender=new();
    readonly List<XRHandSubsystem> subs=new();
    XRHandSubsystem hands;
    bool latch;
    float lastPoll=-1;
    public Transform[] fingers=new Transform[52];
    readonly Transform[] bones=new Transform[52];
    public bool leftSeen,rightSeen;
    public Seat(Transform root){
        basis=Node("Седло",root);
        origin=Node("OpenXR • центр",basis);
        eye=Node("Взгляд",origin);
        eye.tag="MainCamera";
        var cam=eye.gameObject.AddComponent<Camera>();
        cam.nearClipPlane=.035f;cam.farClipPlane=4400;cam.fieldOfView=63;
        eye.gameObject.AddComponent<AudioListener>();
        var joint=new Geo();
        joint.Ball(Vector3.zero,Vector3.one*.009f,0xf6d9a8,8,90);
        var link=new Geo();
        link.Rod(Vector3.zero,Vector3.forward,.009f,.007f,0x985e3a,40,7);
        for(int i=0;i<fingers.Length;i++){
            fingers[i]=i==0?joint.Bake("Сустав",origin):Object.Instantiate(fingers[0],origin);
            fingers[i].gameObject.SetActive(false);
            bones[i]=i==0?link.Bake("Палец",origin):Object.Instantiate(bones[0],origin);
            bones[i].gameObject.SetActive(false);
        }
    }
    public void ReadHead(){
        if(!vr)return;
        var dev=InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
        headValid=dev.TryGetFeatureValue(UnityEngine.XR.CommonUsages.centerEyePosition,out var pos);
        if(!dev.TryGetFeatureValue(UnityEngine.XR.CommonUsages.centerEyeRotation,out var rot))headValid=false;
        if(dev.TryGetFeatureValue(UnityEngine.XR.CommonUsages.isTracked,out bool ok)&&!ok)headValid=false;
        if(!headValid)return;
        if(!calibrated||Down(Key.C)){
            origin.localRotation=Quaternion.Euler(0,-rot.eulerAngles.y,0);
            origin.localPosition=-(origin.localRotation*pos);
            calibrated=true;
        }
        eye.SetLocalPositionAndRotation(pos,rot);
    }
    bool ReadHand(Hand h,int start,out Vector3 pin,out float gap){
        pin=default;gap=10;
        bool a=false,b=false;Vector3 tip=default,thumb=default;
        for(int i=0;i<26;i++){
            var item=fingers[start+i];
            var id=UnityEngine.XR.Hands.XRHandJointIDUtility.FromIndex(i);
            bool seen=h.GetJoint(id).TryGetPose(out var pose)&&h.isTracked;
            item.gameObject.SetActive(seen);
            if(!seen)continue;
            item.localPosition=pose.position;
            if(id==Joint.ThumbTip){a=true;thumb=item.position;}
            if(id==Joint.IndexTip){b=true;tip=item.position;}
        }
        for(int i=1;i<26;i++){
            int j=i==1||i==2||i==6||i==11||i==16||i==21?0:i-1;
            var u=fingers[start+j];var v=fingers[start+i];var bone=bones[start+i];
            var d=v.position-u.position;
            bool visible=u.gameObject.activeSelf&&v.gameObject.activeSelf&&d.sqrMagnitude>.000001f;
            bone.gameObject.SetActive(visible);
            if(!visible)continue;
            bone.SetPositionAndRotation(u.position,Quaternion.LookRotation(d));
            float w=i==1?3.2f:j==0?1.52f:1;
            bone.localScale=V(w,w,d.magnitude);
        }
        if(!a||!b)return false;
        pin=(tip+thumb)*.5f;gap=(tip-thumb).magnitude;
        return true;
    }
    public void Read(bool battle,bool testing=false,bool testButton=false){
        firing=false;
        ReadHead();
        if(Down(Key.F3))diagnose=!diagnose;
        if(!testing&&Down(Key.M)&&!Object.FindFirstObjectByType<MozaWheelManager>())Node("MOZA",null).gameObject.AddComponent<MozaWheelManager>();
        available=MozaWheelInput.IsConnected;
        steer=available?Clamp(MozaWheelInput.Steering*2.35f,-1,1):0;
        gas=available?Clamp01(MozaWheelInput.Throttle):0;
        brake=available?Clamp01(MozaWheelInput.Brake):0;
        if(Held(Key.W)||Held(Key.UpArrow))gas=1;
        if(Held(Key.S)||Held(Key.DownArrow))brake=1;
        if(Held(Key.A)||Held(Key.LeftArrow))steer=-1;
        if(Held(Key.D)||Held(Key.RightArrow))steer=1;
        if(Abs(steer)<.065f)steer=0;
        if(!vr){
            tracked=holding=true;
            bool button=testing?testButton:Held(Key.Space)||(Mouse.current?.leftButton.isPressed??false);
            firing=battle&&drawing&&!button&&draw>.2f;
            drawing=battle&&button;
            draw=drawing?MoveTowards(draw,1,Time.deltaTime*2):0;
            return;
        }
        if((hands==null||!hands.running)&&Time.unscaledTime>lastPoll+.5f){
            lastPoll=Time.unscaledTime;SubsystemManager.GetSubsystems(subs);hands=subs.Find(h=>h.running);
        }
        float l=0,r=0;
        tracked=headValid&&hands!=null&&hands.running;
        if(tracked){
            leftSeen=ReadHand(hands.leftHand,0,out left,out l);
            rightSeen=ReadHand(hands.rightHand,26,out right,out r);
            tracked=leftSeen&&rightSeen;
        }else{
            leftSeen=rightSeen=false;
            foreach(var f in fingers)f.gameObject.SetActive(false);
            foreach(var f in bones)f.gameObject.SetActive(false);
        }
        if(!battle||!tracked){holding=drawing=latch=false;draw=0;return;}
        holding=l<(holding?.048f:.027f);
        if(!holding){drawing=latch=false;draw=0;return;}
        if(r>.044f)latch=true;
        if(!drawing&&latch&&r<.027f){drawing=true;latch=false;}
        if(drawing&&r>.044f){
            firing=draw>.18f;drawing=false;
        }
        draw=drawing?Clamp01((Vector3.Distance(left,right)-.09f)/.35f):0;
    }
    public void Motion(float dt,float speed,float accel,float curve){
        float f=Clamp01(speed/8);
        phase+=dt*(5+8*f)*Clamp01(speed*2)*cadence;
        // Asymmetric beats carry the stride while yaw and linear channels stay zero.
        float gait=Sin(phase)+.28f*Sin(2*phase-.65f);
        float px=f*1.48f*gait-.18f*accel;
        float rz=f*(.93f*Sin(phase*.5f+.3f)-2.15f*curve);
        pitch=MoveTowards(pitch,Clamp(px*pitchGain,-3,3),dt*18);
        roll=MoveTowards(roll,Clamp(rz*rollGain,-3,3),dt*14);
        if(Down(Key.F8)&&Application.isFocused&&!Flag("-test")&&headValid){
            if(live)Stop();else {sender.Data.Reset();sender.Start();}
        }
        if(Down(Key.F9)||!headValid||!Application.isFocused)Stop();
        if(live){sender.Data.Set(pitch,roll,0,0,0,0);sender.Heartbeat();}
    }
    public void Stop(){sender.Data.Reset();sender.Stop();pitch=roll=0;}
}

