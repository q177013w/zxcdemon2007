using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static Geo;
using static Seat;

public sealed class Mongol : MonoBehaviour {
    enum Act { Shop, Black, Khan, Quest, Ride, Chase, Ward, Hint, Ice, Fire, Turn, Return, Kiss, Thought, End }
    Act act;
    float t,duration,speed,x,z,lane,curve;

    [Header("Галоп и управление")]
    [Range(4,11)] public float chaseSpeed=7.4f;
    [Range(6,14)] public float maxSpeed=10;
    [Range(1,3)] public float laneWidth=2.35f;
    [Range(1.95f,2.85f)] public float eyeHeight=2.52f;
    [Range(6,16)] public float bullDistance=10.7f;
    [Range(36,105)] public float approachLength=64;
    [Header("2-DOF • X-DOF")]
    [Range(0,1.3f)] public float pitchGain=1;
    [Range(0,1.3f)] public float rollGain=1;
    [Range(.6f,1.3f)] public float cadence=1;
    [Header("Субтитры и длительность без озвучки")]
    public string khan1="МЕНДВТ, БААТРМУД!";
    public string khan2="БУХИГ ОЛТН!";
    [TextArea] public string greeting="Приветствую вас, воины! В степи объявился волшебный бык.";
    [TextArea] public string mission="Найдите быка до заката. Держитесь вместе и вернитесь к огню.";
    [TextArea] public string iceHint="Обычные стрелы не берут! Сначала стреляй ледяной, а я добью огненной!";
    [TextArea] public string ayFinal="А ты хорошо справился для первого раза!";
    [TextArea] public string question="Стоп… А откуда она знает русский?";
    [Range(3,10)] public float lineDuration=5;
    [Header("Темп отряда • Айлана, затем трое всадников")]
    public HerdPace[] strides={
        new HerdPace(1.054f,.183f,.062f,.68f),
        new HerdPace(.941f,.608f,.049f,.87f),
        new HerdPace(1.113f,.874f,.054f,1.04f),
        new HerdPace(.889f,.359f,.078f,.81f)};
    public HerdPace beastPace=new HerdPace(.858f,.442f,.069f,0);
    [Header("Персонажи и мир")]
    [SerializeField] Steppe world;
    Seat seat;
    Sound sound;
    Spell spell;
    [SerializeField] Mount player,khan,bull;
    [SerializeField] Mount[] party=new Mount[4];
    [SerializeField] Transform elder;
    Transform tea,reach;
    Overlay hud;
    Vector3 teaHome;
    bool test,ready,vrError,played,returning,autoRide;
    XRManagerSettings xr;
    [Header("Audio")]
    [Range(0,1)] public float gallopVolume=.78f;
    [Range(0,1)] public float songVolume=.31f;
    [Range(0,25)] public float songStart=20.25f;
    bool Battle=>act==Act.Ward||act==Act.Ice;
    bool Pursuit=>act>=Act.Chase&&act<=Act.Fire;
    bool Road=>act==Act.Ride||act==Act.Return||Pursuit;
    float Direction=>returning?-1:1;
    [SerializeField] SteppeRig elderRig;
#if UNITY_EDITOR
    public Mount[] Mounts => new[]{player,khan,party[0],party[1],party[2],party[3],bull};
    public Transform Elder => elder;
    public void SetElder(SteppeRig rig) => elderRig=rig;
#endif
    IEnumerator Start(){
        test=Flag("-test");
        Application.targetFrameRate=90;
        QualitySettings.antiAliasing=4;
        seat=new Seat(transform);
        bool requestVR=Flag("-vr");
#if UNITY_EDITOR
        if(UnityEditor.SessionState.GetBool("Mongol.Stand",false)){
            UnityEditor.SessionState.EraseBool("Mongol.Stand");
            requestVR=true;
            if(!FindFirstObjectByType<MOZA.MozaWheelManager>())Node("MOZA",null).gameObject.AddComponent<MOZA.MozaWheelManager>();
        }
#endif
        if(requestVR&&!test){
            xr=XRGeneralSettings.Instance?.Manager;
            if(xr!=null){
                yield return xr.InitializeLoader();
                if(xr.activeLoader){xr.StartSubsystems();seat.vr=true;}
            }
            vrError=!seat.vr;
        }
        var preview=transform.Find("Preview");
        if(preview)preview.gameObject.SetActive(false);
        sound=new Sound(seat.eye);
        StartCoroutine(sound.Load());
        hud=new Overlay(seat);
        spell=new Spell(transform);
        tea=world.tea;teaHome=tea.localPosition;
        var g=new Geo();
        g.Ball(Vector3.zero,V(.043f,.025f,.061f),0xc38161);
        g.Rod(V(0,0,-.045f),V(.23f,-.27f,-.341f),.044f,.091f,0x304352);
        for(int i=0;i<4;i++)g.Rod(V((i-1.5f)*.019f,0,.03f),V((i-1.5f)*.023f,.013f,.115f-.01f*Abs(i-1)),.011f,.008f,0xc38161);
        g.Rod(V(-.033f,0,0),V(-.065f,.017f,.051f),.016f,.011f,0xc38161);
        reach=g.Bake("Рука",world.shop);
        if(test){
            Application.runInBackground=true;QualitySettings.vSyncCount=0;Time.captureFramerate=24;
            Debug.Log("MONGOL TEST • desktop • external devices disabled");
        }
        Enter(Act.Shop);ready=true;
        Application.onBeforeRender+=seat.ReadHead;
    }
    void Enter(Act next){
        act=next;t=0;played=false;
        Debug.Log($"MONGOL / {act} / speed={speed:F2} / pitch={seat.pitch:F2} roll={seat.roll:F2}");
        hud.Aim(false,false,0,default);
        switch(act){
            case Act.Shop:
                for(int i=0;i<4;i++)strides[i].Reset(i);
                beastPace.Reset(5);
                sound.ResetRide();seat.Stop();spell.Reset();speed=x=z=lane=0;returning=autoRide=false;
                world.shop.gameObject.SetActive(true);world.field.gameObject.SetActive(false);
                tea.localPosition=teaHome;
                seat.basis.SetPositionAndRotation(seat.vr?V(0,1.63f,0):V(0,1.57f,-.41f),Quaternion.identity);
                bull.root.localScale=Vector3.one*1.53f;
                bull.charm.gameObject.SetActive(true);
                khan.root.gameObject.SetActive(true);
                RenderSettings.fog=false;
                sound.Talk("",0);hud.Say("М О Н Г О Л     /     ПРОЛОГ",seat.vr?"Коснитесь пачки чая с золотым знаком.":"Возьмите чай с золотым знаком     •     ЛКМ");
                break;
            case Act.Black:sound.Cue(1,.6f);break;
            case Act.Khan:
                world.shop.gameObject.SetActive(false);world.field.gameObject.SetActive(true);RenderSettings.fog=true;
                duration=sound.Talk("khan1",lineDuration);
                hud.Say("Х А Н     /     "+khan1,greeting,0);
                break;
            case Act.Quest:
                duration=sound.Talk("khan2",lineDuration+.5f);
                hud.Say("Х А Н     /     "+khan2,mission,0);break;
            case Act.Ride:
                hud.Say("I    /    СТЕПЬ","Держитесь между знамёнами. Газ и тормоз — педали. На ПК используйте W A S D.");break;
            case Act.Chase:
                sound.BeginSong(songStart);
                sound.Cue(2,.61f);
                hud.Say("II    /    СЛЕД","Бык впереди! Конь держит галоп. Рулём можно менять положение на тропе.");break;
            case Act.Ward:case Act.Ice:
                ActionText();break;
            case Act.Hint:
                duration=sound.Talk("hint",lineDuration);
                hud.Say("А Й Л А Н А",iceHint,1,true);break;
            case Act.Fire:
                hud.Say("А Й Л А Н А","Есть! Теперь моя очередь.",1,true);
                bull.charm.gameObject.SetActive(false);break;
            case Act.Turn:
                speed=0;spell.Reset();break;
            case Act.Return:
                returning=true;lane=0;z=60;
                hud.Say("III    /    ДОМОЙ","Вернитесь в лагерь по дороге между знамёнами. Нажмите на газ.");break;
            case Act.Kiss:
                speed=0;duration=sound.Talk("final",lineDuration);
                hud.Say("А Й Л А Н А",ayFinal,2);break;
            case Act.Thought:
                duration=sound.Talk("thought",lineDuration);
                hud.Say("ВНУТРЕННИЙ ГОЛОС",question);break;
            case Act.End:
                hud.Say("М О Н Г О Л     /     КОНЕЦ","Заново — R или обе руки щепотью. Выход — Esc.");break;
        }
        if(test){
            sound.Status();
            if(next==Act.Ward||next==Act.Ice||next==Act.Fire)
                Debug.Log($"STRIDES player={Repeat(seat.phase,2*PI):F2} party={strides[0].phase:F2} {strides[1].phase:F2} {strides[2].phase:F2} {strides[3].phase:F2}");
            StartCoroutine(Capture(next));
        }
    }
    void ActionText(){
        bool ice=act==Act.Ice;
        hud.Say(ice?"Л Ё Д    /    СНИМИТЕ ПЕЧАТЬ":"П О Г О Н Я    /    ПОПАДИТЕ В БЫКА",
            seat.vr?"Левой щепотью удерживайте лук. Правой зажмите и отпустите, когда метка на быке.":
            "Удерживайте ЛКМ на быке и отпустите. Для выстрела по центру — пробел.",-1,ice);
    }
    IEnumerator Capture(Act a){
        yield return new WaitForSeconds(a==Act.Fire?2.54f:a==Act.Kiss?2.4f:a==Act.Shop?1.6f:.69f);
        yield return new WaitForEndOfFrame();
        if(act==a){
            string path=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../"+a+".png"));
            var cam=seat.eye.GetComponent<Camera>();
            var rt=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32);
            var prev=RenderTexture.active;
            cam.targetTexture=rt;cam.Render();
            RenderTexture.active=rt;
            var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
            System.IO.File.WriteAllBytes(path,tex.EncodeToPNG());
            Destroy(tex);cam.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);
        }
    }
    void Update(){
        if(!ready)return;
        if(Down(Key.Escape)){seat.Stop();Application.Quit();return;}
        if(Down(Key.R))Enter(Act.Shop);
        seat.Read(Battle||act==Act.End,test,Battle&&t>1.3f&&t<2.1f);
        float dt=Min(Time.deltaTime,.0667f);
        if(test&&Time.frameCount>3600){Debug.LogError("MONGOL test timeout");Application.Quit(3);}
        if(!seat.headValid){sound.Mix(0,1,false,0,0,dt);seat.Stop();hud.Status(seat,0,"OpenXR   /   Нет позиции шлема");return;}
        t+=dt;
        if(Down(Key.P))autoRide=!autoRide;
        seat.pitchGain=pitchGain;seat.rollGain=rollGain;seat.cadence=cadence;
        if(Road)Move(dt);else seat.Motion(dt,0,0,0);
        if(act>=Act.Khan)Stage(dt);
        float fade=0;
        switch(act){
            case Act.Shop:
                reach.gameObject.SetActive(!seat.vr);
                float grab=SmoothStep(0,1,Clamp01((t-1.15f)/1.94f));
                reach.position=Vector3.Lerp(V(.23f,1.29f,.07f),teaHome+V(.049f,0,-.16f),grab);
                if(seat.vr){
                    if((seat.rightSeen&&Vector3.Distance(seat.right,teaHome)<.18f)||(seat.leftSeen&&Vector3.Distance(seat.left,teaHome)<.18f))Enter(Act.Black);
                } else if(t>3.5f||Down(Key.Space)||(Mouse.current?.leftButton.wasPressedThisFrame??false))Enter(Act.Black);
                break;
            case Act.Black:fade=1;if(t>1.16f)Enter(Act.Khan);break;
            case Act.Khan:fade=1-t/.76f;if(t>duration)Enter(Act.Quest);break;
            case Act.Quest:if(t>duration)Enter(Act.Ride);break;
            case Act.Ride:if(z>approachLength)Enter(Act.Chase);break;
            case Act.Chase:if(t>4)Enter(Act.Ward);break;
            case Act.Ward:case Act.Ice:
                if(spell.Play(seat,bull,hud,act==Act.Ice,dt,sound))Enter(act==Act.Ward?Act.Hint:Act.Fire);
                break;
            case Act.Hint:if(t>duration)Enter(Act.Ice);break;
            case Act.Fire:
                spell.Finale(bull,party[0],t);
                if(t>2.12f&&!played){played=true;sound.Cue(2,.72f);}
                fade=(t-3.63f)/1.14f;if(t>4.8f)Enter(Act.Turn);break;
            case Act.Turn:fade=1;if(t>1.04f)Enter(Act.Return);break;
            case Act.Return:fade=1-t/.84f;if(z<=9)Enter(Act.Kiss);break;
            case Act.Kiss:if(t>duration)Enter(Act.Thought);break;
            case Act.Thought:if(t>duration)Enter(Act.End);break;
            case Act.End:
                if(test&&t>1.5f){Debug.Log("MONGOL PASS");Application.Quit();}
                if(seat.vr&&seat.holding&&seat.drawing)Enter(Act.Shop);break;
        }
        sound.Mix(Road?speed:0,cadence,Pursuit||act==Act.Turn||act==Act.Return,gallopVolume,songVolume,dt);
        hud.Fade(fade);
        string error=vrError?"OpenXR недоступен   /   Включён режим ПК":seat.vr&&!seat.tracked&&Battle?"Поднимите обе руки в поле зрения Quest 3":seat.vr&&act==Act.Shop&&!seat.rightSeen&&!seat.leftSeen?"Quest 3   /   Нет данных о руках":"";
        hud.Status(seat,speed,error);
    }
    void Move(float dt){
        if(test){seat.gas=Pursuit?0:1;seat.brake=0;seat.steer=.46f*Sin(Time.time*.93f);}
        float cruising=Pursuit?chaseSpeed:autoRide?6:0;
        float target=Max(cruising,seat.gas*maxSpeed)*(1-seat.brake);
        if(seat.brake>.88f)target=0;
        if(act==Act.Return)target=Min(target,Max(.82f,(z-8.5f)*1.12f));
        float old=speed;
        speed=MoveTowards(speed,target,dt*(target>speed?3.6f:6));
        z+=Direction*speed*dt;
        if(Pursuit&&z>182)z-=108;
        lane=MoveTowards(lane,seat.steer*laneWidth,dt*Min(speed*.59f,4));
        curve=Lerp(curve,Clamp(seat.steer-.45f*Sin(z*PI/54)*Direction,-1,1),dt*4);
        seat.Motion(dt,speed,(speed-old)/Max(.001f,dt),curve);
    }
    void Stage(float dt){
        float pace=Clamp01(speed/6);
        float phase=seat.phase;
        x=Steppe.Trail(z)+lane*Direction;
        float heading=returning?180:0;
        var yaw=Quaternion.Euler(0,heading,0);
        var center=V(x,0,z);
        player.root.SetPositionAndRotation(center,yaw*Quaternion.Euler(0,curve*7,0));
        player.Animate(phase,pace);
        seat.basis.SetPositionAndRotation(center+V(0,eyeHeight,0),yaw);
        khan.root.SetPositionAndRotation(V(0,0,4.2f),Quaternion.Euler(0,184,0));
        bool intro=act==Act.Khan||act==Act.Quest;
        khan.root.gameObject.SetActive(intro);
        if(intro)khan.rig.Pose(0,0,.49f+.36f*Sin(Time.time*1.63f),-3);
        float far=act==Act.Chase?Lerp(30,bullDistance,SmoothStep(0,1,t/4)):bullDistance;
        beastPace.Tick(Pursuit&&act!=Act.Fire?speed:0,dt);
        float sway=Sin(phase*.091f);
        float sideways=1.47f*sway-lane*.52f;
        bull.root.gameObject.SetActive(Pursuit);
        if(Pursuit){
            float angle=23*Cos(phase*.091f);
            float charge=act==Act.Hint?Sin(Clamp01(t/duration)*PI):0;
            if(act==Act.Fire)angle=LerpAngle(angle,151,SmoothStep(0,1,t/.55f));
            else angle=Lerp(angle,156,charge*charge);
            bull.root.SetPositionAndRotation(V(x+sideways,0,z+far-2.1f*charge),Quaternion.Euler(0,angle,0));
            bull.Animate(beastPace.phase,beastPace.effort);
            bull.charm.rotation=Quaternion.Euler(0,0,Time.time*19);
        }
        elder.gameObject.SetActive(Pursuit);
        elder.SetPositionAndRotation(center+V(-4.3f,3.2f+.31f*Sin(Time.time*1.5f),7),Quaternion.Euler(0,133,0));
        if(Pursuit)elderRig.Pose(0,0,0,4);
        bool home=act>=Act.Kiss;
        for(int i=0;i<4;i++){
            var m=party[i];
            int side=i%2==0?1:-1;
            float sideDist=i<2?2.1f:4.7f;
            float forward=i<2?2.7f:5.72f;
            if(intro){forward=i<2?2.55f:4.5f;sideDist=i<2?2.05f:4.42f;}
            if(home&&i==0){sideDist=0;forward=2.94f;}
            var rhythm=strides[i];rhythm.Tick(speed,dt);
            var pos=center+yaw*V(side*sideDist+rhythm.side,0,forward+rhythm.lead);
            float turn=intro?180+side*25:home?180:(i==0&&act==Act.Fire?-27:0);
            if(act==Act.Ride){
                float enter=SmoothStep(0,1,t/1.76f);
                turn=Lerp((180+side*25),side==1?360:0,enter);
            }
            if(act==Act.Return)turn=side*156*SmoothStep(0,1,1-(z-9)/5);
            if(home)turn=side*Lerp(156,180,SmoothStep(0,1,t/.5f));
            m.root.SetPositionAndRotation(pos,yaw*Quaternion.Euler(0,turn+rhythm.lean,0));
            float gesture=0;
            if(i==0){
                if(act==Act.Kiss)gesture=SmoothStep(0,1,(t-.82f)/.72f)*(1-SmoothStep(0,1,(t-2.27f)/1.2f));
                if(act==Act.Fire)gesture=-SmoothStep(0,1,t/1.05f)*(1-SmoothStep(0,1,(t-1.6f)/1.2f));
            }
            float look=i==0&&act==Act.Hint?-31:home||intro?0:Sin(rhythm.clock*.76f+i*1.9f)*8;
            m.rig.Pose(rhythm.phase,rhythm.effort,gesture,look,rhythm.lean);
        }
        world.lantern.localScale=V(1,.97f+.11f*Sin(Time.time*11),1);
    }
    void OnApplicationFocus(bool focus){if(!focus)seat?.Stop();}
    void OnApplicationPause(bool paused){if(paused)seat?.Stop();}
    void OnDestroy(){
        if(seat!=null){Application.onBeforeRender-=seat.ReadHead;seat.Stop();}
        if(xr!=null&&xr.activeLoader){xr.StopSubsystems();xr.DeinitializeLoader();}
    }
}


