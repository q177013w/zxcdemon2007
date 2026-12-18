using UnityEngine;
using static Geo;
public class KhanRider: MonoBehaviour {
    public Transform head,spine;
    public Transform[] hands=new Transform[2], arms=new Transform[2], elbows=new Transform[2];
    public Quaternion[] baseArms=new Quaternion[2],baseElbows=new Quaternion[2];
    public Quaternion baseHead,baseSpine;
    public Vector3 Grip(int side){
        var hand=hands[side];
        return hand.position+(hand.position-elbows[side].position).normalized*.079f;
    }
    public void Speak(float gesture){
        float t=Time.time;
        spine.localRotation=baseSpine;
        spine.rotation=Quaternion.AngleAxis(1.3f*Mathf.Sin(2.06f*t),transform.right)*spine.rotation;
        head.localRotation=baseHead;
        head.rotation=Quaternion.AngleAxis(Mathf.Sin(t*.78f)*6.5f,transform.up)*
                      Quaternion.AngleAxis(1.67f*Mathf.Sin(3.2f*t)-1,transform.right)*head.rotation;
        for(int i=0;i<2;i++){
            int side=i==0?1:-1;
            var arm=arms[i];var elbow=elbows[i];var hand=hands[i];
            arm.localRotation=baseArms[i];elbow.localRotation=baseElbows[i];
            float w=i==1?gesture:0;
            Aim(arm,elbow,transform.TransformDirection(V(side*(.079f+.065f*w),-.25f+.174f*w,.107f+.11f*w)));
            Aim(elbow,hand,transform.TransformDirection(V(side*(-.128f+.142f*w),.023f+.191f*w,.242f-.081f*w)));
        }
    }
    public static void Aim(Transform a,Transform b,Vector3 direction){
        a.rotation=Quaternion.FromToRotation(b.position-a.position,direction)*a.rotation;
    }
}
