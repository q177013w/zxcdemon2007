using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using static UnityEngine.Mathf;
using static Geo;
using R=UnityEngine.Random;
using Object=UnityEngine.Object;
public static partial class FreeRideEditor {
    static partial void Groom(SkinnedMeshRenderer horse);
    static FreeRide Dress(){
        EditorSceneManager.OpenScene("Assets/Steppe.unity");
        var ride=Object.FindFirstObjectByType<FreeRide>();
        var land=ride.land;
        var grove=land.groves;
        R.InitState(1172);
        grove.foliage=new Material(grove.foliage);
        grove.foliage.SetTexture("_Sprig",ElmMask());
        for(int i=0;i<2;i++)grove.species[i]=Elm(i);
        R.InitState(658);
        for(int i=0;i<3;i++){
            int size=SteppeLand.span[i];
            var mesh=Meadow(i,size);
            foreach(var mf in land.grasses[i].GetComponentsInChildren<MeshFilter>())mf.sharedMesh=mesh;
        }
        Groom(ride.horse.GetComponent<SkinnedMeshRenderer>());
        land.Bind();
        return ride;
    }
    public static void CheckArt(){
        var ride=Dress();
        var land=ride.land;
        var horse=ride.horse;
        var cam=ride.preview;
        void Shot(string name,Vector3 rider,float yaw,float pan,float pitch,Vector3 offset,float fov=63,int w=1280){
            land.Follow(rider);
            horse.transform.SetPositionAndRotation(rider,Quaternion.Euler(0,yaw,0));
            horse.Pose(0,0,0,0);
            cam.fieldOfView=fov;
            cam.transform.SetPositionAndRotation(rider+offset,Quaternion.Euler(pitch,pan,0));
            FreeRide.Capture(cam,"../../work/Art"+name+".png",w,w*9/16);
        }
        Vector3 seat=Vector3.up*ride.eyeHeight;
        Shot("Ride",land.Here(0,61),-22,-22,13,seat,63,1504);
        Shot("Tack",land.Here(0,0),0,0,34,seat,47,1280);
        Shot("Horse",land.Here(0,0),0,-83,9,V(2.93f,2.1f,.667f),31,1248);
        Shot("Elm",land.Here(18,50),0,26,-6,seat,52);
        Shot("Sky",land.Here(22,109),0,156,-18,seat);
        Shot("Skyline",land.Here(22,109),0,-79,-18,seat);
        Shot("Basin",land.Here(-9,92),-26,-26,5,seat);
        for(int i=0;i<6;i++)Shot("West"+i,land.Here(14,230),0,i*60,-34,seat,87,640);
        Debug.Log("ATELIER CHECKED");
    }
}
