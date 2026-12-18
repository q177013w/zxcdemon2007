#ifndef OPEN_STEPPE_LIGHT
#define OPEN_STEPPE_LIGHT
#include "UnityCG.cginc"
sampler2D _AtlasLand,_Clouds,_Field;
sampler2D _TreeShade;
float4 _ShadowArea;
float shade(float2 p){
 float2 uv=p*_ShadowArea.z+_ShadowArea.xy;
 float m=max(abs(uv.x-.5),abs(uv.y-.5));
 return 1-tex2Dlod(_TreeShade,float4(uv,0,0)).r*_ShadowArea.w*(1-smoothstep(.35,.47,m));
}
float _PrairieWind;
float2 atlas(float2 uv){return uv/6144.+.500244140625;}
float4 earth(float2 uv){return tex2Dlod(_AtlasLand,float4(atlas(uv),0,0));}
float elev(float4 data){return data.r*255.+data.g-16.;}
float height(float2 p){return elev(earth(p));}
float hash21(float2 p){
 float3 p3=frac(float3(p.xyx)*float3(.1031,.103,.0973));
 p3+=dot(p3,p3.yzx+33.33);
 return frac((p3.x+p3.y)*p3.z);
}
float valueNoise(float2 p){
 float2 i=floor(p);float2 u=frac(p);
 u=u*u*(3-2*u);
 return lerp(lerp(hash21(i),hash21(i+float2(1,0)),u.x),lerp(hash21(i+float2(0,1)),hash21(i+float2(1,1)),u.x),u.y);
}
float2 textile(float2 uv){return .006+.488*(1-abs(frac(uv*.5)*2-1));}
float _Dusk, _Gust;
float4 _RiderXZ, _HoofRipples[4];
float3 sunlight(){return normalize(float3(-.246-.10*_Dusk,.077-.152*_Dusk,.966));}
#define SOL sunlight()
static const float3 LUNA=float3(.390,.407,.826);
float twilight(){return smoothstep(.34,.99,_Dusk);}
float cloudCover(float2 p){
 float2 uv=p*float2(.0046,.0072)-_Time.y*float2(.018,.007);
 return .62+.38*smoothstep(.15,.83,valueNoise(uv)+.23*valueNoise(uv*2.7+.17));
}
float3 lit(float3 col,float glow){
 float night=twilight();
 float l=dot(col,float3(.25,.65,.1));
 float3 cool=lerp(col,l.xxx,.42)*float3(.346,.484,.805)+float3(.012,.024,.054);
 float3 warm=col*float3(1,.795,.771)+float3(.076,.03,.054)*(glow+.2);
 return lerp(lerp(col,warm,smoothstep(.02,.53,_Dusk)),cool,night);
}
float stars(float3 d){
 float2 p=d.xz*(287./(d.y+.66));
 float2 id=floor(p);
 float seed=hash21(id);
 float2 local=frac(p)-.2-.60*float2(frac(seed*137.1),frac(seed*52.5));
 float pointStar=saturate(1-length(local)/(.118+.13*frac(seed*325.1)));
 return pointStar*smoothstep(.977,.999,seed)*smoothstep(.07,.31,d.y);
}
float3 heavens(float3 d){
 // A single, monotone cylindrical panorama. The overlap is away from the sun.
 // Never reverse the direction of the texture or clamp a long strip to one pixel.
 float az=atan2(d.x,d.z)+.2495;
 float elevation=asin(clamp(d.y,-.99999,.99999));
 const float period=.902;
 float u=.316+period*az/6.2831853;
 float v=.243+.488*elevation;
 u+=.012*sin(.012*_Time.y*_PrairieWind+2*v)*smoothstep(.27,.58,v);
 u=frac((u-.005)/period)*period+.005;
 float a=clamp(v,.207,.995);
 float3 c=tex2Dlod(_Clouds,float4(u,a,0,0)).rgb;
 if(u<.096){
    float3 end=tex2Dlod(_Clouds,float4(min(.996,u+period),a,0,0)).rgb;
    c=lerp(end,c,smoothstep(.005,.093,u));
 }
 float daylight=saturate(dot(d,SOL));
 float halo=pow(daylight,82);
 c=lerp(c,c*float3(.73,.88,1.04),saturate(.6-daylight));
 float zenith=smoothstep(.86,1.435,elevation);
 c=lerp(c,float3(.135,.249,.414),zenith);
 float dusk=smoothstep(0,.69,_Dusk);
 float night=twilight();
 float3 gradient=lerp(float3(.45,.288,.391),float3(.043,.106,.236),smoothstep(.02,.61,d.y));
 float3 lastLight=float3(.395,.116,.044)*pow(daylight,12)*exp(-9*max(0,d.y));
 float3 blueHour=lerp(gradient, c*float3(.216,.255,.46),.28)+lastLight;
 c=lerp(c,c*float3(.98,.61,.654)+float3(.069,.024,.121),dusk);
 c=lerp(c,blueHour,night);
 float sun=length(d-SOL);
 float clear=1-smoothstep(.47,.67,_Dusk);
 c+=clear*(halo*float3(.046,.029,.008)+float3(.26,.205,.117)*exp(-sun*33));
 c=lerp(c,float3(1.25,1.11,.86)-float3(0,.18,.42)*dusk,clear*(1-smoothstep(.011,.013,sun)));
 if(night>0 && d.y>0){
    float moon=length(d-normalize(LUNA));
    float glow=.25*exp(-moon*16)+.061*exp(-moon*4);
    c+=night*(float3(.68,.822,1)*glow+stars(d)*float3(.87,.86,.97));
    float crater=.878+.12*valueNoise(d.xy*319);
    c=lerp(c,float3(.946,.968,1)*crater,night*(1-smoothstep(.017,.0183,moon)));
 }
 c=lerp(c,lerp(float3(.49,.51,.575)+float3(.32,.092,.01)*daylight,float3(.34,.268,.37),night),saturate(.59-d.y*11));
 return c;
}
float3 mist(float3 c,float dist,float3 d){
 float s=saturate(dot(SOL,d));
 float3 haze=lerp(float3(.486,.519,.565),float3(.837,.541,.334),pow(s,4));
 haze=lerp(haze,haze*float3(.96,.62,.75),smoothstep(.04,.58,_Dusk));
 haze=lerp(haze,float3(.265,.252,.383),twilight());
 float fog=1-exp(-dist*(.00091+.00058*s));
 c=lerp(c,haze,fog);
 c+=(1-twilight())*float3(.225,.115,.033)*pow(s,28.)*(1-exp(-dist*.006));
 if(dist>1860)c=lerp(c,heavens(d),smoothstep(1860,2940,dist));
 return c;
}
float3 meadow(float wet,float h,float2 p){
 float spring=saturate((wet-.245)*2.1);
 float3 base=lerp(float3(.537,.354,.163),float3(.183,.301,.136),spring);
 base=lerp(base,float3(.43,.394,.174),smoothstep(.55,.81,wet));
 float foot=smoothstep(.04,1.41,h);
 return lerp(float3(.57,.438,.284),base,foot);
}
float3 incident(float3 n,float lum,float3 d){
 float direct=saturate(dot(n,SOL)*2.55+.41);
 return float3(.51,.514,.571)+float3(.942,.795,.516)*lum*direct;
}
float3 slope(float2 p,float step){
 return normalize(float3(height(p-float2(step,0))-height(p+float2(step,0)),2*step,height(p-float2(0,step))-height(p+float2(0,step))));
}
#endif
