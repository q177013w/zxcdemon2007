using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static Geo;
using Object=UnityEngine.Object;
public static partial class FreeRideEditor {
    const string Art="Assets/Visuals/";
    public static Transform[] Bones(Transform root,bool bull){
        var b=new Transform[29];
        void Bone(int i,string title,int parent,Vector3 position){
            var obj=Node(title, parent<0?root:b[parent]);
            obj.position=root.TransformPoint(position);b[i]=obj;
        }
        Bone(0,"Spine",-1,V(0,1.235f,0));
        Bone(1,"Neck",0,V(0,1.47f,.551f));
        Bone(2,"Skull",1,bull?V(0,1.393f,.98f):V(0,1.958f,1.045f));
        Bone(3,"Tail",0,V(0,1.465f,-.882f));
        for(int i=0;i<4;i++){
            int k=4+4*i;
            bool fore=i<2;
            float x=(i%2==0?-1:1)*(fore?.216f:.204f);
            string id=(fore?"Fore":"Hind")+(x<0?".L":".R");
            Bone(k,id,0,V(x,1.245f,fore?.573f:-.665f));
            Bone(k+1,fore?"Elbow":"Stifle",k,V(x,.912f,fore?.516f:-.502f));
            Bone(k+2,fore?"Carpus":"Hock",k+1,V(x,fore?.551f:.6f,fore?.631f:-.76f));
            Bone(k+3,"Fetlock",k+2,V(x,.169f,fore?.59f:-.72f));
        }
        Bone(20,"Saddle",0,V(0,1.675f,-.051f));
        Bone(21,"Trunk",20,V(0,1.801f,-.051f));
        Bone(22,"Head",21,V(0,2.273f,-.021f));
        for(int j=0;j<2;j++){
            float s=j==0?1:-1;int k=23+j*2;
            Bone(k,j==0?"Arm.R":"Arm.L",21,V(.21f*s,2.17f,-.051f));
            Bone(k+1,"Elbow",k,V(.261f*s,1.944f,.044f));
        }
        Bone(27,"Hem",20,V(0,1.772f,-.155f));
        Bone(28,"Plaits",22,V(0,2.418f,-.079f));
        return b;
    }
}
