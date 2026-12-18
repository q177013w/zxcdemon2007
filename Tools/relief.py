from pathlib import Path
import numpy as np
rng=np.random.default_rng(2781)
size=2048
w=np.arange(size,dtype='f')-size//2
x=w[None,:]*3;z=w[:,None]*3
def smooth(a):
 a=np.clip(a,0,1);return a*a*(3-2*a)
def noise(n,m=None):
 if m is None:m=n
 a=rng.uniform(-1,1,(m,n)).astype('f')
 def interp(a,n):
  t=w*(n/size)
  k=np.floor(t).astype(int); f=smooth(t-k.astype('f'))
  return a[:,k%n]*(1-f)+a[:,(k+1)%n]*f
 return interp(interp(a,n).T,m).T
N=[noise(i) for i in [6,12,24,48,96,192,384,768,1536]]
q,r,t,l,o,b,d,g,j=N
# A lake basin on the left of the camp, rills, patches of sand and banks. Higher ridges towards the north and south.
distance=np.sqrt(x*x+z*z)
edge=smooth((distance-230)/930)
macro=(.59*q+.33*r+.18*t+.087*l)
mass=smooth((noise(8,6)*.66+noise(17,9)*.26+noise(32,26)*.17+.12)/.77)
h=16+edge*macro*32+edge*(24+74*mass)*(.46+.52*q+.29*mass+.46*r+.13*t)
h+=edge*mass*(31-abs(t*24+l*11+o*6+b*2))
h+=t*10+l*6+o*2.85+b*.94+d*.31+g*.095+j*.035
h=np.maximum(h,-9.)
# The eastern shore is irregular. The valley directly ahead of camp stays open.
for X,Z,R,S in [(-230,237,182,242),(355,995,203,119),(964,-477,255,162),(-1170,-860,410,255),(-1524,1499,503,295),(1580,2130,328,710),(2272,474,250,460),(-290,2150,153,95),(220,-1812,447,510),(-1940,-1024,215,451)]:
 dist=(((x-X)/R)**2+((z-Z)/S)**2)**.5
 f=dist+.086*o+.039*b+.014*d+.005*g
 v=smooth((f-.91)/.93)
 h=h*v+(1-v)*(np.clip((f-1)*min(19,R*.092),-3.8,13.3))
h+=smooth(1-distance/185)*2
flat=smooth((distance-23)/70)
h=h*flat+(1-flat)*(12.5+.09*d*smooth((distance-19)/6))
# Long shallow skyline in the sun, pasture and lake margins in the lowlands
h=np.maximum(h,5.3*smooth((56-np.abs(x))/37)*smooth((1150-z)/90)*smooth((z+30)/30)-4.0)
h-=smooth((distance-23)/76)*smooth((238-distance)/126)*smooth((h+1)/7)*7.1
h=np.maximum(h,-3.8)
h+=edge*(j*.025+g*.065)
h=np.clip(h,-4,210).astype('f')
moisture=.51+noise(22)*.24+noise(71,114)*.24+g*.068+noise(260)*.15+j*.043
moisture=moisture*.81+.18*smooth((4-h)*.31)+.17*np.sin(z*.00409)
moisture+=.12*smooth((150-distance)/80)
moisture=np.clip(moisture,0,1)
sun=np.ones_like(h)
for i in list(range(1,14,2))+list(range(15,80,5))+list(range(82,230,11)):
 other=np.roll(h,(-i,round(.256*i)),axis=(0,1))
 sun=np.minimum(sun,1-smooth(((other-h)/(3*i)-.065)/.083))
def blur(s):
 return .25*(np.roll(s,1,1)+np.roll(s,-1,1)+np.roll(s,1,0)+np.roll(s,-1,0))
sun=.55*sun+.3*blur(sun)+.15*blur(blur(sun))
sun*=1-.24*smooth(.65+noise(26,42)*.7+noise(90,110)*.15)
arr=np.stack([np.floor(h+16),np.mod(h,1)*255,moisture*255,sun*255],axis=2).round().astype('u1')
p=Path(__file__).parent.parent/'Assets/Resources/Relief.bytes'
arr.tofile(p)
print(h.min(),h.max(),p.stat().st_size)
for zz in [0,20,40,60,90,120,165,240,330,410,510,700,860,1320,1930,2300,2740,3060]:
 row=h[size//2+zz//3]
 print(zz,row[1024+np.array([-200,-80,-40,-22,0,20,50,100])].round(1))
