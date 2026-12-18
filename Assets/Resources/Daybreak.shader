Shader "Steppe/Daybreak" {
SubShader {
Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
Cull Off ZWrite Off
Pass {
CGPROGRAM
#pragma target 4.0
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Altai.cginc"
struct app { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct io { float4 pos : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
io vert(app i){
 io o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(i.vertex);o.d=i.vertex.xyz;return o;
}
float4 frag(io i):SV_Target {UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);return float4(heavens(normalize(i.d)),1);}
ENDCG
}
}
}
