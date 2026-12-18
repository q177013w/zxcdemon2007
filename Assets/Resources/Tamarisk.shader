Shader "Steppe/Tamarisk" {
Properties { _Sprig ("Elm leaf cluster",2D)="white"{} }
SubShader {
Tags {"RenderType"="Opaque" "DisableBatching"="True"}
Cull Off ZWrite On ZTest LEqual Blend Off
Pass {
Tags {"LightMode"="ForwardBase"}
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 4.0
#pragma multi_compile_instancing
#include "Altai.cginc"
sampler2D _Sprig;
struct app{ float4 vertex:POSITION; float3 normal:NORMAL; float2 sway:TEXCOORD0; float4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct io{float4 pos:SV_POSITION;float3 c:COLOR; float3 world:TEXCOORD0;float3 twig:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
 float foliage=step(.97,v.c.a);
 o.twig=float3(v.sway,foliage);
 float wind=lerp(v.sway.x,.044+.087*v.sway.y,foliage);
 p.x+=wind*_PrairieWind*(.72+.57*_Gust)*(sin(p.z*.946+p.x*.72-2.28*_Time.y)*.71+.28*sin(p.z*1.41-_Time.y*4));
 float3 n=UnityObjectToWorldNormal(v.normal);
 float3 d=normalize(p-_WorldSpaceCameraPos);
 float direct=saturate(dot(n,SOL));
 float rim=pow(saturate(dot(SOL,d)),9)*v.c.a;
 direct=lerp(direct,.13+.74*abs(dot(n,SOL)),foliage);
 float illum=earth(p.xz).a;
 float3 light=float3(.476,.496,.56)*(.87+.22*n.y)+illum*float3(1,.79,.53)*(.12+direct*.83+rim*.32);
 o.c=v.c.rgb*light+float3(.097,.064,.008)*rim*illum;
 o.c=lit(o.c*cloudCover(p.xz),rim*.4);
 o.pos=UnityWorldToClipPos(p);
 o.world=p;
 return o;
}
float4 frag(io i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 view=i.world-_WorldSpaceCameraPos;
 float3 col=i.c;
 if(i.twig.z>.95){
    float4 sprig=tex2Dbias(_Sprig,float4(i.twig.xy,0,-.52));
    float lod=smoothstep(52,163,length(view));
    clip(sprig.a-lerp(.43,.16,lod));
    float tone=sprig.r/max(.04,sprig.a);
    col*=.45+.78*tone;
 }else{
    
    float2 bark=float2(i.world.x+i.world.z*.79,i.world.y*.24);
    col*=.67+.42*valueNoise(bark*14)+.26*valueNoise(bark*47);
 }
 return float4(mist(col,length(view),normalize(view)),1);
}
ENDCG
}

}
}
