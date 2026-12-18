Shader "Steppe/Mounted" {
Properties {
 _Hide("Coat and leather",2D)="white"{}
 _Silk("Brocade",2D)="white"{}
 _Face("Face",2D)="white"{}
 _Hair("Hair",2D)="white"{}
 _Horse("Horse",Color)=(.53,.25,.13,1)
 _Cloth("Tunic",Color)=(.54,.06,.04,1)
}
SubShader {
Tags {"RenderType"="Opaque"}
Cull Off
CGPROGRAM
#pragma surface surf Standard fullforwardshadows vertex:vert addshadow
#pragma target 4.0
#pragma multi_compile_instancing
sampler2D _Hide,_Silk,_Face,_Hair;
half4 _Horse,_Cloth;
struct Input {float4 col; float3 rest; float2 st; float4 info;};
void vert(inout appdata_full v,out Input o){
 UNITY_INITIALIZE_OUTPUT(Input,o);
 o.col=v.color; o.rest=v.texcoord.xyz; o.st=v.texcoord1.xy; o.info=v.texcoord2;
}
float2 tile(float2 st,float2 corner){
 float2 m=1-abs(frac(st*.5)*2-1);
 return corner+.009+.482*m;
}
void surf(Input IN,inout SurfaceOutputStandard o){
 float3 p=IN.rest;
 float2 q=float2(p.x+.73*p.z,p.y+.13*p.z);
 half4 a=IN.info;
 half3 c=IN.col.rgb;
 if(a.w>.5){
   half3 h=tex2D(_Hair,IN.st).rgb;
   half3 f=tex2D(_Face,IN.st).rgb;
   c=a.w>1.5?h:f;
   o.Albedo=c*(a.w>1.5?.78:.54);
   o.Emission=c*(a.w>1.5?.18:.41);
   o.Smoothness=.135;
 }else{
   float r=tex2D(_Hide,tile(q*3.1,float2(0,0))).r;
   float3 fur=tex2D(_Hide,tile(q*1.35,float2(0,.5))).rgb;
   float3 silk=tex2D(_Silk,tile(q*2.7,float2(0,.5))).rgb;
   float3 cloth=_Cloth.rgb*(.64+.81*silk.g);
   cloth=lerp(cloth,float3(.96,.69,.32),saturate((silk.r-.395)*1.6));
   c*=lerp(lerp(.745+.71*r,_Horse.rgb*(.55+1.09*fur.r),a.y),cloth,a.z);
   float ao=IN.st.x;
   float3 gold=float3(.94,.666,.277)*(.75+.62*r)*ao;
   float3 steel=float3(.265,.329,.396)*(.64+.82*r)*ao;
   float3 leather=float3(.24,.116,.077)*(.67+.76*r)*ao;
   float X=abs(p.x);
   float h=p.y;
   float z=p.z;
   int slot=round(-a.w);
   float3 clothBase=cloth*ao;
   float filigree=abs(sin((p.x+.44*z)*83.0));
   if(slot==1){
      float y=(h-1.57)/1.082;
      float diag=abs(y-.461-p.x*.35);
      c=clothBase;
      if(X>.19+.065*(y-.34) || y<.22){c=leather;a.x=.08;}
      if(y>.512&&X>.10 || X>.214-.12*(y-.36)&&y>.32){c=steel;a.x=.55;}
      if(diag<.034&&z>.07&&X<.22){c=leather;a.x=.21;}
      if((abs(y-.179)<.007+.004*filigree)||(abs(y-.216)<.005)||(abs(y-.563)<.005&&X>.1)||(abs(diag-.029)<.004&&z>.07&&X<.22)||(X>.203&&abs(y-.35)<.008)){
         c=gold;a.x=.68;
      }
   }
   if(slot==2){
      float y=(h-2.139)/1.62;
      float u=abs(p.x-.0168);
      if(p.x<.566 && y<.144-.026*saturate(1-u*9)){
         c=steel;a.x=.46;
         if(y>.063||y<-.145){c=clothBase;a.x=.1;}
         if(abs(y+.203)<.034 || (X>.292&&y<-.089)){c=leather;a.x=.06;}
         float crest=length(float2(p.x-.068,h-2.038));
         if((abs(y+.20)<.006+.008*filigree || abs(y+.23)<.004||abs(y+.17)<.005||abs(y-.058)<.006 || u<.009&&y<.064||crest<.064&&z>.085)&&X<.468){c=gold;a.x=.66;}
      }
      if(y>.121&&y<.35&&u<.188){
         if(y>.259&&y<.266 || u<.011&&y>.208&&z>.08 || u<.01&&y>.268){c=gold;a.x=.65;}
         if(y<.251&&z>.076&&u<.091){
           float brow=abs(y-.225-u*.09);
           if(u>.019&&u<.069&&brow<.0038)c=leather*.47;
           float2 eye=float2((u-.038)/.016,(y-.217)/.0048);
           if(length(eye)<1.0)c=float3(.54,.387,.26)*ao;
           if(length(eye*float2(2.15,1))<.96)c=float3(.056,.026,.015);
           if(abs(y-.166+.21*u)<.006*(1-smoothstep(.03,.065,u)))c=leather*.49;
         }
      }
   }
   if(slot==3){
      float y=h/1.51-.922;
      float rawZ=(z-.086)/1.68;
      if(y>.12&&rawZ<.244&&rawZ>-.25){
         if(abs(y-.27)<.005 || abs(y-.293)<.004 || abs(y-.564)<.004 || abs(y-.136)<.004 || abs(y-.754)<.006 || y>.753&&X<.008){c=gold;a.x=.64;}
      }
      if(y<.105 && rawZ<.25 && rawZ>-.396 && y>-.19){
         if(X>.29 && (abs(y+.06)<.005 || abs(y-.073)<.004) || abs(y+.14)<.006 && rawZ<.084&&X>.265){c=gold;a.x=.48;}
      }
      if(rawZ>.296&&y<0&&abs(y+.179-1.12*X*X)<.005&&y>-.208){c=gold;a.x=.48;}
      if(rawZ>.758&&abs(y-.104-.19*(rawZ-.83))<.004){c=gold;a.x=.51;}
      if(rawZ>.72&&rawZ<.831&&X>.083){
         float lens=length(float2(y-.213,(rawZ-.788)*.75));
         if(lens<.012){c=float3(.036,.024,.021);a.x=.19;}
         if(length(float2(y-.217,rawZ-.793))<.0026)c=float3(.72,.67,.55);
      }
   }
   if(slot==5){
      c=float3(.584,.069,.056)*(.63+.84*silk.g)*ao;

      float2 d=p.xy-float2(.328,3.019);
      float len=length(d);
      float angle=atan2(d.y,d.x);
      float sun=max(1-smoothstep(.071,.077,len),1-smoothstep(.003,.008,abs(len-.095)));
      sun=max(sun,(1-smoothstep(.12,.16,len))*(smoothstep(.096,.109,len))*smoothstep(.09,.44,cos(angle*16)));
      c=lerp(c,float3(.96,.74,.34),sun);
   }
   o.Albedo=c;
   o.Metallic=a.x*.83;
   o.Smoothness=.223+.43*a.x+a.y*.071;
 }
}
ENDCG
}
Fallback "Diffuse"
}
