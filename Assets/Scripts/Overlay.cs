using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using static Geo;
public class Overlay {
    Transform canvas,card;
    Text label,line,debug,reticle;
    Font font;
    RawImage face;
    Image curtain,edge;
    Material mat;
    public Overlay(Seat seat){
        font=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},36);
        if(!font)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        mat=new Material(Resources.Load<Shader>("Caption"));
        canvas=new GameObject("Субтитры",typeof(RectTransform),typeof(Canvas)).transform;
        canvas.SetParent(seat.eye,false);
        canvas.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace;
        canvas.GetComponent<Canvas>().sortingOrder=100;
        canvas.localPosition=V(0,0,1.65f);
        canvas.localScale=Vector3.one*(seat.vr?.0023f:.0018f);
        var bg=Make<Image>(canvas,0,-389,1032,164);bg.color=new Color(.037f,.052f,.064f,.91f);
        card=bg.transform;
        edge=Make<Image>(card,-513,0,6,164);edge.color=new Color(1,.69f,.31f);
        face=Make<RawImage>(card,-428,0,146,146);
        label=Words(card,0,44,28,new Color(1,.75f,.39f));
        line=Words(card,0,-18,35,new Color(1,.97f,.88f));
        debug=Words(canvas,0,406,26,Color.white);
        reticle=Words(canvas,0,0,39,Color.white);reticle.alignment=TextAnchor.MiddleCenter;
        curtain=Make<Image>(canvas,0,0,7000,7000);Fade(0);
    }
    T Make<T>(Transform parent,float x,float y,float w,float h) where T:Graphic{
        var rt=new GameObject(typeof(T).Name,typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent,false);rt.sizeDelta=new Vector2(w,h);rt.anchoredPosition=new Vector2(x,y);
        var elem=rt.gameObject.AddComponent<T>();elem.material=mat;elem.raycastTarget=false;return elem;
    }
    Text Words(Transform parent,float x,float y,int size,Color color){
        var t=Make<Text>(parent,x,y,1024,99);t.font=font;t.fontSize=size;
        t.alignment=TextAnchor.MiddleLeft;t.color=color;t.supportRichText=false;t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }
    public void Say(string title,string body,int portrait=-1,bool cold=false){
        face.enabled=portrait>=0;
        if(face.enabled)face.texture=Resources.Load<Texture2D>("Icon"+(portrait+1));
        foreach(var t in new[]{label,line}){
            var rect=t.rectTransform;
            rect.sizeDelta=new Vector2(face.enabled?817:965,99);
            rect.anchoredPosition=new Vector2(face.enabled?83:3,t==label?47:-18);
        }
        label.color=edge.color=cold?new Color(.39f,.89f,1):new Color(1,.74f,.38f);
        label.text=title;line.text=body;
    }
    public void Aim(bool active,bool ice,float draw,Vector2 offset){
        reticle.text=active?(draw>.18f?"◎":"·"):"";
        reticle.color=ice?Color.cyan:new Color(1,.86f,.45f);
        reticle.rectTransform.anchoredPosition=offset;
    }
    public void Status(Seat s,float speed,string warning){
        debug.text=warning.Length>0?warning:s.diagnose?
            $"MOZA {(s.available?"✓":"—")}   Руль {s.steer:F2}   Газ {s.gas:F2}   Тормоз {s.brake:F2}   {speed:F1} м/с\n"+
            $"2-DOF {(s.live?"ВКЛ":"ТЕСТ")}    Тангаж {s.pitch:F1}°    Крен {s.roll:F1}°    Руки {(s.vr?(s.tracked?"✓":"—"):"ПК")}"
            :s.live?"2-DOF   •   ВКЛ     F9   СТОП":"";
    }
    public void Fade(float a){curtain.enabled=a>0;curtain.color=new Color(0,0,0,Clamp01(a));}
}

