using UnityEngine;
namespace Kadana {
[System.Serializable] public struct Strike {
    public float normal,heavy,interval,reach,fall,stop,bigStop;
    public Strike(float n,float h,float i,float r,float f,float s,float b){
        normal=n;heavy=h;interval=i;reach=r;fall=f;stop=s;bigStop=b;
    }
}
[System.Serializable] public struct Species {
    public float hp,damage,speed,cooldown;
    public Species(float h,float d,float s,float c){hp=h;damage=d;speed=s;cooldown=c;}
}
[CreateAssetMenu(menuName="Kadana/Tuning")]
public class Tuning : ScriptableObject {
    public float health=100,walk=6,sprint=10,jump=1.5f,dash=5,recharge=1.5f,fov=95,wallTime=2,
        sensitivity=.085f,gravity=26,grace=.12f,buffer=.16f,protection=.45f;
    public float dashDuration=.12f,jumpBuffer=.15f,slamStop=.115f;
    public int charges=2,seed=731,limit=16;
    public Vector3[] gates={new(-9,0,4),new(9,0,6),new(-7,0,19),new(7,0,20),new(0,0,34),new(0,0,-5)};
    public Strike[] strikes={new(35,65,.35f,2.8f,1.4f,.035f,.06f),new(80,140,.85f,3,1.75f,.065f,.095f),new(10,10,.25f,1.5f,1,0,0)};
    public Species[] enemies={new(70,10,4,1.5f),new(40,8,9,1),new(300,30,3,2.5f)};
    public float[] windows={6,5.5f,5,4.5f,4,3.5f},bonus={1,1.2f,1.5f,2,2.5f,3};
    public AnimationCurve swing=AnimationCurve.EaseInOut(0,0,1,1);
}
}
