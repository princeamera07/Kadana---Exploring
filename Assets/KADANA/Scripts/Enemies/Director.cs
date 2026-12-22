using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 enum State {Idle,Detect,Pursue,Windup,Attack,Recover,Stagger,Dead}
 class Foe {
    public NavMeshAgent agent;
    public Transform body,left,right,legL,legR;
    public GameObject tell;
    public int kind,side;
    public State state;
    public bool live=>state!=State.Dead;
    public float life,size,timer,path;
    public Transform torso,clawL,clawR,brush,badge;
    public float react,twist,lift,death;
    public Vector3 push;
    public Vector3 center=>agent.transform.position+Vector3.up*size;
    public void Set(State s,float t){state=s;timer=t;tell.SetActive(s==State.Windup);}
 }
 readonly List<Foe> pool=new();
 readonly Queue<int> deck=new();
 System.Random rng;
 int encounter,limit,active,kills,streak,best,points,shots,hits;
 float spawn,elapsed,remaining,lost,aggression=1;
 bool freeze,started,ended;
 readonly string[] ranks={"NORMAL","BRUTAL","SAVAGE","RAMPAGE","HAVOC","KADANA"};
 int Rank(int n)=>n>=50?5:n>=35?4:n>=20?3:n>=10?2:n>=5?1:0;
 void ResetWaves(){
    attackGate=0;foreach(var e in pool){e.death=0;e.Set(State.Dead,0);e.agent.gameObject.SetActive(false);}
    active=kills=streak=best=points=shots=hits=frames=0;
    spawn=elapsed=remaining=lost=realTime=0;started=false;
    rng=new System.Random(config.seed);deck.Clear();Fill();
 }
 void Fill(){
    var counts=new[]{new[]{8,2,0},new[]{12,5,1},new[]{25,10,3},new[]{48,18,6},new[]{12,5,1}}[encounter];
    var cards=new List<int>();
    for(int k=0;k<3;k++)for(int i=0;i<counts[k];i++)cards.Add(k);
    while(cards.Count>0){int i=rng.Next(cards.Count);deck.Enqueue(cards[i]);cards.RemoveAt(i);}
 }
 Foe Make(int k){
    var obj=new GameObject(new[]{"Infected","Runner","Brute"}[k]);
    var e=new Foe{kind=k,agent=obj.AddComponent<NavMeshAgent>(),size=k==2?1.44f:k==1?.83f:1};
    e.body=new GameObject("Spine").transform;e.body.SetParent(obj.transform,false);
    e.body.localScale=Vector3.one*e.size;
    SculptFoe(e,k);
    pool.Add(e);return e;
 }
 void Spawn(int k){
    var gate=config.gates[rng.Next(config.gates.Length)];gate.x+=(float)rng.NextDouble()*3-1.5f;
    if(!NavMesh.SamplePosition(gate,out var hit,4,NavMesh.AllAreas)){Debug.LogWarning("Invalid gate "+gate);return;}
    Foe e=null;foreach(var f in pool)if(!f.live&&f.death<=0&&f.kind==k){e=f;break;}
    e??=Make(k);var stats=config.enemies[k];var a=e.agent;
    e.react=e.death=e.twist=e.lift=0;e.body.localRotation=Quaternion.identity;e.body.localScale=Vector3.one*e.size;e.body.localPosition=Vector3.zero;
    a.transform.position=hit.position;a.gameObject.SetActive(true);a.Warp(hit.position);a.ResetPath();
    a.radius=.41f*e.size;a.height=1.9f*e.size;a.speed=stats.speed;a.acceleration=36;a.angularSpeed=650;a.stoppingDistance=.9f*e.size;
    a.avoidancePriority=25+rng.Next(50);e.side=rng.Next(2)*2-1;e.life=stats.hp;e.push=Vector3.zero;e.path=0;
    e.Set(State.Idle,.15f);Pose(e,0);active++;
 }
 void Waves(float dt){
    if(transform.position.z> -18)started=true;
    if(!started&&active==0){foreach(var f in pool)if(!f.live)Fall(f,dt);return;}
    elapsed+=dt;attackGate-=dt;
    if(active>0&&streak>0&&(remaining-=dt)<=0){streak=0;remaining=0;}
    if(!staging&&!freeze&&started&&active<limit&&deck.Count>0&&(spawn-=dt)<=0){
        Spawn(deck.Dequeue());spawn=encounter>=3?.34f:.83f;
    }
    foreach(var e in pool){
        if(!e.live){Fall(e,dt);continue;}
        var a=e.agent;if(!a.isOnNavMesh)continue;
        a.isStopped=freeze||e.state!=State.Pursue;
        if(freeze)continue;
        if(staging&&stageFixed){a.isStopped=true;Pose(e,dt);continue;}
        var stats=config.enemies[e.kind];var pos=a.transform.position;
        var delta=transform.position-pos;float dist=delta.magnitude;
        float range=e.kind==2?3.35f:1.95f;
        bool clear=dist<5&&!Physics.Linecast(e.center,transform.position+Vector3.up,1);
        e.timer-=dt*aggression;e.path-=dt;
        if(e.push.sqrMagnitude>.01f){a.Move(e.push*dt);e.push*=Mathf.Exp(-8*dt);}
        switch(e.state){
            case State.Idle:if(e.timer<=0)e.Set(State.Detect,.17f);break;
            case State.Detect:case State.Recover:case State.Stagger:if(e.timer<=0)e.Set(State.Pursue,0);break;
            case State.Pursue:
                a.speed=stats.speed*aggression;
                if(e.path<=0){
                    var target=transform.position;
                    target.z=Mathf.Max(-17,target.z);
                    if(dist>3)target+=Vector3.Cross(Vector3.up,delta.normalized)*e.side*(e.kind==1?2:.72f);
                    if(NavMesh.SamplePosition(target,out var h,3,NavMesh.AllAreas))a.SetDestination(h.position);
                    e.path=.14f;
                }
                if(attackGate<=0&&clear&&dist<(e.kind==1?3.7f:range-.18f)&&transform.position.z>=-18)
                    {attackGate=.27f;e.Set(State.Windup,e.kind==2?.89f:e.kind==1?.31f:.52f);}
                break;
            case State.Windup:
                if(e.kind==1&&e.timer<.2f)a.Move(delta.normalized*dt*12);
                if(e.timer<=0){e.Set(State.Attack,.14f);Sound(8);
                    if(clear&&dist<range)Damage(pos,stats.damage);
                    if(e.kind==2)Ring(pos,range);
                }break;
            case State.Attack:if(e.timer<=0)e.Set(State.Recover,stats.cooldown);break;
        }
        Pose(e,dt);
    }
    if(active==0&&deck.Count==0&&!pool.Exists(f=>f.death>0)){if(encounter==4)Fill();else End();}
 }
 void Wound(Foe e,float amount,float force,Vector3 push=default){
    e.push=(push==default?Vector3.ProjectOnPlane(e.center-transform.position,Vector3.up).normalized:push)*force/(e.kind==2?2:1);
    e.react=1;e.lift=force>=10?.46f:.045f;e.twist=Vector3.Dot(e.agent.transform.right,e.push)>0?27:-27;
    if(e.kind!=2||force>=10)e.Set(State.Stagger,force>=10?.57f:.2f);
    if(amount<=0)return;
    if(push==default)Contact(e.center,e.push.normalized,1.2f,amount>=e.life);Sound(9);e.life-=amount;
    if(e.life>0)return;
    Sound(10);
    e.Set(State.Dead,0);e.death=.38f;e.agent.isStopped=true;active--;kills++;streak++;
    best=Mathf.Max(streak,best);remaining=config.windows[Rank(streak)];points+=Mathf.RoundToInt(100*config.bonus[Rank(streak)]);
    if(streak==10){ignite=.5f;Ring(transform.position,2);Sound(11);Burst(cam.transform.position+cam.transform.forward,Flash,17);}
 }
 void End(){ended=true;CursorMode();}
}
}
