Shader "Steppe/Caption" {
Properties { [PerRendererData] _MainTex ("Texture", 2D) = "white" {} }
SubShader {
Tags {"Queue"="Overlay" "RenderType"="Transparent" "IgnoreProjector"="True"}
Cull Off Lighting Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
struct app { float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct v2f { float4 p:SV_POSITION; fixed4 c:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
sampler2D _MainTex;
fixed4 _TextureSampleAdd;
v2f vert(app v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.p=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.c=v.color;return o; }
fixed4 frag(v2f i):SV_Target {return i.c*(tex2D(_MainTex,i.uv)+_TextureSampleAdd);}
ENDCG
}
}
}
