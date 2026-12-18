using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;

// Bones are driven in the animal's local space. The rider inherits the spine but not the VR camera.
public sealed class SteppeRig:MonoBehaviour {
    public Transform[] joints;
    public int variant;
    public LineRenderer[] reins;
    public KhanRider khan;
    public Transform effectPoint;
    public bool imported;
    public Transform Hand=>effectPoint?effectPoint:joints[24];
    static readonly float[] gallop={.344f,.493f,.008f,.151f};
    static readonly float[] walk={.256f,.756f,0,.5f};
    public void Reins(){
        if(reins==null||reins.Length!=2)return;
        for(int i=0;i<2;i++){
            int side=i==0?1:-1;
            var a=joints[2].TransformPoint(V(.128f*side,-.269f,.373f));
            var h=variant==0?transform.TransformPoint(V(.204f*side,1.853f,.239f)):joints[24+i*2].TransformPoint(V(-.118f*side,.066f,.269f));
            if(khan)h=khan.Grip(i);
            for(int j=0;j<13;j++){
                float f=j/12f;
                var bend=transform.TransformVector(V(side*.173f,-.243f,.028f))*Sin(f*PI);
                reins[i].SetPosition(j,Vector3.Lerp(a,h,f)+bend);
            }
        }
    }
    public void Pose(float phase,float drive,float gesture,float lookAt,float lean=0){
        if(joints==null||joints.Length!=29)return;
        var b=joints;
        float id=variant*3.747f;
        float t=Time.time+id;
        float s=Clamp01(drive);
        float trot=SmoothStep(0,1,(s-.25f)/.58f);
        float wave=Sin(phase-.73f);
        float idle=Sin(.98f*t);
        float bounce=Lerp(.022f*Sin(2*phase),.068f*wave+.013f*Cos(2*phase),trot)*s;
        b[0].localPosition=V(.019f*s*Sin(phase),1.235f+bounce+.0055f*idle,-.032f*s*Cos(phase));
        b[0].localRotation=Quaternion.Euler(-3.55f*Cos(phase)*s,0,1.68f*Sin(phase+.71f)*s);
        b[1].localRotation=Quaternion.Euler((4.3f+4.4f*Sin(phase+.42f))*s+idle*1.6f,2.4f*Sin(.77f*t),0);
        b[2].localRotation=Quaternion.Euler(1.37f*Cos(t*1.43f)-s*5.35f*Sin(phase+.88f),Sin(.58f*t)*3.1f,0);
        b[3].localRotation=Quaternion.Euler(5+32*s+7*s*Sin(phase-.83f),8*Sin(t*2.7f),9*Sin(t*1.8f)*(.7f+.35f*s));
        if(variant!=7)for(int leg=0;leg<4;leg++)Leg(leg,phase,s,trot);
        float ride=variant==7?0:s;
        b[20].localPosition=V(0,.44f+ride*(.035f+.032f*Sin(phase-1.42f)),-.051f);
        b[21].localRotation=Quaternion.Euler(ride*(11+4.3f*Cos(phase-.52f))+.89f*idle,lookAt*.28f,-2*ride*Sin(phase)-lean*.39f);
        b[22].localRotation=Quaternion.Euler(-ride*(8+3.1f*Sin(phase+.43f))+1.59f*Sin(t*1.74f),lookAt+2.6f*Sin(t*1.078f),1.1f*idle);
        b[27].localRotation=Quaternion.Euler(ride*(16+5*Sin(phase-1)),2*Sin(t),-.6f*lean);
        b[28].localRotation=Quaternion.Euler((10+8*Sin(phase-2))*ride,0,ride*7*Sin(phase+.62f));
        for(int i=0;i<2;i++){
            float r=2*Sin(t*1.63f+i)+ride*(6.3f*Sin(phase-.62f+i*.29f)-8);
            b[23+i*2].localRotation=Quaternion.Euler(r,0,0);
            b[24+i*2].localRotation=Quaternion.Euler(-r*.69f,0,0);
        }
        if(variant==1){
            b[23].localRotation=Quaternion.Euler(-42*gesture,gesture*21,gesture*18);
            b[24].localRotation=Quaternion.Euler(-26*gesture,0,0);
        }
        if(variant==2&&gesture>0){
            b[23].localRotation=Quaternion.Euler(-31*gesture,-17*gesture,-8*gesture);
            b[24].localRotation=Quaternion.Euler(-33*gesture,-22*gesture,0);
        }
        if(variant==2&&gesture<0)b[25].localRotation=Quaternion.Euler(31*gesture,0,0);
        if(variant==7)b[24].localRotation=Quaternion.Euler(12*Sin(19*t),-12,9*Cos(19*t));
        if(imported){
            if(variant==1){
                b[21].localRotation*=Quaternion.Euler(-2*gesture,-5*gesture,0);
                b[22].localRotation*=Quaternion.Euler(7*gesture,0,0);
                b[27].localRotation=Quaternion.Euler(0,6*Sin(3*t),3*Sin(4*t));
            }
            if(variant==2){
                b[23].localRotation=Quaternion.Euler(riderAngle(phase,ride)-35*Max(gesture,0),-35*Max(gesture,0),-27*Max(gesture,0));
                b[25].localRotation=Quaternion.Euler(riderAngle(phase,ride)+52*Min(gesture,0),-14*Min(gesture,0),0);
            }
            return;
        }
        if(khan)khan.Speak(gesture);
        Reins();
    }
    float riderAngle(float phase,float drive)=>drive*(4*Sin(phase-.6f)-6);
    void Leg(int index,float phase,float s,float gallopMix){
        var b=joints;int j=4+4*index;bool fore=index<2;
        float stamp=Lerp(walk[index],gallop[index],gallopMix);
        float f=Repeat(phase/(2*PI)-stamp,1);
        float contact=Lerp(.565f,.239f,gallopMix);
        float swing=Clamp01((f-contact)/(1-contact));
        float off=Sin(PI*swing);
        float r=f<contact?1-2*f/contact:-Cos(PI*swing);
        float length=Lerp(.284f,.446f,gallopMix)*Min(s*2,1);
        float lift=off*off*s*(imported?(fore?.408f:.294f):(fore?.468f:.364f));
        float reach=s*(fore?-.116f:.093f)*Sin(2*PI*swing)*off;
        float x=(fore?.216f:.204f)*(index%2==0?-1:1);
        Vector3 hoof=V(x,.169f+lift,(fore?.59f:-.72f)+length*r+reach);
        Vector3 start=transform.InverseTransformPoint(b[j].position);
        // Seek the carpal / hock position on the two-link chain. Extra reach is distributed
        // over the upper leg as the shoulder blade or pelvis travels through stance.
        float upper=fore?.696f:.656f,lower=fore?.384f:.436f;
        Vector3 d=hoof-start;
        float dist=Max(d.magnitude,.035f);
        Vector3 direction=d/dist;
        upper=Max(upper,dist-lower+.0025f);
        float offset=Clamp((upper*upper-lower*lower+dist*dist)/(2*dist),0,upper);
        float fold=Sqrt(Max(0,upper*upper-offset*offset));
        Vector3 bend=V(0,direction.z,-direction.y)*(fore?1:-1);
        Vector3 carpus=start+offset*direction+fold*bend;
        Vector3 elbow=Vector3.Lerp(start,carpus,fore?.48f:.541f)+V(0,0,(fore?-.085f:.214f)*(1+.25f*off));
        Vector3 p=V(x,1.245f,fore?.573f:-.665f);
        Vector3 e=V(x,.912f,fore?.516f:-.502f);
        Vector3 c=V(x,fore?.551f:.6f,fore?.631f:-.76f);
        Vector3 h=V(x,.169f,fore?.59f:-.72f);
        void Set(int k,Vector3 pos,Vector3 from,Vector3 to){
            var rot=Quaternion.FromToRotation(from,to);
            b[k].SetPositionAndRotation(transform.TransformPoint(pos),transform.rotation*rot);
        }
        Set(j,start,e-p,elbow-start);
        Set(j+1,elbow,c-e,carpus-elbow);
        Set(j+2,carpus,h-c,hoof-carpus);
        float curl=off*off*s*(fore?55:33);
        if(imported){
            float ankleAngle=Vector3.SignedAngle(h-c,hoof-carpus,Vector3.right);
            curl=Lerp(curl,ankleAngle,off*(fore?.48f:.72f));
        }
        b[j+3].SetPositionAndRotation(transform.TransformPoint(hoof),transform.rotation*Quaternion.Euler(curl,0,0));
    }
}
