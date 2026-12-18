using UnityEngine;
[System.Serializable]
public class Mount {
    public Transform root,charm;
    public SteppeRig rig;
    public Transform arm=>rig.Hand;
    public void Animate(float phase,float intensity)=>rig.Pose(phase,intensity,0,0);
}