public class Sound {
    AudioSource voice,fx,breeze,hooves,song;
    AudioClip glint,crack;
    Dictionary<string,AudioClip> clips=new();
    public Sound(Transform root){
        voice=root.gameObject.AddComponent<AudioSource>();fx=root.gameObject.AddComponent<AudioSource>();
        breeze=root.gameObject.AddComponent<AudioSource>();
        glint=Make(.8f,672,4,.055f);
        crack=Make(.53f,140,9,.78f);
        AudioSource Track(string key){
            var source=root.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;source.loop=true;source.spatialBlend=0;source.volume=0;
            source.clip=Resources.Load<AudioClip>("Sound/"+key);
            if(!source.clip)Debug.LogError("Missing recording: "+key);
            return source;
        }
        hooves=Track("Gallop");song=Track("Jangar");
        breeze.clip=Make(4,0,0,.68f);breeze.loop=true;breeze.volume=.085f;breeze.Play();
    }
    AudioClip Make(float len,float hz,float decay,float noise){
        var rng=new System.Random(500);
        float[] data=new float[(int)(len*24000)];
        float w=0;
        for(int i=0;i<data.Length;i++){
            float t=i/24000f,a=t*2*PI*hz;
            w=Lerp(w,(float)rng.NextDouble()*2-1,hz==0?.014f:.41f);
            data[i]=(w*noise+(.47f*Sin(a)+.21f*Sin(2.003f*a)+.14f*Sin(3.008f*a))*(1-noise))*Exp(-decay*t)*Min(t*520,1)*Min((len-t)*100,1);
        }
        var c=AudioClip.Create("Степь",data.Length,1,24000,false);c.SetData(data,0);return c;
    }
    public IEnumerator Load(){
        foreach(string key in new[]{"khan1","khan2","hint","final","thought"}){
            string path=Path.Combine(Application.streamingAssetsPath,"Voice",key+".wav");
            if(!File.Exists(path))continue;
            using var req=UnityWebRequestMultimedia.GetAudioClip(new System.Uri(path).AbsoluteUri,AudioType.WAV);
            yield return req.SendWebRequest();
            if(req.result==UnityWebRequest.Result.Success)clips[key]=DownloadHandlerAudioClip.GetContent(req);
            else Debug.LogWarning(path+" "+req.error);
        }
    }
    public float Talk(string key,float seconds){
        voice.Stop();
        if(clips.TryGetValue(key,out var clip)&&clip){voice.clip=clip;voice.Play();return Max(seconds,clip.length+.3f);}
        return seconds;
    }
    public void ResetRide(){
        hooves.Stop();song.Stop();hooves.volume=song.volume=0;
    }
    public void BeginSong(float start){
        if(!song.clip)return;
        song.Stop();song.volume=0;
        song.time=Clamp(start,0,Max(0,song.clip.length-1));song.Play();
    }
    public void Mix(float speed,float cadence,bool music,float gallopVolume,float songVolume,float dt){
        float duck=voice.isPlaying?.31f:1f;
        float rate=Clamp01(speed/8);
        float gain=SmoothStep(0,1,speed/3.5f);
        if(hooves.clip && speed>.22f && !hooves.isPlaying)hooves.Play();
        // Nine strides from the original recording, matched to Seat.Motion.
        hooves.pitch=Clamp((5+8*rate)*cadence*4.178254f/(9*2*PI),.56f,1.31f);
        hooves.volume=MoveTowards(hooves.volume,gallopVolume*gain*Lerp(.54f,1,rate)*Sqrt(duck),dt*3.1f);
        if(speed<=.22f&&hooves.volume<=0&&hooves.isPlaying)hooves.Stop();
        song.volume=MoveTowards(song.volume,music?songVolume*duck:0,dt*(music?(voice.isPlaying?1.3f:.46f):.22f));
        if(!music&&song.volume<=0&&song.isPlaying)song.Stop();
    }
    public void Status(){
        Debug.Log($"AUDIO hoof={hooves.isPlaying} gain={hooves.volume:F2} rate={hooves.pitch:F2} song={song.isPlaying} sec={song.time:F2} gain={song.volume:F2}");
    }
    public void Cue(int id,float pitch=1){
        fx.pitch=pitch;fx.PlayOneShot(id==1?glint:crack,.44f);
    }
}
