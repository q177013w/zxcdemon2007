using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;

// A skein of cranes crossing the basin. One draw call per flock.
public sealed class Cranes:MonoBehaviour {
    SteppeLand land;
    Transform larks;
    Vector3 launch,flightDir;
    float since=99,travel;
    Vector3 last;
    public static Cranes Create(Transform root,SteppeLand world){
        var mat=new Material(Resources.Load<Shader>("Flight"));
        var birds=new Geo();
        var rng=new System.Random(611);
        float RandomValue()=>(float)rng.NextDouble();
        for(int i=0;i<15;i++){
            int side=i%2==0?1:-1;
            var center=V(side*(i*.95f+RandomValue()*1.27f),RandomValue()*1.94f,-i*1.52f-RandomValue()*1.11f);
            float phase=RandomValue()*6.28f;
            void Vertex(Vector3 p,float w){
                birds.Point(center+p,V(w,phase,i),C(0x221f20));
            }
            int k=birds.Count;
            Vertex(V(0,.01f,-.79f),0);Vertex(V(-.125f,0,.03f),0);Vertex(V(.125f,0,.03f),0);
            Vertex(V(0,.053f,.51f),0);Vertex(V(0,.098f,.83f),0);
            birds.Face(k,k+1,k+2);birds.Face(k+1,k+2,k+3);birds.Face(k+1,k+3,k+4);
            for(int s=-1;s<2;s+=2){
                k=birds.Count;
                Vertex(V(0,0,.17f),0);Vertex(V(0,0,-.21f),0);
                Vertex(V(.63f*s,.182f,.25f),.41f);Vertex(V(.68f*s,.162f,-.13f),.41f);
                Vertex(V(1.34f*s,.07f,-.33f),1);Vertex(V(1.22f*s,.098f,-.04f),.9f);
                birds.Face(k,k+1,k+2);birds.Face(k+2,k+1,k+3);birds.Face(k+3,k+2,k+4);birds.Face(k+4,k+2,k+5);
            }
        }
        var flock=birds.Bake("Журавли",root);
        var mr=flock.GetComponent<MeshRenderer>();mr.sharedMaterial=mat;
        mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var host=flock.gameObject.AddComponent<Cranes>();
        host.land=world;
        flock.gameObject.layer=28;
        host.larks=Node("Птицы в траве",root);
        host.larks.gameObject.layer=28;
        host.larks.gameObject.AddComponent<MeshFilter>().sharedMesh=flock.GetComponent<MeshFilter>().sharedMesh;
        var small=host.larks.gameObject.AddComponent<MeshRenderer>();small.sharedMaterial=mat;
        small.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        host.larks.gameObject.SetActive(false);
        return host;
    }
    public void Follow(Vector3 rider,float night){
        float a=Time.time*.039f+1.062f;
        Vector3 p=V(-209+228*Sin(a),37+5*Sin(a*.71f),230-139*Cos(a));
        transform.SetPositionAndRotation(p,Quaternion.LookRotation(V(228*Cos(a),0,139*Sin(a))));
        Vector3 delta=rider-last;last=rider;delta.y=0;
        float ds=delta.magnitude;
        if(ds>5){travel=0;since=99;}
        else travel+=ds;
        since+=Time.deltaTime;
        if(travel>56&&since>14&&ds>.012f&&night<.84f){
            Vector3 dir=delta.normalized,side=Vector3.Cross(Vector3.up,dir)*(Sin(Time.time)>0?1:-1);
            launch=rider+dir*16+side*4;
            launch.y=Max(0,land.Height(launch.x,launch.z))+.22f;
            flightDir=(dir*.92f-side*.82f).normalized;
            since=0;travel=-(62+42*Sin(Time.time*.174f));
        }
        bool show=since<12;
        if(larks.gameObject.activeSelf!=show)larks.gameObject.SetActive(show);
        if(show){
            var v=launch+flightDir*(since*10.6f);
            v.y=Max(land.Height(v.x,v.z)+.28f,launch.y)+11*(1-Exp(-since*.62f))+since*.97f;
            larks.localScale=Vector3.one*(.204f*Clamp01(since*6)*Clamp01((12-since)*.36f));
            larks.SetPositionAndRotation(v,Quaternion.LookRotation(flightDir+Vector3.up*(.47f*Exp(-since))));
        }
    }
}
