using UnityEngine;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
public sealed class SteppeFx {
    readonly SteppeLand land;
    readonly Transform pollen,sparks;
    readonly ParticleSystem trail;
    readonly Material particles,fire;
    readonly Mesh fieldMesh,sparkMesh;
    public SteppeFx(Transform parent,SteppeLand world){
        land=world;
        particles=new Material(Resources.Load<Shader>("Motes"));
        fire=new Material(Resources.Load<Shader>("Flare"));
        // World space sprites, no screen overlays. Seed, kind and size travel with each quad.
        Transform Cloud(string title,int count,int style){
            var mesh=new Geo();
            for(int i=0;i<count;i++){
                var seed=V(R.value,R.value,R.value);
                int type=style<0?(i<32?1:0):style;
                float r=R.value;
                int k=mesh.Count;
                for(int j=0;j<4;j++)mesh.Point(seed,V(j==0||j==3?-1:1,j<2?-1:1,r),C(0xffffff),type);
                mesh.Face(k,k+1,k+2);mesh.Face(k,k+2,k+3);
            }
            var go=mesh.Bake(title,parent);
            var mr=go.GetComponent<MeshRenderer>();mr.sharedMaterial=particles;
            mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            go.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(Vector3.zero,Vector3.one*(style<0?56:10));
            return go;
        }
        var state=R.state;R.InitState(924);
        pollen=Cloud("Семена ковыля и светлячки",267,-1);
        sparks=Cloud("Искры",57,2);
        fieldMesh=pollen.GetComponent<MeshFilter>().sharedMesh;sparkMesh=sparks.GetComponent<MeshFilter>().sharedMesh;
        sparks.position=land.fire.position;
        var flame=Cloud("Огонь",4,3);
        flame.position=land.fire.position;flame.GetComponent<MeshRenderer>().sharedMaterial=fire;
        land.flame.gameObject.SetActive(false);
        R.state=state;
        trail=Node("След копыт",parent).gameObject.AddComponent<ParticleSystem>();
        trail.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=trail.main;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.startSpeed=0;main.startLifetime=.7f;main.maxParticles=65;
        var e=trail.emission;e.enabled=false;
        var shape=trail.shape;shape.enabled=false;
        var size=trail.sizeOverLifetime;size.enabled=true;
        size.size=new ParticleSystem.MinMaxCurve(1f,AnimationCurve.Linear(0,.28f,1,1.4f));
        var col=trail.colorOverLifetime;col.enabled=true;
        var gradient=new Gradient();
        gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
            new[]{new GradientAlphaKey(.73f,0),new GradientAlphaKey(0,1)});
        col.color=gradient;
        trail.GetComponent<ParticleSystemRenderer>().sharedMaterial=land.fire.GetComponentInChildren<ParticleSystemRenderer>().sharedMaterial;
        trail.Play();
    }
    public void Tick(float dt,Vector3 p,Vector3 dir,float wind,float night,bool low,bool hoof,float speed){
        pollen.position=p;
        Shader.SetGlobalFloat("_Sparse",low?1:0);
        if(hoof){
            float wet=1-SmoothStep(0,1,p.y*3);
            var ep=new ParticleSystem.EmitParams();
            ep.position=p-dir*.58f+Vector3.up*.103f;
            ep.velocity=V(wind*.54f,.42f+.79f*wet,0)-dir*.51f;
            ep.startColor=Color.Lerp(new Color(.68f,.53f,.36f,.51f),new Color(.65f,.81f,.94f,.74f),wet)*Lerp(1,.51f,night);
            ep.startSize=Lerp(.17f,.72f,speed*.13f);
            ep.startLifetime=wet>.5f?.32f:.82f;
            trail.Emit(ep,2);
        }
    }
    public void Release(){
        Object.Destroy(particles);Object.Destroy(fire);Object.Destroy(fieldMesh);Object.Destroy(sparkMesh);
    }
}
