using UnityEngine;
using static UnityEngine.Mathf;

// Each animal owns a continuous distance clock. The motion seat never reads these values.
[System.Serializable]
public sealed class HerdPace {
    [Range(.75f,1.3f)] public float tempo=1;
    [Range(0,1)] public float startCycle=.25f;
    [Range(0,.14f)] public float variation=.05f;
    [Range(0,1.4f)] public float leadRoom=.65f;
    [Range(0,.65f)] public float sideRoom=.25f;
    [System.NonSerialized] public float phase,clock,lead,side,lean,localSpeed,effort;
    float seed,velocity,sideVelocity,weight;
    public HerdPace(float rate,float cycle,float drift,float depth){
        tempo=rate;startCycle=cycle;variation=drift;leadRoom=depth;
    }
    public void Reset(int i){
        phase=startCycle*2*PI;
        seed=3.788f*i+.794f;
        clock=velocity=sideVelocity=lead=side=weight=lean=localSpeed=effort=0;
    }
    public void Tick(float groupSpeed,float dt){
        if(dt<=0)return;
        clock+=dt;
        weight=MoveTowards(weight,Clamp01(groupSpeed/4.5f),dt*1.7f);
        float time=clock*(.74f+.22f*tempo)+seed;
        float offset=leadRoom*(.63f*Sin(time*.84f)+.37f*Sin(time*1.52f+seed));
        lead=SmoothDamp(lead,offset*weight,ref velocity,.38f,1.13f,dt);
        side=SmoothDamp(side,sideRoom*weight*Sin(time*.68f+seed),ref sideVelocity,.56f,.44f,dt);
        lean=Lerp(lean,Atan2(sideVelocity,Max(1,groupSpeed))*Rad2Deg,1-Exp(-dt*5));
        localSpeed=Max(0,groupSpeed+velocity);
        float rhythm=1+variation*(.64f*Sin(time*1.2f)+.36f*Sin(time*2.35f+.42f));
        float rate=localSpeed<1.6f?localSpeed*.59f:Min(2.42f,.944f+.163f*(localSpeed-1.6f));
        phase=Repeat(phase+2*PI*dt*rate*rhythm*tempo,2*PI);
        effort=MoveTowards(effort,Clamp01(localSpeed/6.1f),dt*1.9f);
    }
}
