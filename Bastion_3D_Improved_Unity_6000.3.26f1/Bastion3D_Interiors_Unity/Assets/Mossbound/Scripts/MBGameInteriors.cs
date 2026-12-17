using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Mossbound {
public sealed partial class MBGame {
 public bool InteriorOpen {get;private set;}
 bool transitioning;
 Scene outdoorScene;
 Scene roomScene;
 Vector2 outdoorPosition;
 Vector3 outdoorCameraPosition;
 Quaternion outdoorCameraRotation;
 readonly bool[] npcClaimed=new bool[5];
 readonly List<Renderer> hiddenRenderers=new List<Renderer>();
 readonly List<Light> hiddenLights=new List<Light>();
 bool savedCameraEnabled,savedListenerEnabled;
 AudioListener outdoorListener;
 public string InteriorStats=>"HP "+Mathf.CeilToInt(hp)+" / "+(int)maxHp+"    |    "+coins+" coins    |    Stage "+stage+" / "+StageCap;
 int trackedBuilding;
 void ResetInteriorEvents(){trackedBuilding=0;Array.Clear(npcClaimed,0,npcClaimed.Length);}
 void BuildEntrances(){
  for(int i=0;i<5;i++){
   Mark(MBBuildings.Names[i]+" entrance",MBBuildings.Doors[i],new Vector2(1.35f,.6f),new Color(.27f,.82f,.77f));
   var marker=Sprite("Entrance beacon "+(i+1),Ring(),MBBuildings.Doors[i]+Vector2.down*.6f);marker.transform.localScale=Vector3.one*1.8f;marker.color=new Color(.55f,1,.85f);
  }
 }
 int NearbyBuilding(){for(int i=0;i<5;i++)if(Vector2.Distance(position,MBBuildings.Doors[i])<1.45f)return i;return -1;}
 bool TryEnterBuilding(){int id=NearbyBuilding();if(id<0||!MBInput.Down(KeyCode.F))return false;
  if(!Application.CanStreamedLevelBeLoaded(MBBuildings.Scenes[id])){Toast("Interior scene missing. Stop Play, then Bastion 3D > Install Building Interiors.");return false;}
  StartCoroutine(EnterInterior(id));return true;
 }
 IEnumerator EnterInterior(int id){
  if(transitioning||InteriorOpen)yield break;transitioning=true;InteriorOpen=true;
  outdoorScene=gameObject.scene;outdoorPosition=position;outdoorCameraPosition=cam.transform.position;outdoorCameraRotation=cam.transform.rotation;
  AsyncOperation op=null;try{op=SceneManager.LoadSceneAsync(MBBuildings.Scenes[id],LoadSceneMode.Additive);}catch(Exception e){Debug.LogException(e);}
  if(op==null){InteriorOpen=transitioning=false;Toast("Could not load the interior. Check the scene list.");yield break;}
  yield return op;roomScene=SceneManager.GetSceneByName(MBBuildings.Scenes[id]);
  MBInteriorController controller=null;
  if(roomScene.IsValid())foreach(var root in roomScene.GetRootGameObjects()){controller=root.GetComponentInChildren<MBInteriorController>();if(controller!=null)break;}
  if(controller==null){if(roomScene.IsValid())yield return SceneManager.UnloadSceneAsync(roomScene);InteriorOpen=transitioning=false;Toast("Interior controller missing. Reinstall the building scenes.");yield break;}
  HideOutdoor();SceneManager.SetActiveScene(roomScene);controller.Connect(this);transitioning=false;
 }
 void HideOutdoor(){
  hiddenRenderers.Clear();foreach(var r in GetComponentsInChildren<Renderer>(true))if(r.enabled){hiddenRenderers.Add(r);r.enabled=false;}
  hiddenLights.Clear();foreach(var l in GetComponentsInChildren<Light>(true))if(l.enabled){hiddenLights.Add(l);l.enabled=false;}
  savedCameraEnabled=cam.enabled;cam.enabled=false;outdoorListener=cam.GetComponent<AudioListener>();savedListenerEnabled=outdoorListener!=null&&outdoorListener.enabled;if(outdoorListener!=null)outdoorListener.enabled=false;
 }
 public void ExitInterior(){if(InteriorOpen&&!transitioning)StartCoroutine(ReturnOutside());}
 IEnumerator ReturnOutside(){
  transitioning=true;SceneManager.SetActiveScene(outdoorScene);
  var op=SceneManager.UnloadSceneAsync(roomScene);if(op!=null)yield return op;
  position=outdoorPosition;cameraVelocity=Vector3.zero;cam.transform.SetPositionAndRotation(outdoorCameraPosition,outdoorCameraRotation);
  foreach(var r in hiddenRenderers)if(r!=null)r.enabled=true;foreach(var l in hiddenLights)if(l!=null)l.enabled=true;
  cam.enabled=savedCameraEnabled;if(outdoorListener!=null)outdoorListener.enabled=savedListenerEnabled;
  UpdateActorVisuals(0,false);navTimer=0;InteriorOpen=transitioning=false;Toast("Returned to "+"your last outdoor position. Survival resumed.");
 }
 public string TriggerNPC(int id){
  if(id<0||id>=npcClaimed.Length)return "Stay safe out there.";
  if(npcClaimed[id])return "We've completed your "+MBBuildings.Roles[id].ToLower()+" for this run. Keep defending the outpost!";
  npcClaimed[id]=true;Sound("upgrade");
  switch(id){
   case 0:coins+=60;totalEarned+=60;return "Welcome to command. Defend the bunker, earn coins from monsters, and reinforce your outpost. Take 60 coins for your first deployment.";
   case 1:if(gunRank<5){gunRank++;return "Your weapon is calibrated. Weapon training increased by one rank, improving damage and fire rate.";}coins+=60;totalEarned+=60;return "Your weapon is already at maximum rank. Take 60 coins in spare parts instead.";
   case 2:maxHp=Mathf.Min(240,maxHp+15);hp=maxHp;return "Medical check complete. Up to +15 maximum health (cap 240), and your health is fully restored.";
   case 3:coins+=80;totalEarned+=80;return "Supply allocation approved. You received 80 coins for buildings, turrets or reinforcements. Press E outside to spend them.";
   default:bool trained=squadRank<4;if(trained)squadRank++;foreach(var a in allies)if(a.hp>0)a.hp=AllyMax;return (trained?"Squad training increased by one rank. ":"Your squad is already at maximum rank. ")+"Living soldiers have been healed; future recruits benefit too.";
  }
 }
 void DrawEntranceUI(float width){
  int id=NearbyBuilding();
  if(id>=0){Panel(new Rect(width/2-235,511,470,60));Label(width/2-217,520,438,"[ F ] ENTER "+MBBuildings.Names[id].ToUpper()+"\nOutdoor combat pauses while you are inside.",smallStyle);}
  Vector2 offset=MBBuildings.Doors[trackedBuilding]-position;
  string vertical=offset.y>1?"N":offset.y< -1?"S":"";
  string horizontal=offset.x>1?"E":offset.x< -1?"W":"";
  int completed=0;
  foreach(bool claimed in npcClaimed)if(claimed)completed++;
  Panel(new Rect(18,195,265,83));
  Label(30,200,245,"TAB  /  Track next building    "+completed+" of 5",smallStyle);
  Label(30,223,245,MBBuildings.Names[trackedBuilding]+"   "+vertical+horizontal+"   "+Mathf.RoundToInt(offset.magnitude)+" m",bodyStyle);
  Label(30,252,245,npcClaimed[trackedBuilding]?"NPC reward collected":"NPC reward available",smallStyle);
  for(int i=0;i<5;i++){var p=UIWorld(MBBuildings.Doors[i],Screen.height/720f);if(OnScreen(p,width))Label(p.x-70,p.y,160,MBBuildings.Names[i]+" [F]",smallStyle);}
 }
}
}
