Shader "Steppe/Felt" {
Properties { _Tint ("Tint", Color)=(1,1,1,1) _Glow ("Glow",Float)=0 _Wind("Wind",Float)=0
 _Surface("Ground 1, felt 2, stone 3",Float)=0 _Earth("Steppe",2D)="white"{} }
SubShader {
Tags {"RenderType"="Opaque"}
Cull Off
CGPROGRAM
#pragma surface surf Standard fullforwardshadows vertex:vert addshadow
#pragma target 3.0
#pragma multi_compile_instancing
float _Wind, _Glow, _Surface;
sampler2D _Earth;
fixed4 _Tint;
struct Input { float4 color : COLOR; float3 wp; };
void vert(inout appdata_full v, out Input o) {
 UNITY_INITIALIZE_OUTPUT(Input,o);
 o.wp=v.vertex.xyz;
 float phase = dot(v.vertex.xz,float2(.48,.16))+_Time.y*1.8;
 v.vertex.x += _Wind*v.texcoord.x*(sin(phase)+0.4*sin(phase*3.1));
}
float2 mirrorUV(float2 uv){return .009+.482*(1-abs(frac(uv*.5)*2-1));}
void surf(Input IN, inout SurfaceOutputStandard o) {
 float3 q=floor(IN.wp*110);
 float n=frac(52.982*frac(dot(q,float3(.06711,.005837,.011))));
 half3 c=IN.color.rgb*_Tint.rgb*(.977+.039*n);
 if(_Surface==1) {
    float2 pos=IN.wp.xz;
    float t=pos.y*3.14159265/54;
    float lane=abs(pos.x-4.5*sin(t));
    float2 st=pos*float2(.618,36.0/108.0);
    float3 sand=tex2D(_Earth,mirrorUV(st)).rgb;
    float3 herbs=tex2D(_Earth,mirrorUV(st*1.5)+float2(.5,0)).rgb;
    float3 soil=lerp(sand,herbs,smoothstep(1.35,2.38,lane+(herbs.r-.43)*.91));
    float ao=.63+.43*tex2D(_Earth,mirrorUV(pos/9)).r;
    c=soil*(.37+c*.79)*ao;
 }else if(_Surface==2){
    float2 st=float2(atan2(IN.wp.x,IN.wp.z)*1.59, IN.wp.y*.63);
    c*=.39+.72*tex2D(_Earth,mirrorUV(st)+float2(0,.5)).rgb;
 }else if(_Surface==3){
    c*=.47+tex2D(_Earth,mirrorUV(IN.wp.xy+IN.wp.z*.74)).r;
 }else if(_Wind>0){
    c*=.71+.143*sin(IN.wp.x*.98+IN.wp.z*.39)+.052*sin(IN.wp.z*12.61);
 }
 o.Albedo=c;
 o.Smoothness=.12;
 o.Emission=c*(_Glow+IN.color.a*.83);
}
ENDCG
}
Fallback "Diffuse"
}
