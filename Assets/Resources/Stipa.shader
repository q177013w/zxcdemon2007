Shader "Steppe/Stipa" {
Properties { _Range ("Radius",Float)=22 _Near ("Inner",Float)=0 _Width ("Body",Float)=0 }
SubShader {
Tags {"RenderType"="Opaque" "Queue"="Geometry+6" "DisableBatching"="True"}
Pass {
Tags {"LightMode"="ForwardBase"}
Cull Off ZWrite On ZTest LEqual Blend Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 4.0
// The terrain's local shadow map is sampled in world space above the roots.
#pragma multi_compile_instancing
#include "Altai.cginc"

float _Range,_Near,_Width;
struct app{ float4 vertex:POSITION; float2 spread:TEXCOORD0; float4 hue:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct io{float4 pos:SV_POSITION;float3 color:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 float2 p=mul(unity_ObjectToWorld,float4(v.vertex.x,0,v.vertex.z,1)).xz;
 float r=hash21(p);
 p+=float2(r,frac(r*13.31))*.37;
 float4 info=earth(p);
 float h=elev(info);
 float3 view=float3(p.x,h,p.y)-_WorldSpaceCameraPos;
 float dist=length(view);
 #if defined(USING_STEREO_MATRICES)
 float3 both=(unity_StereoWorldSpaceCameraPos[0]+unity_StereoWorldSpaceCameraPos[1])*.5;
 dist=length(float3(p.x,h,p.y)-both);
 #endif
 float fade=1-smoothstep(_Range*.72,_Range,dist);
 fade*=smoothstep(_Near-7,_Near+2,dist);
 float cover=valueNoise(p*.21);
 float band=valueNoise(p*.043);
 fade*=smoothstep(.18,.84,h)*smoothstep(3,12,length(p-float2(0,2)));
 float wet=info.b+.23*(cover-.48);
 float lengthScale=fade*(.46+.7*cover+.43*band)*(.69+.44*wet+.14*r);
 bool petals=v.hue.a>.98;
 if(petals)lengthScale*=smoothstep(.52,.75,.66*band+.34*cover+.12*r);
 float y=v.vertex.y*lengthScale;
 float t=_Time.y*_PrairieWind;
 float bend=sin(dot(p,float2(.71,.372))-2.28*t+.26*sin(t+p.y))*.46+sin(dot(p,float2(1.48,.57))-3.2*t)*.22;
 float gust=.5+.5*sin(p.x*.232+p.y*.121-1.6*t+.42*sin(p.y*.23-.22*t));
 float sweep=(.28+bend+.2*r+.59*gust*_Gust)*_PrairieWind;
 float2 away=p-_RiderXZ.xy;
 float along=saturate(dot(-away,_RiderXZ.zw)*.446);
 float2 pressure=away+along*_RiderXZ.zw*2.24;
 float part=1-smoothstep(.29,.98,length(pressure));
 y*=1-.66*part;
 float2 offset=v.spread*min(1.24,lerp(lengthScale,sqrt(lengthScale),.74))+float2(.7,.25)*sweep*y*y;
 offset+=pressure*part*.64*saturate(y*15);
 float foot=lerp(-.078,-.024,saturate(y*14));
 float3 world=float3(p.x+offset.x,h+y+foot,p.y+offset.y);
 float3 dir=view/max(.01,dist);
 float sun=pow(saturate(dot(SOL,dir)),7);
 float3 color=meadow(wet,h,p);
 float value=.81+.32*r;
 color=lerp(color,float3(.752,.534,.223),.112*r+.17*band);
 color*=lerp(float3(.39,.425,.26),float3(1.22,1.26,1.08),v.hue.r);
 if(v.hue.a>.38)color=lerp(color,float3(.836,.736,.488),v.hue.g*.78);
 if(petals)color=v.hue.rgb;
 float3 light=float3(.59,.59,.65)+info.a*float3(.68,.579,.38);
 color*=value*light*(1+.13*bend+.11*(gust-.5)*_Gust);
 color+=float3(.269,.19,.085)*sun*info.a*(petals?.17:v.hue.r);
 color*=lerp(.14,1.,shade(p))*cloudCover(p);
 color=lerp(color,float3(.664,.496,.318),.0012*dist);
 o.color=lit(color,sun*.51);
 v.vertex.xyz=mul(unity_WorldToObject,float4(world,1)).xyz;
 o.pos=UnityWorldToClipPos(world);

 return o;
}
float4 frag(io i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 return float4(i.color,1);
}
ENDCG
}
}
}
