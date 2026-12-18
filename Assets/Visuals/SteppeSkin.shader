Shader "Steppe/Hide and silk" {
Properties {
 _Hide("Hide, mane, leather, brocade",2D)="white"{}
 _Head("Faces",2D)="white"{}
 _Land("Felt and armour",2D)="white"{}
 _Coat("Coat",Color)=(.53,.25,.13,1)
 _Cloth("Cloth",Color)=(.54,.06,.04,1)
 _Sheen("Gloss",Range(0,1))=.3
}
SubShader {
Tags {"RenderType"="Opaque"}
LOD 250
CGPROGRAM
#pragma surface surf Standard fullforwardshadows vertex:vert addshadow
#pragma target 4.0
#pragma multi_compile_instancing
sampler2D _Hide,_Head,_Land;
half4 _Coat,_Cloth;
half _Sheen;
struct Input {float4 col; float3 rest; float2 st;};
void vert(inout appdata_full v,out Input o){
 UNITY_INITIALIZE_OUTPUT(Input,o);
 o.col=v.color; o.rest=v.texcoord.xyz; o.st=v.texcoord1.xy;
}
float2 tile(float2 st,float2 corner){
 float2 m=1-abs(frac(st*.5)*2-1);
 return corner+.009+.482*m;
}
void surf(Input IN,inout SurfaceOutputStandard o){
 float3 p=IN.rest;
 float2 st=IN.st;
 float k=round(IN.col.a*255);
 float3 c=IN.col.rgb;
 float2 q=float2(p.x+.761*p.z,p.y+.13*p.z);
 half gloss=_Sheen;
 half metal=0;
 if(k==5){
    float3 f=tex2D(_Hide,tile(q*1.07,float2(0,.5))).rgb;
    float3 sheen=tex2D(_Hide,tile(q*3.1,float2(0,.5))).rgb;
    float tone=.58+.98*f.r+.34*sheen.r;
    float sock=smoothstep(.22,.91,p.y);
    float muzzle=1-smoothstep(1.38,1.58,p.z);
    float blaze=(1-smoothstep(.007,.03,abs(p.x+.006*sin(45*p.y))))*smoothstep(1.28,1.39,p.z)*smoothstep(1.72,1.83,p.y);
    c*=lerp(float3(.083,.055,.047),_Coat.rgb*tone,sock*muzzle);
    c=lerp(c,float3(.78,.68,.57),blaze*.91);
    gloss=.27+.15*f.r;
 }else if(k==1){
    float3 fur=tex2D(_Hide,tile(q*1.68,float2(.5,.5))).rgb;
    c*=.096+fur*1.16;
    gloss=.2;
 }else if(k==2 || k==6){
    float3 leather=tex2D(_Hide,tile(q*2.7,float2(0,0))).rgb;
    c*=.59+leather.r;
    gloss=k==6?.52:.32;
    metal=k==6?.57:0;
 }else if(k==3){
    float3 silk=tex2D(_Hide,tile(st,float2(.5,0))).rgb;
    float3 cloth=_Cloth.rgb*(.54+silk.r*.97);
    c*=lerp(cloth,float3(.95,.655,.24),saturate((silk.g-.097)*2.07));
    gloss=.23+.37*silk.g;
 }else if(k==4){
    c*=tex2D(_Land,tile(st,float2(.5,.5))).rgb;
    metal=.38;gloss=.41;
 }else if(k==7){
    gloss=.73;
 }else if(k==8){
    o.Emission=c*1.68;
 }else if(k>=9){
    float2 off=float2(fmod(k-9,2),1-floor((k-9)/2))*.5;
    float3 face=tex2D(_Head,off+.5*clamp(st,.007,.993)).rgb;
    c*=lerp(float3(.33,.19,.124),face,smoothstep(.014,.059,p.z));
    gloss=.19;
 }else{
    c*=.69+.51*tex2D(_Land,tile(q*2.1,float2(0,.5))).r;
 }
 o.Albedo=c;
 o.Smoothness=gloss;o.Metallic=metal;
}
ENDCG
}
Fallback "Diffuse"
}
