using UnityEngine;
using Unity.Profiling;
using System.Collections;
using System.IO;
namespace Kadana {
public partial class Lab {
 bool panel,paused,overlay,noHud,capturing;
 int frames,view=-1;
 float realTime,fps;
 Vector2 scroll;
 ProfilerRecorder draws,triangles;
 void OnEnable(){
    draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
    triangles=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
 }
 void ReleaseCounters(){draws.Dispose();triangles.Dispose();}
 void Sample(){frames++;realTime+=Time.unscaledDeltaTime;fps=Mathf.Lerp(fps,1/Mathf.Max(.001f,Time.unscaledDeltaTime),.13f);}
 readonly string[] labels={"Street","Interior","Contact","Cut","Impact","Crowd","Aerial"};
 readonly Vector3[] eyes={new(0,1.65f,-14),new(1,1.7f,38),new(0,1.6f,2),new(-2,1.6f,8),new(2,1.6f,8),new(0,3,-3),new(0,18,-1)};
 readonly Vector3[] aims={new(0,2,9),new(0,1,23),new(0,1.45f,4),new(0,1,10),new(0,.45f,10),new(0,1,12),new(0,0,12)};
 public void View(int id){
    view=id;
    if(id<0){Look(0);Animate(0);return;}
    cam.transform.position=eyes[id];cam.transform.LookAt(aims[id]);
    if(id==3||id==4){
        int saved=attack;float time=attackLeft,len=duration;bool was=big;
        attack=id-3;big=id==4;duration=1;attackLeft=.64f;Animate(0);attack=saved;big=was;duration=len;attackLeft=time;
    }else Animate(0);
 }
 public IEnumerator Capture(){
    capturing=true;Time.timeScale=0;
#if UNITY_EDITOR
    bool asyncBefore=UnityEditor.ShaderUtil.allowAsyncCompilation;
    UnityEditor.ShaderUtil.allowAsyncCompilation=false;
#endif
    int old=art.index;float power=art.power,fog=art.fog,outline=art.outline;var shadows=art.shadows;
    string name=System.DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
    string folder=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Comparisons",name);
    try{
        try{Directory.CreateDirectory(folder);}
        catch(System.UnauthorizedAccessException){
            folder=Path.Combine(Application.persistentDataPath,"Comparisons",name);
            Directory.CreateDirectory(folder);
        }
        for(int i=0;i<art.profiles.Length;i++){
            Style(i);
            for(int warm=0;warm<5;warm++)yield return null;
#if UNITY_EDITOR
            while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;
#endif
            yield return new WaitForEndOfFrame();
            var tex=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,(view<0?"Live":labels[view])+"-"+i+"-"+art.Current.name+".png"),tex.EncodeToPNG());
            Destroy(tex);
        }
        Debug.Log("Kadana captures "+folder);
    }finally{
        #if UNITY_EDITOR
        UnityEditor.ShaderUtil.allowAsyncCompilation=asyncBefore;
        #endif
        Style(old);art.power=power;art.fog=fog;art.outline=outline;art.shadows=shadows;art.Apply();capturing=false;
    }
 }
 GUIStyle textStyle;
 void RectFill(float x,float y,float w,float h,Color c){
    GUI.color=gray?new Color(c.grayscale,c.grayscale,c.grayscale,c.a):c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
 }
 void Label(float x,float y,string value,int size,Color color){
    textStyle??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
    textStyle.fontSize=size;textStyle.normal.textColor=Color.black;GUI.Label(new Rect(x+1,y+1,850,45),value,textStyle);
    textStyle.normal.textColor=gray?Color.white:color;GUI.Label(new Rect(x,y,850,45),value,textStyle);
 }
 float Slider(string name,float val,float min,float max){
    GUILayout.Label(name+"    "+val.ToString("0.###"));return GUILayout.HorizontalSlider(val,min,max);
 }
 void OnGUI(){
    if(!motor||capturing)return;
    float scale=Mathf.Clamp(Screen.height/820f,.7f,2);
    GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
    float w=Screen.width/scale,h=Screen.height/scale,x=w/2,y=h/2;
    Color c=art.Current.accent,white=Color.white;
    if(!noHud&&!ended){
        if(hurt>0||hp<25){
            var matrix=GUI.matrix;GUIUtility.RotateAroundPivot(damageAngle,new Vector2(x,y));RectFill(x-45,y-88,90,6,Color.red);GUI.matrix=matrix;
            RectFill(0,h-7,w,7,Color.red);
        }

        RectFill(x-7,y-1,14,2,Color.black);RectFill(x-1,y-7,2,14,Color.black);RectFill(x-2,y-2,4,4,white);
        if(art.IsInk){for(int i=0;i<6;i++)RectFill(19+i*3,h-100+i*12,241-i*3,14,new Color(.06f,.045f,.04f,.94f));}
        else RectFill(23,h-100,244,76,new Color(.035f,.035f,.06f,.84f));
        Label(35,h-97,$"{hp:0}   /   {(weapon==0?"KATANA":"HAMMER")}",21,white);
        RectFill(37,h-61,214*hp/config.health,6,hp<25?Color.red:c);
        for(int i=0;i<charges;i++)RectFill(37+i*54,h-44,49,5,white);
        Label(w-231,24,$"{points:000000}    /    {kills} K",21,white);
        if(streak>0){
            Label(w-231,56,ranks[Rank(streak)]+"   "+streak,26,c);
            RectFill(w-228,100,191*remaining/config.windows[Rank(streak)],5,c);
        }
        if(!started)Label(x-190,h-73,"CROSS THE LINE    /    E   HEAL    /    TAB   LAB",15,white);
    }
    if(!panel&&!noHud&&!paused&&!ended)ShortcutGuide(w,h);
    if(overlay)Label(18,10,$"{art.Current.name}  /  {fps:0} fps   avg {frames/Mathf.Max(.001f,realTime):0}   {Time.unscaledDeltaTime*1000:0.0} ms   {active} live\nDraws {draws.LastValue}   Triangles {triangles.LastValue}",14,white);
    if(ended||paused){
        RectFill(x-233,y-125,466,250,new Color(.03f,.03f,.07f,.94f));
        Label(x-205,y-104,ended?(hp>0?"SECTOR CLEAR":"FALLEN"):"PAUSED",26,c);
        Label(x-205,y-52,$"{elapsed:0.0}s    /    {kills} kills    /    {best} best    /    {ranks[Rank(best)]}",17,white);
        Label(x-205,y-15,$"{lost:0} damage    /    {100f*hits/Mathf.Max(1,shots):0}% accuracy    /    {points} pts",16,white);
        Label(x-205,y+29,$"{frames/Mathf.Max(.001f,realTime):0} avg fps     R   RESTART     TAB   LAB",15,c);
    }
    if(!panel)return;
    RectFill(8,8,338,h-16,new Color(.032f,.046f,.073f,.97f));
    GUILayout.BeginArea(new Rect(21,16,314,h-36));scroll=GUILayout.BeginScrollView(scroll);
    GUILayout.Label("K A D A N A     /     ART LAB      +      "+art.Current.name);
    for(int i=0;i<art.profiles.Length;i+=2){
        GUILayout.BeginHorizontal();
        for(int j=i;j<Mathf.Min(i+2,art.profiles.Length);j++)
            if(GUILayout.Button("F"+(j+1)+"   "+art.profiles[j].name,GUILayout.Width(139)))Style(j);
        GUILayout.EndHorizontal();
    }
    gray=GUILayout.Toggle(gray,"Greyscale     G");
    reduced=GUILayout.Toggle(reduced,"Reduce impact flashes");
    GUILayout.Label("ENCOUNTER    /    starts fresh on selection");
    GUILayout.BeginHorizontal();for(int i=0;i<5;i++)if(GUILayout.Button(new[]{"Basic","Move","Chaos","Stress","Loop"}[i])){encounter=i;Restart();}GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();if(GUILayout.Button("Reset encounter"))Restart();
    if(GUILayout.Button("Restart level")){
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(gameObject.scene.path,new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
#else
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
#endif
    }
    GUILayout.EndHorizontal();
    GUILayout.BeginHorizontal();for(int i=0;i<3;i++)if(GUILayout.Button(new[]{"Infected +","Runner +","Brute +"}[i]))Spawn(i);GUILayout.EndHorizontal();
    god=GUILayout.Toggle(god,"Invincible");infinite=GUILayout.Toggle(infinite,"Infinite dash");freeze=GUILayout.Toggle(freeze,"Freeze AI");
    noHud=GUILayout.Toggle(noHud,"Hide HUD    F8");overlay=GUILayout.Toggle(overlay,"Performance    F7");lines=GUILayout.Toggle(lines,"Speed lines");
    GUILayout.Label("FROZEN VIEWS    /    Esc to return");
    for(int i=0;i<8;i+=4){
        GUILayout.BeginHorizontal();for(int j=i;j<i+4;j++)if(GUILayout.Button(j==7?"Player":labels[j]))View(j==7?-1:j);GUILayout.EndHorizontal();
    }
    if(GUILayout.Button("Capture all styles     F9"))StartCoroutine(Capture());
    GUI.changed=false;
    art.power=Slider("Sun",art.power,0,3);art.fog=Slider("Fog",art.fog,0,.08f);art.outline=Slider("Edge",art.outline,0,1.4f);
    if(GUILayout.Button("Shadow    "+art.shadows)){art.shadows=(LightShadows)(((int)art.shadows+1)%3);art.Apply();}
    if(GUI.changed)art.Apply();
    fx=Slider("Effects",fx,0,2);gore=Slider("Blood",gore,0,2);limit=Mathf.RoundToInt(Slider("Active cap",limit,1,64));
    aggression=Slider("Aggression",aggression,.2f,2);speed=Slider("Time",speed,.1f,1.5f);
    shake=Slider("Shake",shake,0,2);fov=Slider("Horizontal FOV",fov,70,120);sensitivity=Slider("Mouse",sensitivity,.01f,.3f);
    GUILayout.EndScrollView();GUILayout.EndArea();
 }
}
}
