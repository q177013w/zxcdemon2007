using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;
using UnityEngine.InputSystem;
public class Spell {
    Transform bow,orb,bolt,frost,flare,flame;
    Material arcMat,orbMat;
    Vector3 fireStart,impact;
    bool icy;
    float flight;
    public bool busy=>flight>0;
    public Vector3 Target(Mount b)=>b.root.position+Vector3.up*2.15f;
    public Spell(Transform root){
        var b=new Geo();
        for(int s=-1;s<=1;s+=2){
            Vector3 last=default;
            for(int j=1;j<=16;j++){
                float f=j/16f;
                var pt=V(0,s*f*.49f,Sin(f*PI*1.25f)*.075f-.03f*f);
                b.Rod(last,pt,.015f,.014f,j%4==0?Gold:Hide,35);
                last=pt;
            }
            b.Rod(last,V(0,0,-.074f),.002f,.002f,Bone,140);
            b.Ring(last,.026f,.006f,Gold,200,true,4);
        }
        bow=b.Bake("Лук • талисман",root,default,true);arcMat=bow.GetComponent<MeshRenderer>().sharedMaterial;
        var o=new Geo();o.Ring(Vector3.zero,.032f,.004f,0xffffff,255,true,4);
        o.Ball(Vector3.zero,Vector3.one*.013f,0xffffff,8,255);
        orb=o.Bake("Метка",root,default,true);orbMat=orb.GetComponent<MeshRenderer>().sharedMaterial;
        var a=new Geo();
        a.Rod(V(0,0,-.76f),Vector3.zero,.012f,.026f,0xffffff,245);
        a.Rod(Vector3.zero,V(0,0,.19f),.065f,.002f,0xffffff,255,5);
        bolt=a.Bake("Искра",root,default,true);
        flame=Object.Instantiate(bolt,root);flame.GetComponent<MeshRenderer>().material.SetColor("_Tint",new Color(1,.29f,.055f));
        var ice=new Geo();var fire=new Geo();
        for(int i=0;i<34;i++){
            float r=i*2.4f;
            var p=V(Sin(r),0,Cos(r));
            ice.Rod(p*1.14f,p*(1.55f+Sin(i)*.45f)+Vector3.up*(2.45f+Cos(i)*1.22f),.314f,.003f,i%2==0?0x5ae1ff:0xb6f8ff,180,5);
            fire.Rod(p*.37f,p*(2+Sin(i))+Vector3.up*(Sin(i*13)*2),.148f,.024f,i%2==0?0xff691c:0xffdd85,255,6);
        }
        frost=ice.Bake("Лёд",root);flare=fire.Bake("Пламя",root);
        Reset();
    }
    public void Reset(){flight=0;foreach(var t in new[]{bow,orb,bolt,frost,flare,flame})t.gameObject.SetActive(false);}
    public bool Play(Seat seat,Mount beast,Overlay hud,bool ice,float dt,Sound sound){
        Vector3 target=Target(beast);
        var cam=seat.eye.GetComponent<Camera>();
        bool show=!seat.vr||seat.holding;
        var grip=seat.vr?seat.left:seat.eye.TransformPoint(V(-.223f,-.163f,.498f));
        bow.gameObject.SetActive(show);
        orb.gameObject.SetActive(show);
        var tint=ice?new Color(.14f,.83f,1):new Color(1,.77f,.33f);
        arcMat.SetFloat("_Glow",seat.draw*.6f);
        orbMat.SetColor("_Tint",tint);
        bow.SetPositionAndRotation(grip,seat.eye.rotation*Quaternion.Euler(0,0,-16));
        orb.position=grip+seat.eye.right*.042f+seat.eye.forward*.045f;orb.localScale=Vector3.one*(1+seat.draw);
        Vector3 aim=seat.eye.forward;
        if(!seat.vr){
            var mouse=Mouse.current;
            if(!Seat.Flag("-test")&&mouse!=null&&(mouse.leftButton.isPressed||mouse.leftButton.wasReleasedThisFrame)){
                var ray=cam.ScreenPointToRay(mouse.position.ReadValue());aim=ray.direction;
            }
            var p=cam.WorldToViewportPoint(seat.eye.position+aim*2);
            hud.Aim(true,ice,seat.draw,new Vector2((p.x-.5f)*cam.aspect,(p.y-.5f))*1101);
        } else if(show){
            var pos=seat.eye.InverseTransformPoint(seat.left);
            aim=seat.eye.TransformDirection(V(pos.x+.16f,pos.y+.13f,Max(.29f,pos.z))).normalized;
            orb.position=seat.eye.position+aim*1.12f;
        }
        if(!busy&&seat.firing){
            fireStart=seat.basis.InverseTransformPoint(grip);
            var toward=target-seat.eye.position;
            bool lockOn=Vector3.Angle(aim,toward)<(seat.vr?15:12);
            impact=lockOn?Vector3.zero:seat.basis.InverseTransformPoint(seat.eye.position+aim*24);
            flight=.37f;icy=ice;sound.Cue(1);
            bolt.GetComponent<MeshRenderer>().sharedMaterial.SetColor("_Tint",tint);
            bolt.gameObject.SetActive(true);
        }
        if(!busy)return false;
        flight=Max(0,flight-dt);
        Vector3 from=seat.basis.TransformPoint(fireStart);
        Vector3 dest=impact==Vector3.zero?target:seat.basis.TransformPoint(impact);
        bolt.position=Vector3.Lerp(from,dest,1-flight/.37f);
        bolt.forward=(dest-from).normalized;
        if(busy)return false;
        bolt.gameObject.SetActive(false);
        if(impact!=Vector3.zero||icy!=ice)return false;
        bow.gameObject.SetActive(false);orb.gameObject.SetActive(false);
        sound.Cue(2);return true;
    }
    public void Finale(Mount beast,Mount aylana,float t){
        var dest=Target(beast);
        frost.gameObject.SetActive(t<2.69f);
        frost.position=beast.root.position;
        frost.localScale=Vector3.one*Min(1,.05f+3*t)*Clamp01((2.69f-t)*2);
        flame.gameObject.SetActive(t>=1.32f&&t<2.12f);
        var from=aylana.arm.position;
        flame.position=Vector3.Lerp(from,dest,Clamp01((t-1.32f)/.8f));
        flame.forward=(dest-from).normalized;
        flare.gameObject.SetActive(t>=2.12f&&t<3.51f);flare.position=dest;
        flare.localScale=Vector3.one*Max(.01f,Sin(Clamp01((t-2.12f)/1.39f)*PI)*1.63f);
        beast.root.localScale=Vector3.one*1.53f*Clamp01((3.17f-t)/.91f);
    }
}

