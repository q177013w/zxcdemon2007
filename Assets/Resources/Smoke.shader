Shader "Steppe/Smoke" {
SubShader {
Tags {"Queue"="Transparent" "RenderType"="Transparent"}
Pass {
Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
struct app{ float4 vertex:POSITION; float2 uv:TEXCOORD0; float4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct io{float4 pos:SV_POSITION;float4 c:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO};
io vert(app v){
 io o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.c=v.c;return o;
}
float4 frag(io i):SV_Target{
 return float4(i.c.rgb,i.c.a*(1-smoothstep(.03,.46,length(i.uv-.5))));
}
ENDCG
}
}
}
