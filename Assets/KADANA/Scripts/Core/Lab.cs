using UnityEngine;
using UnityEngine.InputSystem;
using Unity.AI.Navigation;
using System.Collections.Generic;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab:MonoBehaviour {
 public Camera cam;
 public Tuning config;
 public ArtStyleManager art;
 CharacterController motor;
 Keyboard keys=>Keyboard.current;
 Mouse mouse=>Mouse.current;
 bool Press(Key k)=>staging?k==stagePress:keys!=null&&keys[k].wasPressedThisFrame;
 bool Held(Key k)=>staging?k==Key.LeftShift||k==Key.Space&&stageWall:keys!=null&&keys[k].isPressed;
 float yaw,pitch,speed=1,shake=.6f,impulse,tilt,kick,damageAngle,hurt,hp,guard,stop,clock;
 float sensitivity,fov,vertical,grace,jumpQueue,dashTime,reload,slide,wall,step;
 bool god,infinite,lines=true,slam,ground;
 int charges;
 Vector3 velocity,dashDir;
 Vector3 start=new(0,.06f,-20.5f);
 InputAction move;
 readonly List<GameObject> crates=new();
 void Start(){
    sensitivity=config.sensitivity;fov=config.fov;limit=config.limit;
    art.Init();art.GetComponent<NavMeshSurface>().BuildNavMesh();
    foreach(var c in art.GetComponentsInChildren<BoxCollider>())if(c.name=="Barricade")crates.Add(c.gameObject);
    Dress();BuildDistrict();
    CombineScenery(garden,true);
    CombineScenery(art.transform,false);
    gameObject.layer=2;motor=gameObject.AddComponent<CharacterController>();motor.radius=.36f;motor.height=1.85f;motor.center=Vector3.up*.925f;motor.stepOffset=.32f;motor.skinWidth=.035f;
    move=new InputAction("Travel",InputActionType.Value);
    move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");move.Enable();
    BuildHands();BuildFX();BuildAudio();Restart();
    #if UNITY_EDITOR
    if(UnityEditor.SessionState.GetBool("KadanaReel",false)){
        UnityEditor.SessionState.SetBool("KadanaReel",false);StartCoroutine(Reel());
    }
    if(UnityEditor.SessionState.GetBool("KadanaTrial",false)){
        UnityEditor.SessionState.SetBool("KadanaTrial",false);StartCoroutine(Trial());
    }
    #endif
    if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-kadanaTest")>=0)StartCoroutine(Trial());
 }
 void OnDestroy(){
    foreach(var mesh in runtimeMeshes)Destroy(mesh);
    foreach(var mesh in sculptures.Values)Destroy(mesh);
    if(quad)Destroy(quad);if(edgeMesh)Destroy(edgeMesh);
    foreach(var clip in clips)if(clip)Destroy(clip);
    DetachPrint();move?.Dispose();Time.timeScale=1;Cursor.lockState=CursorLockMode.None;ReleaseCounters();}
 void CursorMode(){Cursor.lockState=paused||panel||ended?CursorLockMode.None:CursorLockMode.Locked;}
 public void Restart(){
    motor.height=1.85f;motor.center=Vector3.up*.925f;motor.enabled=false;transform.SetPositionAndRotation(start,Quaternion.identity);motor.enabled=true;
    foreach(var o in crates)o.SetActive(true);
    velocity=Vector3.zero;vertical=yaw=pitch=tilt=wall=jumpQueue=grace=dashTime=slide=reload=step=0;
    charges=config.charges;hp=config.health;hurt=guard=impulse=kick=stop=clock=0;
    ended=paused=panel=slam=ground=false;view=-1;cam.fieldOfView=Camera.HorizontalToVerticalFieldOfView(fov,cam.aspect);
    weapon=combo=0;queued=attack=-1;attackLeft=buffer=comboTime=blood=0;trail.Clear();
    ResetWaves();ResetFX();CursorMode();Look(0);Animate(0);
 }
 void Update(){
    // On an editor assembly reload, runtime pools and delegates are invalidated.
#if UNITY_EDITOR
    if(motor==null||marks[0]==null){
        enabled=false;
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(gameObject.scene.path,new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
        return;
    }
#endif
    if(capturing||staging&&still)return;
    if(Press(Key.R)){Restart();return;}
    if(Press(Key.Tab)){panel=!panel;CursorMode();}
    if(Press(Key.Escape)){if(panel)panel=false;else if(view>=0)View(-1);else paused=!paused;CursorMode();}
    for(int i=0;i<art.profiles.Length;i++)if(Press((Key)((int)Key.F1+i)))Style(i);
    if(Press(Key.H)){showShortcuts=!showShortcuts;noHud=false;}
    if(Press(Key.G))gray=!gray;
    if(Press(Key.F7))overlay=!overlay;
    if(Press(Key.F8))noHud=!noHud;
    if(Press(Key.F9)){StartCoroutine(Capture());return;}
    bool hold=paused||ended||panel||view>=0;
    if(!hold){
        Vector2 delta=staging?Vector2.zero:(mouse?.delta.ReadValue()??Vector2.zero)*sensitivity;
        yaw+=delta.x;pitch=Mathf.Clamp(pitch-delta.y,-87,87);transform.rotation=Quaternion.Euler(0,yaw,0);
        if(!staging&&mouse!=null)QueueInput();
        if(Press(Key.E)&&transform.position.z< -18)hp=config.health;
    }
    Time.timeScale=hold||stop>0?0:speed;
    if(hold)return;
    Sample();flashTime-=Time.unscaledDeltaTime;stop-=Time.unscaledDeltaTime;
    if(Press(Key.Space))jumpQueue=config.jumpBuffer;
    if(Time.timeScale==0){Look(0);return;}
    float dt=Time.deltaTime;if(dt<=0){Look(0);return;}
    clock+=dt;guard-=dt;hurt-=dt;
    Travel(dt);Look(dt);Fight(dt);Waves(dt);Effects(dt);Music(dt);AnimateDistrict();
 }
 void Travel(float dt){
    Vector2 input=staging?stageMove:move.ReadValue<Vector2>();Vector3 wish=transform.right*input.x+transform.forward*input.y;
    ground=motor.isGrounded;
    if(ground){grace=config.grace;wall=0;vertical=-2;}else grace-=dt;
    jumpQueue-=dt;
    if(charges<config.charges&&(reload-=dt)<=0){charges++;reload=config.recharge;}
    if(Press(Key.LeftCtrl)&&(infinite||charges>0)){
        dashDir=wish.sqrMagnitude>.1f?wish:transform.forward;dashTime=config.dashDuration;
        if(!infinite){if(charges==config.charges)reload=config.recharge;charges--;}
        Sound(2);kick=.035f;Burst(cam.transform.position+transform.forward,Flash,6);
    }
    slide-=dt;
    if(Press(Key.C)){
        if(ground){slide=.68f;velocity=(wish.sqrMagnitude>.1f?wish:transform.forward)*13;}
        else{slam=true;vertical=-29;}
    }
    if(slide<=0&&motor.height<1.8f&&Physics.SphereCast(transform.position+Vector3.up*.75f,.32f,Vector3.up,out _,.82f,1))slide=.04f;
    float height=slide>0?1:1.85f;
    if(motor.height!=height){motor.height=height;motor.center=Vector3.up*(height*.5f);}
    int side=0;RaycastHit hit=default;
    if(!ground&&!slam&&vertical<3&&wall<config.wallTime&&input.y>0&&Held(Key.Space)){
        for(int s=-1;s<=1;s+=2)if(Physics.Raycast(transform.position+Vector3.up,transform.right*s,out hit,.8f,1)&&Mathf.Abs(hit.normal.y)<.12f){side=s;break;}
    }
    if(side!=0){wall+=dt;vertical=-.75f;wish=Vector3.ProjectOnPlane(transform.forward,hit.normal).normalized;}
    tilt=Mathf.Lerp(tilt,-side*8,dt*10);
    if(jumpQueue>0&&(grace>0||side!=0)){
        jumpQueue=grace=0;vertical=Mathf.Sqrt(2*config.jump*config.gravity);Sound(1);
        if(side!=0)velocity+=hit.normal*7;
        if(slide>0){velocity*=1.14f;slide=0;ground=false;}
    }
    if(slide<=0){
        float target=Held(Key.LeftShift)||side!=0?config.sprint:config.walk;
        if(!ground&&Vector3.Dot(wish,velocity)>0)target=Mathf.Max(target,velocity.magnitude*Mathf.Exp(-.23f*dt));
        velocity=Vector3.MoveTowards(velocity,wish*target,dt*(ground?75:input.sqrMagnitude>0?23:1.4f));
    }
    if(slide>0)velocity=Vector3.MoveTowards(velocity,wish*8,dt*6);
    vertical-=config.gravity*dt;
    Vector3 displacement=(velocity+Vector3.up*vertical)*dt;
    if(dashTime>0){displacement=dashDir*(config.dash*Mathf.Min(dt,dashTime)/config.dashDuration);dashTime-=dt;velocity=dashDir*config.sprint;vertical=0;}
    var flags=motor.Move(displacement);
    if((flags&CollisionFlags.Above)!=0)vertical=Mathf.Min(vertical,0);
    if(motor.isGrounded&&!ground&&vertical< -5){
        kick=.065f;Sound(3);Burst(transform.position+Vector3.up*.12f,Cement,7);
        if(slam){Pulse(transform.position,3,30);slam=false;}
    }
    if(motor.isGrounded)slam=false;
    if(motor.isGrounded&&velocity.magnitude>2&&(step-=dt)<0){Sound(0);step=3/velocity.magnitude;}
 }
 void Look(float dt){
    impulse=Mathf.MoveTowards(impulse,0,dt*5);kick=Mathf.MoveTowards(kick,0,dt*.4f);
    cam.transform.SetPositionAndRotation(transform.position+Vector3.up*(motor.height-.18f-kick),
        Quaternion.Euler(pitch+Mathf.Sin(clock*163)*impulse*shake*2,yaw,tilt+Mathf.Cos(clock*117)*shake*impulse));
    float target=Camera.HorizontalToVerticalFieldOfView(fov+(dashTime>0?9:Mathf.Clamp(velocity.magnitude-6,0,4)),cam.aspect);
    cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,target,dt*10);
 }
 void Damage(Vector3 source,float amount){
    if(god||ended||guard>0||transform.position.z< -18)return;
    guard=config.protection;hurt=.45f;damageAngle=Vector3.SignedAngle(transform.forward,source-transform.position,Vector3.up);
    lost+=Mathf.Min(hp,amount);hp=Mathf.Max(0,hp-amount);impulse=.8f;
    if(hp<=0){streak=0;End();}
 }
 GameObject Part(Transform owner,Paint paint,Vector3 pos,Vector3 scale,PrimitiveType type=PrimitiveType.Cube,float roll=0){
    var o=new GameObject(paint.ToString(),typeof(MeshFilter),typeof(MeshRenderer));
    if(!shapes.TryGetValue(type,out var mesh)){
        var src=GameObject.CreatePrimitive(type);src.SetActive(false);mesh=src.GetComponent<MeshFilter>().sharedMesh;Destroy(src);shapes[type]=mesh;
    }
    o.GetComponent<MeshFilter>().sharedMesh=mesh;var r=o.GetComponent<MeshRenderer>();art.Bind(r,paint);
    o.transform.SetParent(owner,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.transform.localRotation=Quaternion.Euler(0,0,roll);
    return o;
 }
 readonly Dictionary<PrimitiveType,Mesh> shapes=new();
}
}
