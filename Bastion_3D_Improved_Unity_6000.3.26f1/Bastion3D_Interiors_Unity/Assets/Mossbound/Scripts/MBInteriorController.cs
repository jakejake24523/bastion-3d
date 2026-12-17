using System.Collections.Generic;
using UnityEngine;
namespace Mossbound {
/// <summary>One instance per separate interior scene. XY floor; negative Z is height.</summary>
public sealed class MBInteriorController : MonoBehaviour {
 [Range(0,4)] public int buildingId;
 MBGame game;Material surface;Camera roomCamera;MBVisual actor;
 Vector2 position=new Vector2(8,1.6f),npcPosition;Vector2 facing=Vector2.up;
 readonly List<Rect> obstacles=new List<Rect>();
 readonly List<Material> materials=new List<Material>();
 bool connected,dialogue,triggered,leaving,paused;float animation;
 readonly MBAsset[,] walkFrames=new MBAsset[4,7];
 string message="";GUIStyle heading,body,small;
 static readonly string[] Accents={"D1AD62","69BED1","8CD5BD","DBA26A","9AAAD4"};
 Color Hex(string value){Color c;ColorUtility.TryParseHtmlString("#"+value,out c);return c;}
 public void Connect(MBGame owner){
  game=owner;buildingId=Mathf.Clamp(buildingId,0,4);surface=new Material(MBRendering.FindShader());MBRendering.Configure(surface);materials.Add(surface);
  string[] directions={"down","left","right","up"};
  for(int d=0;d<directions.Length;d++)
   for(int frame=0;frame<7;frame++)
    walkFrames[d,frame]=new MBAsset("hero_"+directions[d]+"_"+(frame==6?"idle":frame.ToString()));
  BuildRoom();actor=Model("Survivor","hero_up_idle",position);actor.transform.localScale=Vector3.one*.75f;
  var c=new GameObject("Interior Camera");c.transform.SetParent(transform);c.tag="MainCamera";roomCamera=c.AddComponent<Camera>();roomCamera.orthographic=true;roomCamera.orthographicSize=8.7f;roomCamera.nearClipPlane=.1f;roomCamera.farClipPlane=100;roomCamera.backgroundColor=Hex("101C29");roomCamera.clearFlags=CameraClearFlags.SolidColor;
  c.transform.position=new Vector3(8,-3,-18);c.transform.rotation=Quaternion.LookRotation(new Vector3(0,9,18),Vector3.up);c.AddComponent<AudioListener>();c.AddComponent<MBPipelineCamera>();
  var lightObject=new GameObject("Interior key light");lightObject.transform.SetParent(transform);lightObject.transform.rotation=Quaternion.Euler(25,-25,0);var light=lightObject.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.25f;light.color=Hex("FFE5BE");light.shadows=LightShadows.Soft;RenderSettings.sun=light;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=Hex("71818E");
  connected=true;
 }
 GameObject Box(string name,float x,float y,float h,float w,float d,float height,string color,bool block=false){
  var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(transform,false);o.transform.localPosition=new Vector3(x,y,-h);o.transform.localScale=new Vector3(w,d,height);
  var collider=o.GetComponent<Collider>();collider.enabled=false;Destroy(collider);var renderer=o.GetComponent<Renderer>();renderer.sharedMaterial=surface;var props=new MaterialPropertyBlock();MBRendering.SetTint(props,Hex(color));renderer.SetPropertyBlock(props);
  if(block)obstacles.Add(new Rect(x-w*.5f,y-d*.5f,w,d));return o;
 }
 MBVisual Model(string name,string asset,Vector2 p){var o=new GameObject(name);o.transform.SetParent(transform,false);o.transform.localPosition=new Vector3(p.x,p.y,-.05f);var v=o.AddComponent<MBVisual>();v.Configure(asset,surface);return v;}
 void TextSign(string text,float x,float y,float h,float size,string color){
  var o=new GameObject("Sign "+text);o.transform.SetParent(transform,false);o.transform.localPosition=new Vector3(x,y,-h);o.transform.localRotation=Quaternion.Euler(0,180,0);var t=o.AddComponent<TextMesh>();t.text=text;t.fontSize=48;t.characterSize=size;t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.color=Hex(color);
  // Face the tilted overhead camera; signs stay legible over the furniture.
  o.transform.rotation=Quaternion.LookRotation(new Vector3(0,9,18),Vector3.up);
 }
 void Desk(float x,float y,string name,string accent){
  Box(name,x,y,.85f,3,1.3f,.18f,"506472",true);
  foreach(float dx in new[]{-1.2f,1.2f})foreach(float dy in new[]{-.45f,.45f})Box("Desk leg",x+dx,y+dy,.4f,.12f,.12f,.8f,"293E4B");
  Box("Monitor frame",x+.55f,y+.25f,1.22f,.9f,.12f,.65f,"1D303E");Box("Monitor glow",x+.55f,y+.18f,1.22f,.76f,.025f,.48f,accent);
  Box("Keyboard",x+.55f,y-.25f,.97f,.7f,.24f,.05f,"BAC4BD");Box("Paperwork",x-.7f,y-.1f,.98f,.6f,.7f,.04f,"DFD6BC");
 }
 void Bed(float x,float y,bool medical){
  Box("Bed frame",x,y,.4f,1.9f,3,.28f,"536575",true);Box("Mattress",x,y,.62f,1.7f,2.8f,.3f,"DCDCD0");Box("Blanket",x,y-.45f,.81f,1.73f,1.8f,.15f,medical?"69AFA7":"6E7F99");Box("Pillow",x,y+1,.85f,1.2f,.55f,.2f,"F0EAD7");
  foreach(float dx in new[]{-.8f,.8f})foreach(float dy in new[]{-1.2f,1.2f})Box("Bed foot",x+dx,y+dy,.18f,.14f,.14f,.35f,"253E4F");
 }
 void Shelf(float x,float y,string accent){
  Box("Storage rack",x,y,.85f,2.5f,1,1.7f,"344957",true);
  for(int row=0;row<3;row++){Box("Shelf trim",x,y-.52f,.2f+row*.6f,2.5f,.09f,.08f,"9AA99D");for(int col=0;col<3;col++)Box("Supply container",x-.8f+col*.8f,y-.53f,.42f+row*.6f,.6f,.12f,.32f,col==1?accent:"687E77");}
 }
 void BuildRoom(){
  string accent=Accents[buildingId];
  // Individually tiled floor, perimeter trim and roofless walls leave the room visible.
  Box("Foundation",8,6,-.15f,16.5f,12.5f,.3f,"142735");
  for(int x=0;x<16;x++)for(int y=0;y<12;y++)Box("Floor tile",x+.5f,y+.5f,0,.97f,.97f,.06f,(x+y)%2==0?"485D67":"40555F");
  Box("North wall",8,12,1.3f,16.4f,.35f,2.6f,"647786");
  Box("West wall",0,6,.65f,.3f,12,1.3f,"536977");Box("East wall",16,6,.65f,.3f,12,1.3f,"536977");
  Box("South wall left",3.3f,0,.35f,6.6f,.3f,.7f,"536977");Box("South wall right",12.7f,0,.35f,6.6f,.3f,.7f,"536977");
  Box("Entry mat",8,1,.06f,2.6f,1.6f,.06f,accent);Box("Exit threshold",8,.2f,.08f,2.6f,.25f,.08f,"9BF2D6");
  for(int x=2;x<16;x+=4){Box("Window frame",x,11.75f,1.7f,2.3f,.15f,1.2f,"253D51");Box("Window glass",x,11.65f,1.7f,2.05f,.04f,.98f,"7AB5C2");Box("Window mullion",x,11.6f,1.7f,.08f,.05f,1,"D8D6BD");}
  Box("Wall accent stripe",8,11.78f,.5f,15.7f,.05f,.18f,accent);
  for(int x=1;x<=15;x+=14)for(int y=2;y<=10;y+=4){Box("Light housing",x,y,1.4f,.25f,.6f,.15f,"DADDC6");Box("Light face",x,y-.1f,1.5f,.27f,.45f,.04f,accent);}
  npcPosition=new Vector2(8,7.1f);
  if(buildingId==0){
   Desk(8,9.6f,"Command console",accent);Box("Tactical table",3.4f,6,.7f,3.1f,2.2f,1.4f,"334D5A",true);Box("Map surface",3.4f,6,1.43f,2.9f,2,.04f,"80A99C");
   for(int i=0;i<5;i++)Box("Map building",2.5f+(i%3)*.75f,5.55f+(i/3)*.8f,1.55f,.4f,.4f,.22f,i%2==0?"E3BC75":"9CDDE0");Shelf(13,9.5f,accent);Shelf(13,6.5f,accent);
  }else if(buildingId==1){
   Desk(8,9.6f,"Calibration bench",accent);Shelf(3,9.6f,accent);Shelf(13,9.6f,accent);
   Box("Engine workbench",3.5f,5.5f,.65f,3,2,1.3f,"526575",true);Model("Turret assembly","turret_gun",new Vector2(3.5f,5.5f));
   for(int i=0;i<3;i++){Box("Tool board",13,4.8f+i*.65f,.8f,2.4f,.35f,.35f,"2A3F4F",true);Model("Spare rifle","rifle",new Vector2(13,4.8f+i*.65f));}
  }else if(buildingId==2){
   Bed(3.2f,7,true);Bed(12.8f,7,true);Desk(8,10,"Medical station",accent);Model("First aid supplies","health",new Vector2(6.9f,9.8f));
   Shelf(3,10.5f,accent);Shelf(13,10.5f,accent);
   Box("Medical emblem horizontal",8,11.5f,2,.8f,.1f,.24f,"F4EEE0");Box("Medical emblem vertical",8,11.49f,2,.24f,.12f,.8f,"F4EEE0");
  }else if(buildingId==3){
   Desk(8,9.6f,"Supply counter",accent);for(int y=4;y<=10;y+=3){Shelf(2.8f,y,accent);Shelf(13.2f,y,accent);}
   Box("Cargo pallet",5,4,.15f,1.5f,1.5f,.3f,"9C805B",true);Model("Secured supply crate","crate",new Vector2(5,3.8f));
  }else{
   Bed(3.2f,8,false);Bed(12.8f,8,false);Shelf(3,4.2f,accent);Shelf(13,4.2f,accent);Desk(8,10,"Sergeant's desk",accent);
   Box("Training rug",8,5,.07f,4,3,.06f,"637386");for(int i=0;i<3;i++)Box("Training stripe",7+i,5,.11f,.1f,2.7f,.03f,"A0B0B4");
  }
  var npc=Model(MBBuildings.People[buildingId],"ally_down_idle",npcPosition);npc.transform.localScale=Vector3.one*.8f;npc.color=Hex(accent);obstacles.Add(new Rect(npcPosition.x-.35f,npcPosition.y-.35f,.7f,.7f));
  var ring=Model("NPC trigger radius marker","ring",npcPosition+Vector2.down*.8f);ring.transform.localScale=Vector3.one*2;ring.color=Hex(accent);
  TextSign(MBBuildings.Names[buildingId].ToUpper(),8,11.7f,3,.045f,"F3DFC2");
 }
 bool Blocked(Vector2 p){if(p.x<.55f||p.x>15.45f||p.y<.45f||p.y>11.45f)return true;foreach(var r in obstacles)if(p.x+.28f>r.xMin&&p.x-.28f<r.xMax&&p.y+.28f>r.yMin&&p.y-.28f<r.yMax)return true;return false;}
 void Update(){
  if(!connected||leaving)return;
  roomCamera.orthographicSize=Mathf.Max(8.7f,9.2f/roomCamera.aspect);
  if(MBInput.Down(KeyCode.Escape)){if(dialogue)dialogue=false;else paused=!paused;return;}
  if(dialogue){if(MBInput.Down(KeyCode.F)||MBInput.Down(KeyCode.Return))dialogue=false;return;}if(paused)return;
  if(MBInput.Down(KeyCode.F)&&Vector2.Distance(position,new Vector2(8,.8f))<1.65f){Leave();return;}
  var input=new Vector2((MBInput.Held(KeyCode.D)||MBInput.Held(KeyCode.RightArrow)?1:0)-(MBInput.Held(KeyCode.A)||MBInput.Held(KeyCode.LeftArrow)?1:0),(MBInput.Held(KeyCode.W)||MBInput.Held(KeyCode.UpArrow)?1:0)-(MBInput.Held(KeyCode.S)||MBInput.Held(KeyCode.DownArrow)?1:0));input=Vector2.ClampMagnitude(input,1);
  float dt=Mathf.Min(Time.deltaTime,.04f);var delta=input*4.6f*dt;Vector2 before=position;
  var next=position+new Vector2(delta.x,0);if(!Blocked(next))position=next;next=position+new Vector2(0,delta.y);if(!Blocked(next))position=next;
  bool walking=(position-before).sqrMagnitude>.00001f;if(walking)facing=input;animation+=dt;
  int direction=Mathf.Abs(facing.x)>Mathf.Abs(facing.y)?(facing.x>0?2:1):(facing.y>0?3:0);
  actor.sprite=walkFrames[direction,walking?(int)(animation*10)%6:6];
  actor.transform.localPosition=new Vector3(position.x,position.y,-.05f);
  float distance=Vector2.Distance(position,npcPosition);
  if(distance<1.65f&&(!triggered||MBInput.Down(KeyCode.F))){triggered=true;message=game.TriggerNPC(buildingId);dialogue=true;}
 }
 void Leave(){if(leaving)return;leaving=true;game.ExitInterior();}
 void OnApplicationFocus(bool focus){if(!focus&&connected)paused=true;}
 void OnGUI(){
  if(!connected)return;var previous=GUI.matrix;float scale=Mathf.Min(Screen.height/720f,Screen.width/660f);GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,Vector3.one*scale);float w=Screen.width/scale;
  if(heading==null){heading=new GUIStyle(GUI.skin.label){fontSize=23,fontStyle=FontStyle.Bold,wordWrap=true};heading.normal.textColor=new Color(1,.9f,.7f);body=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};body.normal.textColor=Color.white;small=new GUIStyle(body){fontSize=14};}
  GUI.Box(new Rect(18,18,w-36,108),GUIContent.none);GUI.Label(new Rect(34,29,w-68,35),MBBuildings.Names[buildingId].ToUpper()+"  /  SAFE INTERIOR",heading);GUI.Label(new Rect(34,65,w-68,30),game.InteriorStats,body);GUI.Label(new Rect(34,96,w-68,26),"Outdoor combat and stage timer paused. NPC rewards: once per run.",small);
  var p=roomCamera.WorldToScreenPoint(new Vector3(npcPosition.x,npcPosition.y,-2));GUI.Label(new Rect(p.x/scale-110,(Screen.height-p.y)/scale,240,55),MBBuildings.People[buildingId]+"\n"+MBBuildings.Roles[buildingId],small);
  GUI.Box(new Rect(18,640,w-36,60),GUIContent.none);GUI.Label(new Rect(32,651,w-64,45),"WASD / arrows: walk   |   Approach the NPC to trigger an event   |   F at south door: exit",small);
  if(!dialogue&&!paused&&Vector2.Distance(position,new Vector2(8,.8f))<1.65f){if(GUI.Button(new Rect(w/2-160,575,320,45),"[ F ] RETURN OUTSIDE"))Leave();}
  if(dialogue){float left=w/2-300;GUI.Box(new Rect(left,400,600,228),GUIContent.none);GUI.Label(new Rect(left+22,416,556,36),MBBuildings.People[buildingId],heading);GUI.Label(new Rect(left+22,458,556,105),message,body);if(GUI.Button(new Rect(left+22,574,556,38),"CONTINUE  [ F / Enter ]"))dialogue=false;}
  if(paused){GUI.Box(new Rect(w/2-210,260,420,180),"PAUSED");if(GUI.Button(new Rect(w/2-180,305,360,45),"RESUME  [ Esc ]"))paused=false;if(GUI.Button(new Rect(w/2-180,365,360,45),"RETURN OUTSIDE"))Leave();}
  if(leaving)GUI.Label(new Rect(w/2-160,300,320,50),"Returning outside...",heading);
  GUI.matrix=previous;
 }
 void OnDestroy(){foreach(var m in materials)if(m!=null)Destroy(m);}
}
}
