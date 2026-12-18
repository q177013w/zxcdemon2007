using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;

// Scattered small groves, islands of reeds and outcrops, repeated in step with the height field.
public sealed class Groves:MonoBehaviour {
    [System.Serializable] public struct Landmark {
        public Vector3 point;
        public float scale,yaw;
        public int shape;
    }
    public Landmark[] sites;
    public Mesh[] species;
    public Material foliage;
    SunsetShadows shadows;
    SteppeLand land;
    void OnDestroy(){shadows?.Release();}
    Vector3 last=Vector3.one*30000;
    readonly List<Transform> pool=new();
    readonly List<Vector4> trunks=new();
    readonly List<Transform> distant=new();
    public void Follow(Vector3 rider,bool shifted=false){
        if((last-rider).sqrMagnitude<100){
            if(shifted)foreach(var t in distant){
                var p=t.position;
                p.y=land.SurfaceY(p.x,p.z,land.hills.position)-.24f*t.localScale.y;
                t.position=p;
            }
            return;
        }
        distant.Clear();
        last=rider;int count=0;trunks.Clear();
        if(!land)land=GetComponentInParent<SteppeLand>();
        shadows??=new SunsetShadows();
        shadows.Begin(rider);
        foreach(var tent in land.shelters)shadows.Cast(tent.position,tent.localScale.x,4);
        shadows.Cast(land.fire.position,.54f,2);
        foreach(var site in sites){
            var p=site.point;
            p.x+=SteppeLand.Period*Round((rider.x-p.x)/SteppeLand.Period);
            p.z+=SteppeLand.Period*Round((rider.z-p.z)/SteppeLand.Period);
            float d=(rider-p).sqrMagnitude;
            float radius=site.shape<2?730:site.shape==2?220:167;
            if(d>radius*radius)continue;
            if(count==pool.Count){
                var root=Node("Степная растительность",transform);
                root.gameObject.AddComponent<MeshFilter>();
                root.gameObject.layer=28;
                var mr=root.gameObject.AddComponent<MeshRenderer>();mr.sharedMaterial=foliage;
                pool.Add(root);
            }
            var item=pool[count++];
            item.gameObject.SetActive(true);
            if(site.shape<2)p.y-=.295f*site.scale;
            item.SetPositionAndRotation(p,Quaternion.Euler(0,site.yaw,0));
            float falloff=Clamp01((radius-Sqrt(d))/(radius*.21f));
            item.localScale=(site.shape<2?V(1.15f+.24f*Sin(site.yaw),.93f+.13f*Sin(site.yaw*.4f),1.1f):Vector3.one)*(site.scale*falloff);
            if(d>40000 && site.shape<2){
                p.y=land.SurfaceY(p.x,p.z,land.hills.position)-.24f*item.localScale.y;
                item.position=p;
                distant.Add(item);
            }
            if(d<42849)shadows.Cast(p,site.scale*falloff,site.shape);
            item.GetComponent<MeshFilter>().sharedMesh=species[site.shape];
            if(d<625&&site.shape<3)trunks.Add(new Vector4(p.x,p.y,p.z,(site.shape==2?.94f:.48f)*site.scale+.49f));
        }
        shadows.Finish();
        for(int i=count;i<pool.Count;i++)pool[i].gameObject.SetActive(false);
    }
    public void Avoid(ref Vector3 q){
        foreach(var center in trunks){
            var d=V(q.x-center.x,0,q.z-center.z);
            if(d.sqrMagnitude<center.w*center.w)q=V(center.x,q.y,center.z)+d.normalized*center.w;
        }
    }
}
