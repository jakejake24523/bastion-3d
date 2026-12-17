using System;
using System.Collections.Generic;
using UnityEngine;
namespace Mossbound {
[Serializable] public sealed class MBAsset { public string name; public MBAsset(string value){name=value;} }
/// <summary>Real mesh models. Game coordinates use XY as the ground, with negative Z as height.</summary>
[ExecuteAlways]
public sealed class MBVisual : MonoBehaviour {
 [Serializable] public class Part {public Renderer renderer;public Color baseColor;}
 [SerializeField] List<Part> parts=new List<Part>();
 [SerializeField] Color tint=Color.white;
 [SerializeField] string assetName;
 [SerializeField] Transform rig,leftLeg,rightLeg,leftArm,rightArm;
 MaterialPropertyBlock block;
 public int sortingOrder { get;set; } // Kept for migration; mesh depth is handled by the camera.
 public Color color {get{return tint;}set{if(tint==value)return;tint=value;Apply();}}
 public MBAsset sprite {set{if(value==null)return;Animate(value.name);} }
 public void Configure(string asset,Material material){assetName=asset;MBModels.Build(this,asset,material);Apply();}
 public void Register(Renderer r,Color c){parts.Add(new Part{renderer=r,baseColor=c});}
 public void Joints(Transform root,Transform ll=null,Transform rl=null,Transform la=null,Transform ra=null){rig=root;leftLeg=ll;rightLeg=rl;leftArm=la;rightArm=ra;}
 void OnEnable(){Apply();}
 void Apply(){if(block==null)block=new MaterialPropertyBlock();foreach(var p in parts){if(p.renderer==null)continue;block.Clear();MBRendering.SetTint(block,p.baseColor*tint);p.renderer.SetPropertyBlock(block);}}
 public void Face(Vector2 forward){if(rig!=null&&forward.sqrMagnitude>.001f)rig.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(forward.y,forward.x)*Mathf.Rad2Deg+90);}
 void Animate(string frame){
  if(rig==null)return;
  if(frame.StartsWith("hero_")||frame.StartsWith("ally_")){
   if(frame.Contains("_down_"))Face(Vector2.down);else if(frame.Contains("_up_"))Face(Vector2.up);else if(frame.Contains("_left_"))Face(Vector2.left);else Face(Vector2.right);
  }
  int index;string last=frame.Substring(frame.LastIndexOf('_')+1);bool walk=int.TryParse(last,out index);float a=walk?Mathf.Sin(index*Mathf.PI/3)*26:0;
  if(leftLeg!=null)leftLeg.localRotation=Quaternion.Euler(a,0,0);if(rightLeg!=null)rightLeg.localRotation=Quaternion.Euler(-a,0,0);
  if(leftArm!=null)leftArm.localRotation=Quaternion.Euler(-a*.5f,0,0);if(rightArm!=null)rightArm.localRotation=Quaternion.Euler(a*.5f,0,0);
 }
}
public static class MBModels {
 // Explicit component references preserve primitive support in stripped builds.
 static readonly Type[] Keep={typeof(MeshFilter),typeof(MeshRenderer),typeof(BoxCollider),typeof(SphereCollider),typeof(CapsuleCollider)};
 static Color Hex(string s){Color c;ColorUtility.TryParseHtmlString("#"+s,out c);return c;}
 static Vector3 P(float x,float forward,float height){return new Vector3(x,forward,-height);}
 static Transform Group(Transform parent,string name,Vector3 local){var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=local;return g.transform;}
 static Transform Piece(MBVisual owner,Material mat,Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Color color,Vector3 rotation=default(Vector3)){
  var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.transform.localRotation=Quaternion.Euler(rotation);
  var collider=g.GetComponent<Collider>();if(collider!=null){collider.enabled=false;if(Application.isPlaying)UnityEngine.Object.Destroy(collider);else UnityEngine.Object.DestroyImmediate(collider);}
  var r=g.GetComponent<Renderer>();r.sharedMaterial=mat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;r.receiveShadows=true;owner.Register(r,color);return g.transform;
 }
 static Transform Box(MBVisual o,Material m,Transform p,string name,float x,float y,float h,float w,float d,float height,string color){return Piece(o,m,p,name,PrimitiveType.Cube,P(x,y,h),new Vector3(w,d,height),Hex(color));}
 static Transform Orb(MBVisual o,Material m,Transform p,string name,float x,float y,float h,float w,float d,float height,string color){return Piece(o,m,p,name,PrimitiveType.Sphere,P(x,y,h),new Vector3(w,d,height),Hex(color));}
 public static void Build(MBVisual o,string asset,Material m){
  Transform root=Group(o.transform,"Model rig",Vector3.zero);o.Joints(root);
  if(asset.StartsWith("hero")||asset.StartsWith("ally")){Human(o,m,root,asset.StartsWith("ally"));return;}
  if(asset.StartsWith("enemy_")){int kind=int.Parse(asset.Split('_')[1]);Monster(o,m,root,kind);return;}
  if(asset.StartsWith("facility_")){Facility(o,m,root,int.Parse(asset.Substring(9)));return;}
  if(asset=="solid") {Box(o,m,root,"Surface marking",0,0,.012f,1,1,.015f,"FFFFFF");return;}
  if(asset=="ring"){for(int i=0;i<16;i++){float a=i*Mathf.PI/8;var t=Box(o,m,root,"Reticle segment",Mathf.Cos(a)*.25f,Mathf.Sin(a)*.25f,.035f,.09f,.025f,.02f,"FFFFFF");t.localRotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg+90);}return;}
  if(asset=="turret_base"){root.localPosition=new Vector3(0,-.5f,0);
   Box(o,m,root,"Foundation",0,.5f,.15f,1.5f,1.5f,.3f,"354958");Box(o,m,root,"Armor ring",0,.5f,.4f,1.2f,1.2f,.3f,"748A89");Orb(o,m,root,"Bearing",0,.5f,.65f,.9f,.9f,.3f,"233746");
   for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Box(o,m,root,"Anchor bolt",i*.52f,.5f+j*.52f,.57f,.12f,.12f,.1f,"D4BA73");return;
  }
  if(asset=="turret_gun"||asset=="rifle"){
   float s=1;root.localScale=Vector3.one*s;Box(o,m,root,"Receiver",-.12f,0,.78f,.75f,.38f,.32f,"344B5B");Box(o,m,root,"Top plate",-.18f,0,.97f,.65f,.32f,.08f,"839899");Box(o,m,root,"Ammo box",-.2f,.3f,.73f,.35f,.26f,.3f,"B3944B");
   foreach(float y in asset=="rifle"?new[]{0f}:new[]{-.16f,.16f}){Box(o,m,root,"Barrel",.58f,y,.83f,.85f,.11f,.12f,"526B79");Box(o,m,root,"Muzzle",1.02f,y,.83f,.2f,.19f,.18f,"192E40");}Box(o,m,root,"Optic",-.1f,0,1.1f,.2f,.19f,.14f,"79CBD2");return;
  }
  if(asset=="bullet"){Box(o,m,root,"Tracer",0,0,.6f,.65f,.08f,.08f,"FFE4A3");return;}
  if(asset=="acid"){Orb(o,m,root,"Acid orb",0,0,.7f,.45f,.45f,.45f,"C1E26A");Orb(o,m,root,"Acid core",0,-.12f,.84f,.19f,.19f,.19f,"F2F3B3");return;}
  if(asset=="coin"){Piece(o,m,root,"Coin",PrimitiveType.Cylinder,P(0,0,.45f),new Vector3(.42f,.05f,.42f),Hex("F1C661"),new Vector3(90,0,0));return;}
  if(asset=="health"){Box(o,m,root,"Medkit case",0,0,.35f,.62f,.44f,.5f,"E4E6D8");Box(o,m,root,"Medical cross",0,-.23f,.36f,.34f,.03f,.09f,"D56159");Box(o,m,root,"Medical cross",0,-.23f,.36f,.09f,.03f,.34f,"D56159");return;}
  if(asset=="sandbags"){for(int row=0;row<2;row++)for(int i=0;i<4;i++)Orb(o,m,root,"Sandbag",(i-1.5f)*.7f+(row==1?.12f:0),.35f,row*.3f+.2f,.8f,.65f,.4f,"A89C72");return;}
  if(asset=="crate"){Box(o,m,root,"Supply crate",0,.45f,.55f,1.2f,1,1.1f,"66735E");foreach(float x in new[]{-.4f,.4f})Box(o,m,root,"Steel band",x,.45f,.57f,.1f,1.02f,1.15f,"B4B494");return;}
  if(asset.StartsWith("tree")){Piece(o,m,root,"Trunk",PrimitiveType.Cylinder,P(0,.1f,1),new Vector3(.3f,1,.3f),Hex("6F5B44"),new Vector3(90,0,0));Orb(o,m,root,"Canopy",0,.1f,2.5f,2.5f,2.2f,2.5f,"527B60");Orb(o,m,root,"Canopy highlight",-.4f,-.3f,3,1.6f,1.6f,1.6f,"74956B");return;}
  if(asset.StartsWith("car")){Box(o,m,root,"Chassis",0,.9f,.3f,1.1f,2,.4f,"344452");Box(o,m,root,"Body",0,.9f,.6f,1,1.9f,.5f,"9A6155");Box(o,m,root,"Cabin",0,1,.98f,.88f,.95f,.5f,"5C7D88");Box(o,m,root,"Roof",0,1,1.26f,.9f,.98f,.07f,"B57963");foreach(float x in new[]{-.57f,.57f})foreach(float y in new[]{.35f,1.6f})Orb(o,m,root,"Wheel",x,y,.3f,.2f,.45f,.45f,"263846");return;}
  if(asset=="lamp"){Box(o,m,root,"Lamp pole",0,0,1.25f,.12f,.12f,2.5f,"3D5360");Box(o,m,root,"Lamp head",0,0,2.55f,.44f,.44f,.2f,"E4CF96");return;}
  if(asset.StartsWith("house")){Box(o,m,root,"House walls",0,1.9f,1.5f,4.1f,3.5f,3,"A5AA98");Box(o,m,root,"Roof",0,1.9f,3.2f,4.6f,3.9f,.4f,"596A70");Box(o,m,root,"Door",0,.12f,.8f,.75f,.06f,1.6f,"3E5966");foreach(float x in new[]{-1.3f,1.3f})Box(o,m,root,"Window",x,.1f,1.8f,.7f,.07f,.8f,"8AC1CC");return;}
  Box(o,m,root,"Prop",0,0,.3f,1,1,.6f,"8B997F");
 }
 static void Human(MBVisual o,Material m,Transform r,bool ally){string armor=ally?"436E8A":"4E626D",trim=ally?"72CCD8":"D9B86A";
  Box(o,m,r,"Armored torso",0,0,1.16f,.68f,.42f,.62f,armor);Box(o,m,r,"Chest plate",0,-.25f,1.2f,.55f,.14f,.42f,"8A9EA0");Box(o,m,r,"Chest insignia",0,-.33f,1.3f,.12f,.04f,.16f,trim);
  Box(o,m,r,"Utility belt",0,0,.83f,.71f,.47f,.14f,"293E4B");for(int i=-1;i<=1;i++)Box(o,m,r,"Belt pouch",i*.22f,-.28f,.83f,.15f,.12f,.17f,"AD9C6B");
  Orb(o,m,r,"Helmet",0,0,1.77f,.63f,.59f,.61f,armor);Box(o,m,r,"Visor",0,-.29f,1.78f,.5f,.13f,.19f,ally?"91E4F0":"EBCA78");Box(o,m,r,"Respirator",0,-.32f,1.58f,.3f,.19f,.2f,"263D4C");Box(o,m,r,"Helmet stripe",0,-.03f,2.04f,.13f,.45f,.05f,trim);
  Box(o,m,r,"Backpack",0,.33f,1.13f,.53f,.3f,.55f,"354B51");Box(o,m,r,"Power cell",0,.5f,1.2f,.16f,.06f,.25f,trim);
  Transform[] legs=new Transform[2],arms=new Transform[2];for(int i=0;i<2;i++){float x=i==0?-.22f:.22f;
   legs[i]=Group(r,"Animated leg",P(x,0,.78f));Box(o,m,legs[i],"Thigh",0,0,-.15f,.25f,.3f,.37f,"344B59");Box(o,m,legs[i],"Knee plate",0,-.17f,-.32f,.26f,.12f,.18f,armor);Box(o,m,legs[i],"Shin",0,0,-.46f,.24f,.27f,.31f,armor);Box(o,m,legs[i],"Boot",0,-.08f,-.65f,.3f,.48f,.2f,"213541");
   arms[i]=Group(r,"Animated arm",P(x*2.0f,0,1.35f));Box(o,m,arms[i],"Shoulder pad",0,0,0,.28f,.42f,.3f,armor);Box(o,m,arms[i],"Arm",0,-.02f,-.28f,.2f,.25f,.35f,"6D8387");Box(o,m,arms[i],"Glove",0,-.07f,-.5f,.23f,.28f,.2f,"263B46");
  }o.Joints(r,legs[0],legs[1],arms[0],arms[1]);
 }
 static void Monster(MBVisual o,Material m,Transform r,int kind){
  string skin=kind==0?"707E75":kind==1?"64748A":kind==2?"5F9273":kind==3?"7A6C68":kind==4?"745FA1":"885F59";string glow=kind==2?"D3EF7A":kind==4?"B1A0F2":kind==5?"FFAE58":"ECA86B";
  if(kind==1){Orb(o,m,r,"Skitterer carapace",0,.15f,.6f,1.1f,1.35f,.6f,skin);Orb(o,m,r,"Head",0,-.6f,.45f,.65f,.5f,.4f,"324654");for(int i=0;i<3;i++)foreach(float side in new[]{-1f,1f}){var t=Box(o,m,r,"Segmented leg",side*.75f,-.4f+i*.4f,.3f,.8f,.12f,.14f,skin);t.localRotation=Quaternion.Euler(0,side*18,side*(i-1)*22);}foreach(float x in new[]{-.2f,.2f})Orb(o,m,r,"Eye",x,-.86f,.5f,.16f,.1f,.12f,glow);return;}
  Orb(o,m,r,"Torso",0,0,1,.9f,.65f,1.1f,skin);Orb(o,m,r,"Head",0,-.13f,1.7f,.75f,.65f,.65f,skin);
  foreach(float x in new[]{-.19f,.19f})Box(o,m,r,"Eye",x,-.46f,1.8f,.14f,.08f,.1f,glow);Box(o,m,r,"Jaw",0,-.38f,1.5f,.45f,.2f,.17f,"2E3E49");
  Transform[] legs=new Transform[2],arms=new Transform[2];for(int i=0;i<2;i++){float side=i==0?-1:1;legs[i]=Group(r,"Animated monster leg",P(side*.25f,0,.65f));Box(o,m,legs[i],"Lower limb",0,0,-.25f,.3f,.38f,.55f,skin);Box(o,m,legs[i],"Clawed foot",0,-.2f,-.52f,.36f,.65f,.18f,"34454E");arms[i]=Group(r,"Animated monster arm",P(side*.6f,0,1.2f));Orb(o,m,arms[i],"Shoulder",0,0,0,.4f,.5f,.5f,skin);Box(o,m,arms[i],"Forearm",0,-.08f,-.38f,.25f,.32f,.55f,skin);for(int j=0;j<3;j++)Box(o,m,arms[i],"Claw",(j-1)*.11f,-.22f,-.68f,.055f,.25f,.24f,"DFD6AB");}
  if(kind==0||kind==3){foreach(float side in new[]{-1f,1f}){Box(o,m,r,"Shoulder armor",side*.55f,0,1.48f,.55f,.66f,.25f,"4B6070");for(int i=0;i<3;i++){var spike=Box(o,m,r,"Armor spike",side*(.4f+i*.14f),.02f,1.8f,.1f,.13f,.55f,"BDBEA9");spike.localRotation=Quaternion.Euler(0,side*18,0);}}Box(o,m,r,"Sternum armor",0,-.39f,1.12f,.62f,.15f,.45f,"596D77");}
  if(kind==2)Orb(o,m,r,"Acid bladder",0,-.43f,1.07f,.64f,.36f,.64f,glow);
  if(kind==3){r.localScale=Vector3.one*1.2f;Box(o,m,r,"Titan reactor",0,-.49f,1.1f,.32f,.14f,.28f,glow);}
  if(kind==4){foreach(float side in new[]{-1f,1f}){var fin=Box(o,m,r,"Phase fin",side*.55f,.24f,1.55f,.15f,.5f,1.4f,"8F7BB5");fin.localRotation=Quaternion.Euler(0,side*27,0);}Orb(o,m,r,"Phase core",0,-.4f,1.1f,.36f,.24f,.36f,glow);}
  if(kind==5){Orb(o,m,r,"Volatile tank",0,.5f,1.1f,.8f,.55f,1.1f,"BC713E");Box(o,m,r,"Warning core",0,-.4f,1.05f,.5f,.15f,.42f,glow);for(int i=0;i<3;i++)Box(o,m,r,"Hazard stripe",0,-.5f,.92f+i*.13f,.52f,.04f,.05f,"3A3A36");}
  o.Joints(r,legs[0],legs[1],arms[0],arms[1]);
 }
 static void Facility(MBVisual o,Material m,Transform r,int kind){string stripe=kind==0?"C4B877":kind==1?"D69E55":kind==2?"D77672":"77BAC6";
  Box(o,m,r,"Foundation",0,1.5f,.12f,5.8f,3.4f,.24f,"3D525E");Box(o,m,r,"Fortified walls",0,1.5f,1.2f,5.2f,2.8f,2.25f,"71858A");Box(o,m,r,"Roof plate",0,1.5f,2.45f,5.7f,3.2f,.3f,"415C6C");Box(o,m,r,"Roof trim",0,-.15f,2.45f,5.7f,.1f,.2f,stripe);Box(o,m,r,"Door",0,.05f,.85f,1,.09f,1.7f,"2A434F");
  for(int i=0;i<5;i++)Box(o,m,r,"Door slat",0,-.02f,.2f+i*.28f,.86f,.04f,.09f,"8B9DA0");foreach(float x in new[]{-1.8f,1.8f}){Box(o,m,r,"Window frame",x,.04f,1.35f,1.1f,.12f,.9f,"304B5D");Box(o,m,r,"Window glass",x,-.03f,1.35f,.85f,.04f,.65f,"8CBCC8");}
  Box(o,m,r,"Solar panel",-1.6f,1.5f,2.67f,1.4f,1.6f,.12f,"365571");for(int i=0;i<4;i++)Box(o,m,r,"Solar cell strip",-2.1f+i*.32f,1.5f,2.74f,.04f,1.5f,.02f,"86A9B4");
  Box(o,m,r,"Vent",1.7f,1.7f,2.85f,.9f,1.1f,.45f,"758C8F");for(int i=0;i<4;i++)Box(o,m,r,"Vent slit",1.7f,1.35f+i*.2f,3.09f,.7f,.07f,.02f,"304650");Box(o,m,r,"Antenna",2.1f,2.6f,3.6f,.07f,.07f,2,"C2C6AC");Orb(o,m,r,"Beacon",2.1f,2.6f,4.65f,.18f,.18f,.18f,stripe);
  Box(o,m,r,"Facility insignia",0,1.4f,2.69f,.7f,.7f,.12f,stripe);if(kind==2){Box(o,m,r,"Medical mark",0,1.4f,2.78f,.2f,.58f,.05f,"F0EEE0");Box(o,m,r,"Medical mark",0,1.4f,2.78f,.58f,.2f,.05f,"F0EEE0");}
 }
}
}
