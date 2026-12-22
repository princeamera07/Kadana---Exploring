using UnityEngine;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 class Stamp {
    public Transform t;public MeshRenderer r;
    public float life,max,spin,angle; public int form;public Paint p;
    public Vector3 v,scale; public Quaternion rot;
    public bool flat;
    public MaterialPropertyBlock block=new();
 }
 const int capacity=280;
 readonly Stamp[] marks=new Stamp[capacity];
 int nextMark;
 float wordCooldown;
 void Letter(Vector3 at){
    if(art.IsInk||clock<wordCooldown)return;
    wordCooldown=clock+2.2f;
    // Angular K R A K, each pair is a pen stroke.
    Vector2[] pts={new(0,0),new(0,4),new(0,2),new(2,4),new(0,2),new(2,0),
        new(3,0),new(3,4),new(3,4),new(5,4),new(5,4),new(5,2),new(5,2),new(3,2),new(3,2),new(5,0),
        new(6,0),new(7,4),new(7,4),new(8,0),new(6,1.6f),new(8,1.6f),
        new(9,0),new(9,4),new(9,2),new(11,4),new(9,2),new(11,0)};
    for(int i=0;i<pts.Length;i+=2){
        var d=pts[i+1]-pts[i];var p=(pts[i+1]+pts[i])*.5f;d.x+=d.y*.19f;p.x+=p.y*.19f;
        var center=at+cam.transform.rotation*new Vector3( .085f*p.x-.99f,.27f+.091f*p.y+.016f*p.x,-.16f);
        Mark(7,center,Signal,d.magnitude*.14f,.103f,.34f,Vector3.up*.88f,false,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg+10);
    }
 }
 Mesh quad;
 ParticleSystem motes;
 Color Pigment(Paint p){
    if(p==Steel)return Color.white;
    if(p==Trim)return art.IsInk?new Color(.016f,.008f,.012f):new Color(.013f,.012f,.048f);
    if(p==Signal)return art.IsInk?new Color(1,.56f,.05f):new Color(1,.91f,.02f);
    return art.Current.surfaces[(int)p].color.linear;
 }
 void BuildFX(){
    quad=new Mesh{name="Strike canvas",vertices=new Vector3[]{new(-.5f,-.5f,0),new(.5f,-.5f,0),new(.5f,.5f,0),new(-.5f,.5f,0)},
      uv=new Vector2[]{new(0,0),new(1,0),new(1,1),new(0,1)},triangles=new[]{0,1,2,0,2,3}};
    var folder=new GameObject("Brush pool").transform;
    for(int i=0;i<capacity;i++){
        var o=new GameObject("Stamp",typeof(MeshFilter),typeof(MeshRenderer));o.SetActive(false);o.transform.SetParent(folder);
        o.GetComponent<MeshFilter>().sharedMesh=quad;var r=o.GetComponent<MeshRenderer>();r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
        marks[i]=new Stamp{t=o.transform,r=r};
    }
    motes=new GameObject("Windfall").AddComponent<ParticleSystem>();motes.Stop();
    var m=motes.main;m.simulationSpace=ParticleSystemSimulationSpace.World;m.startSpeed=0;m.startLifetime=4;m.startSize=.14f;m.gravityModifier=.07f;
    var emission=motes.emission;emission.enabled=false;
    var force=motes.velocityOverLifetime;force.enabled=true;force.x=1.9f;force.y=-.25f;force.z=.37f;
    var rotation=motes.rotationOverLifetime;rotation.enabled=true;rotation.z=3;
    motes.Play();AttachPrint();Style(0);
 }
 void Style(int id){
    art.Switch(id);edgeRenderer.sharedMaterial=art.Current.trail;EdgeStep(false);trail.sharedMaterial=art.Current.trail;
    foreach(var b in marks)if(b.life>0){b.r.sharedMaterial=art.Current.marks[b.form];DrawMark(b);}
    var m=motes.main;m.startColor=art.Current.surfaces[(int)Leaf].color;
    motes.GetComponent<ParticleSystemRenderer>().sharedMaterial=art.Current.marks[art.IsInk?4:5];
    SetDistrict();
    foreach(var e in pool){e.brush.gameObject.SetActive(art.IsInk);e.badge.gameObject.SetActive(!art.IsInk);}
    Color edge=Pigment(streak>=10?Flash:art.IsInk?Trim:Blood);
    trail.startColor=edge;trail.endColor=new Color(edge.r,edge.g,edge.b,0);
 }
 void ResetFX(){
    foreach(var b in marks){b.life=0;b.t.gameObject.SetActive(false);}
    knots=0;edgeRenderer.enabled=false;wordCooldown=0;motes.Clear();flashTime=ignite=equip=recoil=0;trail.emitting=false;
 }
 Stamp Mark(int form,Vector3 at,Paint p,float w,float h,float life,Vector3 velocity=default,bool floor=false,float angle=0,float spin=0){
    var b=marks[nextMark++%capacity];b.form=form;b.p=p;b.max=b.life=life;b.t.position=at;b.scale=new(w,h,1);
    b.r.sharedMaterial=art.Current.marks[form];b.flat=floor;b.angle=angle;b.spin=spin;b.v=velocity;
    b.rot=floor?Quaternion.Euler(90,angle,0):cam.transform.rotation;
    b.t.gameObject.SetActive(true);DrawMark(b);return b;
 }
 void DrawMark(Stamp b){
    float u=Mathf.Clamp01(1-b.life/b.max);
    float size=b.form==2?1-Mathf.Pow(1-u,3):b.form==3?Mathf.Min(1,.3f+u*10):b.form==1?.62f+.52f*Mathf.Sin(u*2.6f):b.form==6?.31f+u:1-u*u*.7f;
    b.t.localScale=b.scale*size;
    b.t.rotation=b.flat?b.rot:cam.transform.rotation*Quaternion.Euler(0,0,b.angle+b.spin*u);
    var c=Pigment(b.p);c.a=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,1,u)))*Mathf.Min(fx,1)*(b.form==6?.54f:1)*(b.p==Blood?Mathf.Min(gore,1):1);
    b.block.SetColor("_Tint",c);b.r.SetPropertyBlock(b.block);
 }
 void Burst(Vector3 at,Paint p,int count,float strength=1,Vector3 direction=default){
    int n=Mathf.RoundToInt(count*fx*(p==Blood?gore:1));
    for(int j=0;j<n;j++){
        Vector3 v=(direction*Random.Range(1f,5f)+Random.insideUnitSphere*4+Vector3.up*2)*strength;
        float s=Random.Range(.06f,.21f)*strength;
        Mark(p==Flash||p==Shell?5:4,at,p,s,p==Blood?s*2:s,Random.Range(.28f,.76f),v,false,Random.Range(0,360),Random.Range(-360,360));
    }
 }
 void Contact(Vector3 point,Vector3 dir,float force,bool kill){
    var bright=attack==1||streak>=10?Flash:Signal;
    Vector3 p=point-cam.transform.forward*.09f;
    Mark(1,p,art.IsInk&&streak<10?Trim:bright,force*1.48f,force*1.18f,.13f,default,false,Random.Range(-35,35));
    Mark(1,p-cam.transform.forward*.02f,Steel,.56f*force,.7f*force,.075f);
    for(int i=0;i<8;i++){
        float a=i*45+Random.Range(-15,15);var v=cam.transform.rotation*Quaternion.Euler(0,0,a)*Vector3.right;
        Mark(7,p+v*.32f*force,i%3==0?Trim:art.IsInk&&streak<10?Blood:bright,Random.Range(.34f,.98f)*force,.047f*force,.21f,v*4,false,a);
    }
    Burst(p,Blood,kill?14:6,force,dir);
    Burst(p,bright,kill?9:4,force,dir);
    if(art.IsInk)Burst(p,Trim,9,force*1.32f,dir);
    if(kill){
        Burst(p,Trim,15,1.2f,dir);
        for(int i=0;i<5;i++)Mark(6,p+Random.insideUnitSphere*.35f,i%2==0?Trim:Blood,.87f,.88f,.46f,Random.insideUnitSphere*2+Vector3.up);
    }
 }
 void Ring(Vector3 at,float radius){
    if(Physics.Raycast(at+Vector3.up*.65f,Vector3.down,out var hit,4,1))at=hit.point;
    at+=Vector3.up*.04f;
    Mark(2,at,Flash,2.36f*radius,2.36f*radius,.42f,default,true);
    Mark(2,at+Vector3.up*.016f,Trim,1.84f*radius,1.84f*radius,.34f,default,true);
    Mark(3,at,Trim,2.3f*radius,2.3f*radius,2.1f,default,true,Random.Range(0,360));
    for(int j=0;j<12;j++){
        var v=Quaternion.Euler(0,j*30,0)*Vector3.forward;
        Mark(6,at+v*.37f,j%2==0?Cement:Trim,1.1f,.85f,.53f,v*4+Vector3.up*.86f);
        Mark(7,at+v*.5f,Flash,.065f,1.6f,.24f,v*7+Vector3.up*2,false,j*31);
    }
    Burst(at,Flash,20,1.22f);Burst(at,Trim,23,1.4f);
 }
 void Effects(float dt){
    if((dust-=dt)<0){
        dust=.076f;Vector3 p=cam.transform.position+cam.transform.forward*8+Random.insideUnitSphere*6+Vector3.up*3;
        motes.transform.position=p;motes.Emit(1);
        if(streak>=10)Burst(trail.transform.position,Flash,1,.44f);
        if(velocity.magnitude>7)Mark(7,p-Vector3.up*3,Steel,2.4f,.058f,.48f,Vector3.right*5,false,9);
    }
    foreach(var b in marks){
        if(b.life<=0)continue;
        if((b.life-=dt)<=0){b.t.gameObject.SetActive(false);continue;}
        if(b.form==4||b.form==5){
            b.v.y-=17*dt;
            if(!b.flat&&b.p==Blood&&Physics.Raycast(b.t.position,b.v,out var hit,b.v.magnitude*dt,1)){
                b.flat=true;b.t.position=hit.point+hit.normal*.009f;b.rot=Quaternion.LookRotation(hit.normal)*Quaternion.Euler(0,0,b.angle);
                b.max=b.life=Random.Range(1,4);b.scale=new(.42f,.65f,1);b.v=Vector3.zero;
            }
        }
        if(!b.flat)b.t.position+=b.v*dt;
        DrawMark(b);
    }
 }
}
}
