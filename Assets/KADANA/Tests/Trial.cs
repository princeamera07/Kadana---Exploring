using UnityEngine;
using System.Collections;
namespace Kadana {
public partial class Lab {
 void Check(bool ok,string title){Debug.Log("TRIAL "+(ok?"PASS ":"FAIL ")+title);}
 void SetBenchmark(int id){
    Restart();god=true;Style(id);stageMove=Vector2.zero;stageFixed=false;
    motor.enabled=false;transform.position=new(0,.05f,1);motor.enabled=true;
    for(int i=0;i<24;i++)Spawn(i%3);
    int index=0;
    foreach(var f in pool)if(f.live){
        f.agent.Warp(new Vector3((index%6-2.5f)*1.36f,0,5+index/6*2.4f));index++;
    }
 }
 IEnumerator Trial(){
    Application.runInBackground=true;
    yield return null;
    Debug.Log($"TRIAL {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} vSync={QualitySettings.vSyncCount}");
    Check(deck.Count==10,"Basic roster");
    for(int i=1;i<4;i++){encounter=i;Restart();Check(deck.Count==new[]{10,18,38,72}[i],"Roster "+i);}
    encounter=2;Restart();
    motor.enabled=false;transform.position=new(0,.05f,1);motor.enabled=true;Look(0);
    freeze=true;god=true;
    for(int i=0;i<16;i++)Spawn(i%3);
    Check(active==16,"Navigation spawns");
    for(int i=0;i<pool.Count;i++){
        var a=pool[i].agent;
        a.Warp(new Vector3((i%4-1.5f)*2,0,5+i/4*3));
        a.transform.rotation=Quaternion.Euler(0,180,0);
    }
    yield return null;View(5);yield return null;
    var before=cam.transform.position;var health=pool[0].life;
    Check(art.profiles.Length==4,"Four styles");
    yield return Capture();
    Check(cam.transform.position==before&&pool[0].life==health&&active==16,"Capture invariants");
    for(int i=0;i<art.profiles.Length;i++){
        Style(i);
        bool ink=i%2==0;
        Check(art.IsInk==ink && garden.gameObject.activeSelf==ink && ads.gameObject.activeSelf!=ink &&
            pool.TrueForAll(f=>f.brush.gameObject.activeSelf==ink&&f.badge.gameObject.activeSelf!=ink),
            art.Current.name+" character and district family");
        if(i>=2)Check(System.Array.TrueForAll(art.Current.surfaces,m=>m.IsKeywordEnabled("KADANA_TEXELS") &&
            m.GetTexture("_Tile")?.filterMode==FilterMode.Point)&&
            System.Array.TrueForAll(art.Current.marks,m=>m.IsKeywordEnabled("KADANA_TEXELS")),
            art.Current.name+" point tiles and effects");
        for(int f=0;f<20;f++)yield return null;
        double t=Time.realtimeSinceStartupAsDouble;
        for(int f=0;f<120;f++)yield return null;
        Debug.Log($"TRIAL {art.Current.name} {120/(Time.realtimeSinceStartupAsDouble-t):F1} fps draws {draws.LastValue} tris {triangles.LastValue}");
    }
    View(-1);Style(0);yield return null;
    pool[0].agent.Warp(new Vector3(0,0,2.65f));
    queued=0;buffer=1;
    yield return new WaitForSeconds(.4f);
    Check(pool[0].life==35,"Single katana contact");
    queued=1;buffer=1;
    yield return new WaitForSeconds(1);
    Check(!pool[0].live&&kills==1,"Hammer kill");
    foreach(var e in pool)if(e.live)Wound(e,500,2);
    Check(streak==16&&Rank(streak)==2,"Streak");
    god=false;Damage(Vector3.forward,200);Check(ended&&hp==0&&streak==0,"Death");
    Restart();Check(hp==100&&active==0&&!ended,"Restart");
    freeze=false;motor.enabled=false;transform.position=new(0,.05f,1);motor.enabled=true;
    yield return new WaitForSeconds(6);
    Debug.Log($"TRIAL Live enemies {active} health {hp}");Check(hp<100,"Live AI damage");
    // Measure a second window with unpaused navigation and animated attacks.
    for(int id=0;id<art.profiles.Length;id++){
        staging=true;SetBenchmark(id);
        for(int f=0;f<30;f++)yield return null;
        double begin=Time.realtimeSinceStartupAsDouble,last=begin,maxMs=0;
        int slow=0;
        for(int f=0;f<240;f++){
            yield return null;
            double now=Time.realtimeSinceStartupAsDouble,ms=(now-last)*1000;last=now;
            if(ms>16.667)slow++;maxMs=System.Math.Max(maxMs,ms);
        }
        Debug.Log($"TRIAL live {art.Current.name} {active} agents {240/(last-begin):F1} fps, {slow}/240 frames above 16.67ms, worst {maxMs:F1}ms");
    }
    staging=false;
    Debug.Log("TRIAL DONE");
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying=false;
#else
    Application.Quit();
#endif
 }
}
}
