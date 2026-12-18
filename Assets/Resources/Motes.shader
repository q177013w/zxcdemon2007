Shader "Steppe/Motes" {
SubShader{
Tags {"Queue"="Transparent+2" "RenderType"="Transparent" "DisableBatching"="True"}
Pass{
Blend SrcAlpha One
Cull Off ZWrite Off ZTest LEqual
CGPROGRAM
#pragma target 4.0
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Altai.cginc"
float _Sparse;
struct app{float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct io{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float time=_Time.y;float3 seed=v.vertex.xyz;float t=time*(.72+seed.z*.47)+seed.x*237;
 float3 base=unity_ObjectToWorld._m03_m13_m23;
 float3 p=base;float a=1;float size=.1;
 float night=twilight();
 float3 color=float3(1,.842,.51);
 if(v.uv.x<1.5){
    float2 drift=float2(time*(.28+seed.y*.32)+.64*sin(t),time*.153+.41*cos(t));
    float2 q=frac(seed.xz+(drift-base.xz)/28+.5)*28-14;
    p.xz=base.xz+q;
    float ground=height(p.xz);
    p.y=max(0,ground)+.35+2.55*seed.y+.31*sin(t*.71);
    float dist=length(q);
    a*=smoothstep(1.7,4.,dist)*(1-smoothstep(9.,13.9,dist));
    if(v.uv.x>.5){
       a*=night*(.23+.72*pow(.5+.5*sin(t*2.35),3));
       color=float3(1,.914,.36);size=.109+seed.x*.067;
       p.y-=.32;
    }else{
       size=.009+.022*v.normal.z;
       a*=.69*(1-night)*(.46+.49*sin(t*1.52))*smoothstep(.19,1.1,ground);
       if(seed.z<.48*_Sparse)a=0;
    }
 }else{
    float life=frac(time*(.39+.38*seed.y)+seed.x*109);
    p+=float3(.37*(seed.z-.5)+.78*life*life+.15*sin(t*3)*life,.18+life*(1.11+seed.y*1.33),.47*(seed.x-.5)+.13*sin(t*3.1));
    color=float3(1,.331+.42*seed.x,.047);
    a=1.5*(1-life);size=.012+.027*seed.y;
 }
 float2 uv=v.normal.xy;o.uv=uv;
 float3 delta=mul((float3x3)UNITY_MATRIX_I_V,float3(uv*size,0));
 o.pos=UnityWorldToClipPos(p+delta);o.c=float4(color,saturate(a));return o;
}
float4 frag(io i):SV_Target{
 float r=dot(i.uv,i.uv);
 return float4(i.c.rgb,i.c.a*(exp(-r*36)+.18*exp(-r*4)));
}
ENDCG
}
}
}
