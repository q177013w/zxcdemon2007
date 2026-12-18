using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
public sealed class FieldSound {
    const int Rate=22050;
    readonly System.Random random=new System.Random(5507);
    readonly List<AudioClip> clips=new();
    readonly AudioSource fire,water,grass,crickets,birds,splash;
    readonly AudioClip[] calls=new AudioClip[4];
    readonly SteppeLand land;
    float nextBird=4,probe,shore;
    Vector3 nearest;
    float Noise()=>(float)random.NextDouble()*2-1;
    AudioClip Track(string name,float seconds,System.Func<float,float> sample){
        int count=RoundToInt(seconds*Rate);
        var data=new float[count];
        for(int i=0;i<count;i++){
            float t=(float)i/Rate;
            data[i]=Clamp(sample(t)*Clamp01(t*14)*Clamp01((seconds-t)*14),-1,1);
        }
        var c=AudioClip.Create(name,count,1,Rate,false);c.SetData(data,0);clips.Add(c);return c;
    }
    public FieldSound(Transform root,SteppeLand world){
        land=world;
        AudioSource Source(string name,float space,AudioClip clip=null){
            var s=Node(name,root).gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false;s.loop=clip!=null;s.spatialBlend=space;
            s.rolloffMode=AudioRolloffMode.Linear;s.maxDistance=41;s.minDistance=3;s.dopplerLevel=0;
            s.volume=0;if(clip!=null){s.clip=clip;s.Play();}return s;
        }
        float low=0,mid=0,pop=0;
        fire=Source("Треск очага",1,Track("Костёр",6.37f,t=>{
            float v=Noise();low=Lerp(low,v,.051f);
            if(Noise()>.99895f)pop=.68f;
            pop*=.982f;
            return .68f*low+(pop+.041f)*v;
        }));
        fire.transform.position=land.fire.position+Vector3.up*.39f;
        water=Source("Плеск у берега",.62f,Track("Накат",11.77f,t=>{
            float v=Noise();low=Lerp(low,v,.035f);mid=Lerp(mid,v,.164f);
            float waves=Pow(.5f+.5f*Cos(3.21f*t+.62f*Sin(1.487f*t)),2);
            return .81f*low+(.08f+.52f*waves)*(mid+.135f*v);
        }));
        grass=Source("Трава на ветру",0,Track("Шорох",7.23f,t=>{
            float v=Noise();low=Lerp(low,v,.008f);mid=Lerp(mid,v,.064f);
            return .65f*low+.49f*mid+.039f*v*(1+Sin(8*t+.34f*Sin(4.32f*t)));
        }));
        crickets=Source("Вечерние сверчки",0,Track("Стрекот",8.6f,t=>{
            float bed=(.54f+.44f*Sin(t*2.7f))*Pow(Max(0,Sin(191*t)),3);
            return .29f*bed*Sin(2*PI*4030*t+1.6f*Sin(94*t))+.08f*Sin(2*PI*3250*t)*Max(0,Sin(6.7f*t))*Max(0,Sin(132*t));
        }));
        splash=Source("Копыта в воде",.57f);
        splash.clip=Track("Брызги",.36f,t=>{
            float v=Noise();mid=Lerp(mid,v,.13f);
            return (mid*1.7f+.27f*v+Sin((1280-790*t)*t)*.21f)*Exp(-t*9);
        });
        birds=Source("Птицы",.84f);
        for(int j=0;j<calls.Length;j++){
            float note=1370+179*j;float phase=0;
            calls[j]=Track("Полевой напев "+j,1.65f,t=>{
                float u=Repeat(t,.21f+j*.059f)/(.21f+j*.059f);
                float hz=note+481*Sin(4.6f*u)+245*Sin(t*12)+47*Sin(63*t);
                phase=Repeat(phase+2*PI*hz/Rate,2*PI);
                float envelope=Pow(Sin(PI*u),2)*Clamp01((1.41f-t)*1.86f);
                return (.29f*Sin(phase)+.064f*Sin(2*phase))*envelope;
            });
        }
    }
    public void Tick(float dt,Vector3 p,Transform eye,float gust,float night,float speed,bool foot,float level){
        probe-=dt;
        if(probe<=0){
            probe=.24f;float best=33;
            for(int j=0;j<12;j++){
                float a=j*PI/6;
                for(int r=2;r<best;r+=4){
                    var v=p+V(Cos(a),0,Sin(a))*r;
                    if(land.Height(v.x,v.z)<.035f){nearest=V(v.x,0,v.z);best=r;break;}
                }
            }
            shore=1-SmoothStep(0,1,best/33);
        }
        float mix=1-Exp(-dt*3);
        water.transform.position=Vector3.Lerp(water.transform.position,nearest,mix);
        fire.volume=level*.61f;
        water.volume=Lerp(water.volume,level*shore*.69f,mix);
        grass.volume=level*(.11f+gust*.264f+speed*.022f);grass.pitch=.88f+.22f*gust;
        crickets.volume=level*(.012f+.19f*night);
        if(foot&&p.y<.15f&&!splash.isPlaying){
            splash.transform.position=p;splash.pitch=1+.22f*Noise();splash.volume=level*.59f;splash.Play();
        }
        nextBird-=dt;
        if(nextBird<0){
            nextBird=13+7*Noise();
            birds.transform.position=eye.position+V(12*Noise(),4,9*Noise());
            birds.volume=level*.26f*(1-night);birds.pitch=1+.19f*Noise();
            birds.clip=calls[random.Next(calls.Length)];birds.Play();
        }
    }
    public void Close(){foreach(var clip in clips)Object.Destroy(clip);}
}
