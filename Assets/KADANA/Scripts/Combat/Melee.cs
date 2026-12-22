using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 Transform grip,sleeve;
 GameObject[] hands=new GameObject[3],stains=new GameObject[6];
 TrailRenderer trail;
 int weapon,queued=-1,attack=-1,combo,swingIndex;
 bool big,queueBig,falling,connected,wallHit;
 float equip,recoil,ignite;
 float windup=>attack==2?.13f:attack==1?(big?.39f:.31f):big?.3f:.17f;
 float finish=>windup+(attack==1?.23f:.31f);
 float blood,drip,attackLeft,duration,comboTime,buffer;
 readonly HashSet<Foe> touched=new();
 void BuildHands(){
    EdgeSetup();
    grip=new GameObject("Wrist").transform;grip.SetParent(cam.transform,false);
    sleeve=Sculpt(cam.transform,Grip,Vector3.zero,"Sleeve",new(0,.054f,.055f,0),new(.2f,.066f,.068f,0),new(.29f,.074f,.071f,0),new(.75f,.094f,.083f,0),new(1,.085f,.08f,0));
    Sculpt(sleeve,Signal,Vector3.zero,"Cuff",new(.11f,.068f,.069f,0),new(.155f,.069f,.07f,0),new(.2f,.068f,.07f,0));
    Sculpt(sleeve,Trim,Vector3.zero,"Guard",new(.25f,.076f,.076f,0),new(.32f,.084f,.083f,0),new(.46f,.085f,.081f,0));
    for(int i=0;i<3;i++){
        hands[i]=new GameObject(new[]{"Katana","Maul","Push"}[i]);var t=hands[i].transform;t.SetParent(grip,false);
        Sculpt(t,Grip,Vector3.zero,"Glove",new(-.076f,.061f,.054f,-.022f),new(-.02f,.078f,.074f,0),new(.065f,.069f,.056f,0));
        Part(t,Trim,new(0,0,0),new(.107f,.105f,.12f));
        for(int k=0;k<4;k++)Part(t,Steel,new(-.05f,.043f,.045f-k*.031f),new(.045f,.053f,.026f));
        if(i==2)continue;
        Part(t,Grip,new(0,.16f,0),new(.048f,i==0?.54f:.9f,.046f));
        for(int k=0;k<7;k++)Part(t,Signal,new(0,.078f+.021f*k,0),new(.059f,.009f,.059f),PrimitiveType.Cube,14);
    }
    var sword=hands[0].transform;
    Part(sword,Trim,new(0,.235f,0),new(.158f,.013f,.138f),PrimitiveType.Cylinder);
    Part(sword,Signal,new(0,.26f,0),new(.068f,.05f,.052f));
    for(int i=0;i<6;i++){
        float x=-.0013f*i*i,y=.35f+i*.144f;
        Part(sword,Steel,new(x,y,0),new(.052f,.148f,.019f),PrimitiveType.Cube,i);
        Part(sword,Flash,new(x-.026f,y,0),new(.006f,.148f,.02f),PrimitiveType.Cube,i);
        stains[i]=Part(sword,Blood,new(x-.012f,y,-.011f),new(.027f,.124f,.005f),PrimitiveType.Cube,i+3);
    }
    Part(sword,Steel,new(-.05f,1.15f,0),new(.038f,.085f,.017f),PrimitiveType.Cube,21);
    var hammer=hands[1].transform;
    Part(hammer,Trim,new(0,.61f,0),new(.44f,.18f,.19f));
    for(int s=-1;s<=1;s+=2){
        Part(hammer,Steel,new(s*.217f,.61f,0),new(.077f,.211f,.217f));
        Part(hammer,Flash,new(s*.154f,.61f,0),new(.014f,.185f,.195f));
    }
    Part(hammer,Flash,new(0,.61f,-.1f),new(.107f,.107f,.014f),PrimitiveType.Cube,45);
    Part(hammer,Grip,new(0,.61f,-.11f),new(.068f,.068f,.014f),PrimitiveType.Cube,45);
    trail=new GameObject("Edge").AddComponent<TrailRenderer>();trail.transform.SetParent(grip,false);trail.time=.105f;trail.minVertexDistance=.025f;
    trail.widthCurve=new AnimationCurve(new Keyframe(0,.77f),new Keyframe(.22f,1),new Keyframe(.85f,.19f),new Keyframe(1,0));
    trail.numCornerVertices=4;trail.endWidth=.002f;trail.emitting=false;trail.sharedMaterial=art.Current.trail;
 }
 void QueueInput(){
    if(Press(Key.Q)||mouse.scroll.ReadValue().y!=0){weapon=1-weapon;equip=.19f;comboTime=0;
        if(attack>=0&&attackLeft<duration*(1-finish)){attack=-1;attackLeft=0;trail.emitting=false;}
        queued=-1;}
    if(Press(Key.F)||mouse.leftButton.wasPressedThisFrame||mouse.rightButton.wasPressedThisFrame){
        queued=Press(Key.F)?2:weapon;queueBig=queued!=2&&mouse.rightButton.wasPressedThisFrame;buffer=config.buffer;
    }
 }
 void Fight(float dt){
    comboTime-=dt;blood=Mathf.Max(0,blood-dt*.2f);
    if(attackLeft<=0&&queued>=0&&buffer>0){
        knots=0;trail.Clear();recoil=equip=0;attack=queued;queued=-1;big=queueBig;falling=!motor.isGrounded&&vertical< -3;
        duration=attackLeft=config.strikes[attack].interval*(big?1.42f:1);
        if(comboTime<=0)combo=0;
        swingIndex=combo++%(attack==0?3:2);comboTime=duration+.43f;
        connected=wallHit=false;touched.Clear();shots++;Sound(4+attack);
    }
    buffer-=dt;
    float prev=attack>=0?1-attackLeft/duration:0;
    attackLeft=Mathf.Max(0,attackLeft-dt);
    Animate(dt);
    if(attack<0)return;
    float next=1-attackLeft/duration;
    if(next>=windup&&prev<=finish){
        float a=Mathf.InverseLerp(windup,finish,prev),b=Mathf.InverseLerp(windup,finish,next);
        int samples=Mathf.Max(1,Mathf.CeilToInt((b-a)*26));
        for(int n=0;n<=samples;n++)Sweep(config.swing.Evaluate(Mathf.Lerp(a,b,n/(float)samples)));
    }
    if(attackLeft<=0)attack=-1;
    if(prev<finish&&next>=finish&&attack==0)Burst(trail.transform.position,streak>=10?Flash:Blood,5,.54f,grip.right*(swingIndex==1?1:-1));
 }
 void Animate(float dt){
    int id=attack<0?weapon:attack;
    for(int i=0;i<3;i++)hands[i].SetActive(i==id);
    for(int i=0;i<6;i++)stains[i].SetActive(i<blood);
    if(dt>0&&id==0&&blood>0&&(drip-=dt)<0){drip=Random.Range(.18f,.63f);Burst(stains[0].transform.position,Blood,1,.3f);}
    float t=attack<0?0:1-attackLeft/duration;
    equip=Mathf.Max(0,equip-dt);recoil=Mathf.Max(0,recoil-dt*5);ignite=Mathf.Max(0,ignite-dt*2);
    float u=config.swing.Evaluate(Mathf.InverseLerp(windup,finish,t));
    float weight=Mathf.SmoothStep(0,1,t/windup)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(finish+.055f,1,t)));
    float sign=swingIndex==1?-1:1;
    float arc=(1-2*u)*sign;
    float gait=Mathf.Clamp01(velocity.magnitude*.1f),sprint=Mathf.InverseLerp(6,10,velocity.magnitude);
    float rise=Mathf.Clamp(vertical*.009f,-.1f,.065f);
    float switchDrop=Mathf.Sin(equip*16.53f);
    Vector3 rest=new(.28f+.026f*Mathf.Sin(clock*9)*gait,-.227f+.009f*Mathf.Sin(clock*3)+.016f*gait*Mathf.Cos(clock*18)-rise-kick-.3f*switchDrop,.47f);
    rest.x-=Mathf.Clamp((mouse?.delta.x.ReadValue()??0)*.00045f,-.03f,.03f);
    rest.y-=sprint*.04f+(dashTime>0?.08f:0);
    var angles=new Vector3((id==1?47:60)+sprint*11+rise*75+kick*95+switchDrop*44,
        (streak>=10?-11:4)-sprint*14,(streak>=10?20:5)+tilt*2+Mathf.Sin(ignite*3.14f)*68);
    float diag=swingIndex==1?-.145f:swingIndex==2?.23f:.035f;
    float follow=Mathf.SmoothStep(0,1,Mathf.InverseLerp(finish,.83f,t));
    var target=id==2?new Vector3(.02f,-.09f,.48f+.41f*u):new Vector3(big?.09f:.315f*arc,
       big?.081f-.42f*u:-.084f+diag*(1-u*2)-.06f*follow,.42f+.22f*Mathf.Sin(u*Mathf.PI)-recoil*.096f);
    var swingAngles=new Vector3(big?24+119*u:81+diag*(u*2-1)*130+follow*11,
       big?0:arc*(id==1?72:61),id==2?80:arc*-21+recoil*9);
    grip.localPosition=Vector3.Lerp(rest,target,weight);
    grip.localRotation=Quaternion.Slerp(Quaternion.Euler(angles),Quaternion.Euler(swingAngles),weight);
    sleeve.localPosition=grip.localPosition;
    Vector3 elbow=new Vector3(.35f,-.395f,.075f)-sleeve.localPosition;
    sleeve.localRotation=Quaternion.FromToRotation(Vector3.up,elbow.normalized);
    sleeve.localScale=new Vector3(1,elbow.magnitude,1);
    trail.transform.localPosition=Vector3.up*(id==0?.78f:.61f);
    trail.time=id==0?.135f:.2f;trail.widthMultiplier=(id==0?.076f:.26f)*(streak>=10?1.45f:1)*fx;
    trail.emitting=t>windup*.91f&&t<finish+.048f&&id!=2;
    if(dt>0)EdgeStep(trail.emitting&&id==0);
    Color edge=Pigment(streak>=10||id==1?Flash:art.IsInk?Trim:Blood);
    trail.startColor=edge;trail.endColor=new Color(edge.r,edge.g,edge.b,0);
 }
 void Sweep(float t){
    var stats=config.strikes[attack];var origin=cam.transform.position-Vector3.up*.22f;
    float arc=(2*t-1)*(swingIndex==1?-1:1);
    var dir=cam.transform.rotation*Quaternion.Euler(big?(2*t-1)*54:6+(2*t-1)*(swingIndex==2?25:swingIndex==1?-15:3),big?0:-arc*(attack==2?15:attack==1?71:56),0)*Vector3.forward;
    float amount=(big?stats.heavy:stats.normal)*(falling?stats.fall:1)*(streak>=10?1.25f:1);
    if(!wallHit&&Physics.Raycast(origin,dir,out var hit,stats.reach,1)){
        wallHit=true;Burst(hit.point,Steel,5);
        if(hit.collider.name=="Barricade"){hit.collider.gameObject.SetActive(false);Burst(hit.point,Signal,16);Sound(7);}
    }
    foreach(var e in pool){
        if(!e.live||touched.Contains(e))continue;
        var offset=e.center-origin;var point=origin+dir*Mathf.Clamp(Vector3.Dot(dir,offset),0,stats.reach);
        Vector3 d=e.center-point;d.y=Mathf.Max(0,Mathf.Abs(d.y)-e.size*.55f);
        if(d.sqrMagnitude>Mathf.Pow(.38f*e.size+.25f,2)||Physics.Linecast(origin,e.center,1))continue;
        touched.Add(e);
        var contact=e.center+Vector3.ClampMagnitude(point-e.center,e.size*.44f);
        contact=Vector3.MoveTowards(contact,origin,.135f);
        var push=big?transform.forward:(transform.forward-transform.right*(swingIndex==1?-1:1)*.48f).normalized;
        float strength=(big?1.21f:.83f)*(falling?1.22f:1)*(streak>=10?1.28f:1)*(attack==2?.48f:1);
        Contact(contact,push,strength,amount>=e.life);
        if(!connected){
            connected=true;hits++;stop=Mathf.Max(stop,big?stats.bigStop:stats.stop);recoil=attack==1?1:.47f;
            if(big||falling||streak>=10)flashTime=.042f;
            if(attack==1&&big&&(falling||amount>=e.life||streak>=10))Letter(contact);impulse=attack==1?1:.53f;Sound(7);
            if(attack==1)Pulse(contact,big?3.4f:2.35f,0);
        }
        if(touched.Count>1)Burst(contact,Signal,4,1.28f,push);
        if(attack==0)blood=Mathf.Min(6,blood+1.6f);
        Wound(e,amount,attack==1?(big?18:12):attack==2?7:3,push);
    }
 }
 void Pulse(Vector3 at,float radius,float amount){
    Ring(at,radius);Sound(7);
    if(amount>0){stop=Mathf.Max(stop,config.slamStop);flashTime=.045f;impulse=1.2f;}
    foreach(var e in pool)if(e.live&&(e.center-at).sqrMagnitude<radius*radius&&!Physics.Linecast(at+Vector3.up*.4f,e.center,1))
        Wound(e,amount,10);
 }
}
}
