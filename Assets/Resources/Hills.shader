Shader "Steppe/Hills" {
SubShader {
Tags {"RenderType"="Opaque" "Queue"="Geometry+4"}
Pass {
Tags {"LightMode"="ForwardBase"}
Cull Off ZWrite On ZTest LEqual Blend Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 4.0
#pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
#pragma multi_compile_instancing
#include "Altai.cginc"
#include "AutoLight.cginc"
struct app{float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
struct io{float4 pos:SV_POSITION;float3 world:TEXCOORD0;float4 map:TEXCOORD1;float3 normal:TEXCOORD2;SHADOW_COORDS(3) UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
 float4 a=earth(p.xz);float h=elev(a);
 p.y=max(0,h);o.world=p;
 o.map=float4(h,a.b,a.a,0);o.normal=slope(p.xz,2.5);
 v.vertex.xyz=mul(unity_WorldToObject,float4(p,1)).xyz;
 o.pos=UnityWorldToClipPos(p);
 TRANSFER_SHADOW(o)
 return o;
}
float4 _Embers;
sampler2D _BankMap;
float4x4 _BankVP;
float _BankStrength;
float3 lake(float2 p,float3 eye,float dist,float depth){
 float fade=saturate(30./dist);
 float time=_Time.y*.52;
 float2 q=float2(p.x+.21*p.y,p.y);
 float wave=valueNoise(q*float2(1.33,5.6)+time)+.43*valueNoise(q*float2(4,17)-time*1.7);
 float rip=valueNoise(q*float2(.73,2.)-time);
 float rings=0;
 if(dist<14){
   [unroll] for(int k=0;k<4;k++){
     float4 drop=_HoofRipples[k];
     float age=_Time.y-drop.z;
     float f=length(p-drop.xy)-age*1.46;
     rings+=drop.w*exp(-abs(f)*9)*sin(f*36)*saturate(1-age*.79);
   }
 }
 float2 micro=float2((rip-.51)*.092,(wave-.715)*.133)*(.46+.86*fade)*(.72+.38*_Gust);
 float3 n=normalize(float3(micro.x,1,micro.y+rings*.08));
 float3 ref=reflect(eye,n);ref.y=max(.008,ref.y);
 float3 reflection=heavens(ref);
 float4 clipPos=mul(_BankVP,float4(p.x,0,p.y,1));
 if(_BankStrength>.01 && clipPos.w>0){
    float2 uv=.5+.5*clipPos.xy/clipPos.w;
    float edge=1-smoothstep(.392,.493,max(abs(uv.x-.5),abs(uv.y-.5)));
    uv+=micro*float2(.059,.329)*lerp(.4,1,fade)+rings*.005;
    float4 bank=tex2Dlod(_BankMap,float4(uv,0,0));
    reflection=lerp(reflection,bank.rgb,edge*bank.a*_BankStrength*.94);
 }
 float3 deep=lerp(float3(.111,.294,.311),float3(.056,.118,.218),twilight());
 float3 shallow=lit(float3(.365,.396,.311),0);
 float3 water=lerp(shallow,deep,saturate(depth*.83));
 float fres=pow(1-saturate(-dot(eye,n)),3);
 float sun=pow(saturate(dot(SOL,ref)),2220)*(1-smoothstep(.52,.67,_Dusk));
 float moon=pow(saturate(dot(normalize(LUNA),ref)),650)*twilight();
 float3 color=lerp(water,reflection*(.76+.11*wave),.32+.62*fres);
 color=lerp(lit(float3(.467,.379,.276),0),color,smoothstep(.001,.158,depth));
 color+=sun*float3(1,.74,.34)*(.29+.78*fade)+float3(.52,.73,.96)*moon*.72;
 float edgeWave=.068+.038*sin(time*2.7+.065*p.x)+.041*(wave-.74);
 color+=.109*(1-.63*twilight())*(1-smoothstep(.003,.051,abs(depth-edgeWave)))+.17*abs(rings);
 return color;
}
float4 frag(io i):SV_Target {
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 w=i.world;
 float3 view=w-_WorldSpaceCameraPos;
 float dist=length(view);
 float3 d=view/max(.01,dist);
 float2 p=w.xz;
 float4 a=i.map;
 float h=a.x;
 float3 n=normalize(i.normal);
 float3 c;
 if(h<0){
    c=lake(p,d,dist,-h);
 }else{
    float rough=valueNoise(p*.149)+.33*valueNoise(p*.72);
    float wet=a.y+.28*(rough-.664);
    float3 sand=tex2D(_Field,textile(p*.247)).rgb;
    float3 fiber=tex2D(_Field,textile(p*.42)+float2(.5,0)).rgb;
    float3 base=meadow(wet,h,p);
    float dirt=(1-smoothstep(5,15,length(p-float2(0,2))))*.86;
    dirt=max(dirt,1-smoothstep(.01,.65,h));
    float3 meadowTex=base*(.584+.84*fiber.r);
    float cover=smoothstep(.4,1.7,h)*smoothstep(4,13,length(p-float2(0,2)));
    meadowTex*=lerp(1, .77+.28*fiber.g+.11*valueNoise(p*float2(7.5,2.1)),cover*(1-smoothstep(14,48,dist)));
    c=lerp(meadowTex,sand*float3(.96,.887,.855),dirt);
    c*=.735+.39*rough;
    float3 light=incident(n,a.z,d);
    float ao=shade(p);
    c*=light*min(ao+.07*(1-ao)*(rough-.4),lerp(.55,1,SHADOW_ATTENUATION(i)));
    float swathe=valueNoise(p*.033+.004*_Time.y);
    c*=.802+.302*swathe;
    c+=base*float3(.5,.32,.13)*pow(saturate(dot(SOL,d)),11)*a.z;
    float flicker=sin(dot(p,float2(.135,.098))-_Time.y*1.94+2.72*rough);
    c*=cloudCover(p)*(.99+.043*flicker*_Gust);
    float rock=smoothstep(.115,.248,1-n.y)*smoothstep(29,82,h);
    c=lerp(c,float3(.36,.29,.26)*light*(.63+.5*rough),rock);
    c=lit(c*lerp(1,1.12,smoothstep(25,84,dist)),a.z*.23);
    float3 fromFire=w-_Embers.xyz;
    c+=_Embers.w*float3(1,.31,.05)*exp(-dot(fromFire,fromFire)*.392);
    float veil=saturate((22.-h)*.069)*smoothstep(53,361,dist)*(.5+.5*swathe);
    c=lerp(c,lerp(float3(.81,.623,.45),float3(.416,.412,.616),twilight()),veil*(.096+.28*twilight()));
 }
 return float4(mist(c,dist,d),1);
}
ENDCG
}
}
}
