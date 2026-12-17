using System;
using System.Collections.Generic;
using UnityEngine;
namespace Mossbound {
/// <summary>Bastion: Last Light. Standalone top-down wave survival, no external packages.</summary>
public sealed partial class MBGame : MonoBehaviour {
 const int W=64,H=48; const float Speed=4.6f;
 readonly Vector2 spawn=new Vector2(32,18);readonly Rect coreRect=new Rect(29.4f,24.2f,5.2f,2.8f);
 readonly List<Rect> obstacles=new List<Rect>();readonly List<Enemy> enemies=new List<Enemy>();readonly List<Bullet> bullets=new List<Bullet>();readonly List<Floater> floaters=new List<Floater>();readonly List<FX> effects=new List<FX>();readonly List<Ally> allies=new List<Ally>();readonly List<Tower> towers=new List<Tower>();
 readonly Dictionary<string,MBAsset> art=new Dictionary<string,MBAsset>();readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
 readonly List<UnityEngine.Object> owned=new List<UnityEngine.Object>();readonly int[,] tile=new int[W,H];readonly bool[,] open=new bool[W,H];int[,] baseField,playerField;
 Camera cam;Material material;MBVisual hero,gun,aimCursor;MBAsset[,] heroWalk=new MBAsset[4,6],enemyFrames=new MBAsset[6,4];MBAsset[] heroIdle=new MBAsset[4];MBVisual[] facilities=new MBVisual[4];
 AudioSource audioSource;Texture2D ground,white,map;Vector2 position,aim=Vector2.right;Vector3 cameraVelocity;
 bool ready,started,paused,shop,over,victory,sound=true,activeWave,shotgun,cannon;int shopTab,stage,remaining,spawned,kills,weapon,gunRank=1,coreRank=1,workshopRank,medicRank,mintRank,squadRank=1,direction;
 float hp=120,maxHp=120,coreHp=500,coreMax=500,fireTimer,dashTimer,dashTime,hurtTime,spawnTimer,prepTimer=20,animationTime,navTimer,elapsed,toastTimer,screenFlash;string toast="";
 long coins,totalEarned;System.Random rng=new System.Random(431);MBMode mode=MBMode.Normal;int combo;float comboTimer,overdriveTimer,overdriveTime;readonly List<MedDrop> medDrops=new List<MedDrop>();
 class MedDrop {public Vector2 p;public float life=25;public MBVisual view;}
 int StageLimit=>MBRules.Limit(mode);string StageCap=>StageLimit==0?"ENDLESS":StageLimit.ToString();
 string BestKey=>MBRules.BestKey(mode);bool FacilitiesOnline=>coreHp>0;int WorkRank=>FacilitiesOnline?workshopRank:0;
 GUIStyle titleStyle,bodyStyle,smallStyle,buttonStyle;Texture2D panelTex,buttonTex,accentTex;
 class Enemy {public bool dead,arming;public float fuse;public float special,burst;public Vector2 p;public float hp,maxHp,speed,radius,attack,shot,anim,flash;public int kind,reward;public MBVisual view;}
 class Bullet {public Vector2 p,v;public float damage,life=2.2f,radius;public bool hostile,explosive;public MBVisual view;}
 class Ally {public Vector2 p;public float hp=100,fire;public MBVisual view,gun;}
 class Tower {public Vector2 p;public int rank;public float hp,fire;public MBVisual view,gun;public bool Built=>rank>0;public float MaxHp=>140+rank*60;}
 class FX {public MBVisual view;public Vector2 v;public float life,maxLife;public bool ring;}
 class Floater {public Vector2 p;public string text;public Color color;public float life=1;}
 void Awake(){
  Application.targetFrameRate=60;var template=Resources.Load<Material>("Mossbound/Materials/ModelSurface");Shader shader=MBRendering.FindShader();if(shader==null||!MBRendering.KnownPipeline){Debug.LogError("Run Bastion 3D > Repair Materials & Camera to configure the active pipeline.");enabled=false;return;}material=template!=null?new Material(template):new Material(shader);owned.Add(material);MBRendering.Configure(material);
  ground=Resources.Load<Texture2D>("Mossbound/Art/ground");if(ground==null){Debug.LogError("Copy the full Assets/Mossbound folder, including Resources.");enabled=false;return;}
  cam=Camera.main;if(cam==null){var g=new GameObject("Main Camera");g.tag="MainCamera";cam=g.AddComponent<Camera>();g.AddComponent<AudioListener>();}cam.orthographic=true;cam.orthographicSize=10;cam.nearClipPlane=.1f;cam.farClipPlane=150;cam.transform.rotation=Quaternion.LookRotation(new Vector3(0,9,18),Vector3.up);cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.18f,.25f,.24f);
  if(cam.GetComponent<MBPipelineCamera>()==null)cam.gameObject.AddComponent<MBPipelineCamera>();
  SetupLights();BuildWorld();BuildEntrances();BuildNavigation();baseField=Field(coreRect.center,true);
  string[] dirs={"down","left","right","up"};for(int d=0;d<4;d++){heroIdle[d]=Art("hero_"+dirs[d]+"_idle");for(int f=0;f<6;f++)heroWalk[d,f]=Art("hero_"+dirs[d]+"_"+f);}
  for(int t=0;t<6;t++)for(int f=0;f<4;f++)enemyFrames[t,f]=Art("enemy_"+t+"_"+f);
  hero=Sprite("Survivor",heroIdle[0],spawn);hero.transform.localScale=Vector3.one*.75f;gun=Sprite("Player weapon",Art("rifle",true),spawn);gun.transform.localScale=Vector3.one*.7f;
  aimCursor=Sprite("Aim reticle",Ring(),spawn);aimCursor.sortingOrder=100;aimCursor.color=new Color(.98f,.82f,.46f,.8f);
  audioSource=gameObject.AddComponent<AudioSource>();audioSource.playOnAwake=false;audioSource.volume=.15f;foreach(string s in new[]{"shoot","hit","coin","upgrade","wave"})clips[s]=Resources.Load<AudioClip>("Mossbound/Audio/"+s);
  position=spawn;cam.transform.position=new Vector3(32,14,-18);MakeMap();UpdateActorVisuals(0,false);ready=true;
 }
 MBAsset Art(string name,bool centered=false){MBAsset value;if(!art.TryGetValue(name,out value)){value=new MBAsset(name);art[name]=value;}return value;}
 MBVisual Sprite(string name,MBAsset asset,Vector2 p){var o=new GameObject(name);o.transform.SetParent(transform);o.transform.position=new Vector3(p.x,p.y,0);var visual=o.AddComponent<MBVisual>();visual.Configure(asset.name,material);return visual;}
 int Depth(float y){return -Mathf.RoundToInt(y*10);}
 Texture2D Texture(Color c){var t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();owned.Add(t);return t;}
 MBAsset Solid(){return new MBAsset("solid");}
 MBAsset Ring(){return new MBAsset("ring");}
 void Mark(string name,Vector2 p,Vector2 size,Color c,int order=-1900){var sr=Sprite(name,Solid(),p);sr.transform.localScale=new Vector3(size.x,size.y,1);sr.color=c;sr.sortingOrder=order;}
 void Fill(int x0,int y0,int x1,int y1,int id){for(int x=x0;x<=x1;x++)for(int y=y0;y<=y1;y++)tile[x,y]=id;}
 void Prop(string name,string asset,Vector2 p,Rect collision){Sprite(name,Art(asset),p);if(collision.width>0)obstacles.Add(collision);}
 void BuildWorld(){
  Fill(28,0,35,H-1,1);Fill(0,20,W-1,27,1);Fill(17,11,46,37,2);Fill(28,11,35,37,1);Fill(17,20,46,27,1);
  var verts=new List<Vector3>();var uv=new List<Vector2>();var colors=new List<Color>();var triangles=new List<int>();
  for(int x=0;x<W;x++)for(int y=0;y<H;y++){int i=verts.Count;verts.Add(new Vector3(x,y,0));verts.Add(new Vector3(x+1,y,0));verts.Add(new Vector3(x+1,y+1,0));verts.Add(new Vector3(x,y+1,0));float u=tile[x,y]*.25f;uv.Add(new Vector2(u+.5f/128,.5f/32));uv.Add(new Vector2(u+.25f-.5f/128,.5f/32));uv.Add(new Vector2(u+.25f-.5f/128,1-.5f/32));uv.Add(new Vector2(u+.5f/128,1-.5f/32));for(int k=0;k<4;k++)colors.Add(Color.white);triangles.AddRange(new[]{i,i+2,i+1,i,i+3,i+2});}
  var mesh=new Mesh{name="Bastion ground"};mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);mesh.RecalculateBounds();mesh.RecalculateNormals();owned.Add(mesh);var go=new GameObject("Streets and compound");go.transform.SetParent(transform);go.AddComponent<MeshFilter>().sharedMesh=mesh;var mat=new Material(material);MBRendering.SetTexture(mat,ground);owned.Add(mat);var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=mat;mr.sortingOrder=-2000;
  for(int y=2;y<47;y+=3)if(y<10||y>38)Mark("Lane marking",new Vector2(32,y),new Vector2(.12f,1.5f),new Color(.8f,.75f,.5f));
  for(int x=2;x<63;x+=3)if(x<16||x>48)Mark("Lane marking",new Vector2(x,24),new Vector2(1.5f,.12f),new Color(.8f,.75f,.5f));
  facilities[0]=Sprite("Command bunker",Art("facility_0"),new Vector2(32,24));obstacles.Add(coreRect);
  facilities[1]=Sprite("Workshop",Art("facility_1"),new Vector2(22,24));obstacles.Add(new Rect(19.4f,24.2f,5.2f,2.8f));
  facilities[2]=Sprite("Infirmary",Art("facility_2"),new Vector2(42,24));obstacles.Add(new Rect(39.4f,24.2f,5.2f,2.8f));
  facilities[3]=Sprite("Supply depot",Art("facility_3"),new Vector2(32,32));obstacles.Add(new Rect(29.4f,32.2f,5.2f,2.8f));
  for(int x=17;x<=47;x+=3)if(x<27||x>36)foreach(int y in new[]{10,38})Prop("Sandbag wall","sandbags",new Vector2(x,y),new Rect(x-1.4f,y+.1f,2.8f,.65f));
  for(int y=13;y<37;y+=3)if(y<20||y>28)foreach(int x in new[]{16,48})Prop("Sandbag defense","sandbags",new Vector2(x,y),new Rect(x-1.4f,y+.1f,2.8f,.65f));
  foreach(var p in new[]{new Vector2(8,7),new Vector2(56,7),new Vector2(8,35),new Vector2(56,35)})Prop("Abandoned house","house_"+(p.y>30?(p.x>32?"3":"1"):"0"),p,new Rect(p.x-2,p.y+.3f,4,3.4f));
  foreach(var p in new[]{new Vector2(11,17),new Vector2(53,29),new Vector2(11,29),new Vector2(54,17)})Prop("Abandoned vehicle","car_0",p,new Rect(p.x-.5f,p.y+.1f,1,1.9f));
  foreach(var p in new[]{new Vector2(20,14),new Vector2(44,35),new Vector2(19,31),new Vector2(45,15)})Prop("Supply crate","crate",p,new Rect(p.x-.6f,p.y+.1f,1.2f,1));
  foreach(var p in new[]{new Vector2(4,14),new Vector2(60,32),new Vector2(10,43),new Vector2(55,43),new Vector2(18,43),new Vector2(46,5),new Vector2(20,5),new Vector2(59,14)})Prop("Overgrown tree","tree_0",p,new Rect(p.x-.25f,p.y+.1f,.5f,.5f));
  foreach(var p in new[]{new Vector2(27,13),new Vector2(37,13),new Vector2(27,36),new Vector2(37,36)})Prop("Compound lamp","lamp",p,new Rect(0,0,0,0));
  foreach(var p in new[]{new Vector2(24,18),new Vector2(40,18),new Vector2(24,32),new Vector2(40,32)}){Mark("Turret build pad",p,new Vector2(2.2f,2.2f),new Color(.39f,.47f,.43f));var t=new Tower{p=p};t.view=Sprite("Turret foundation",Art("turret_base"),p);t.gun=Sprite("Turret cannon",Art("turret_gun",true),p);t.gun.gameObject.SetActive(false);t.view.color=new Color(.5f,.6f,.55f,.5f);towers.Add(t);}
 }
 bool Blocked(Vector2 p,float radius=.28f){if(p.x<1.5f||p.x>W-1.5f||p.y<1.5f||p.y>H-1.5f)return true;foreach(var r in obstacles)if(p.x+radius>r.xMin&&p.x-radius<r.xMax&&p.y+radius>r.yMin&&p.y-radius<r.yMax)return true;return false;}
 Vector2 Move(Vector2 p,Vector2 delta,float radius){int n=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.10f));Vector2 step=delta/n;for(int i=0;i<n;i++){var next=p+new Vector2(step.x,0);if(!Blocked(next,radius))p=next;next=p+new Vector2(0,step.y);if(!Blocked(next,radius))p=next;}return p;}
 bool LineClear(Vector2 a,Vector2 b){int n=Mathf.CeilToInt(Vector2.Distance(a,b)*4);for(int i=1;i<n;i++){Vector2 p=Vector2.Lerp(a,b,(float)i/n);foreach(var r in obstacles)if(r.Contains(p))return false;}return true;}
 void BuildNavigation(){for(int x=0;x<W;x++)for(int y=0;y<H;y++)open[x,y]=!Blocked(new Vector2(x+.5f,y+.5f),.66f);}
 int[,] Field(Vector2 goal,bool core){var f=new int[W,H];for(int x=0;x<W;x++)for(int y=0;y<H;y++)f[x,y]=9999;var q=new Queue<Vector2Int>();
  if(core){for(int x=0;x<W;x++)for(int y=0;y<H;y++)if(open[x,y]&&ToCore(new Vector2(x+.5f,y+.5f))<1.8f){f[x,y]=0;q.Enqueue(new Vector2Int(x,y));}}
  else {int gx=Mathf.Clamp((int)goal.x,1,W-2),gy=Mathf.Clamp((int)goal.y,1,H-2);float best=999;Vector2Int seed=new Vector2Int(gx,gy);for(int dx=-2;dx<=2;dx++)for(int dy=-2;dy<=2;dy++){int x=gx+dx,y=gy+dy;if(x>=0&&x<W&&y>=0&&y<H&&open[x,y]&&dx*dx+dy*dy<best){best=dx*dx+dy*dy;seed=new Vector2Int(x,y);}}if(best<999){f[seed.x,seed.y]=0;q.Enqueue(seed);}}
  var dirs=new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};while(q.Count>0){var p=q.Dequeue();foreach(var d in dirs){var a=p+d;if(a.x<0||a.y<0||a.x>=W||a.y>=H||!open[a.x,a.y]||f[a.x,a.y]!=9999)continue;f[a.x,a.y]=f[p.x,p.y]+1;q.Enqueue(a);}}return f;
 }
 float ToCore(Vector2 p){return Vector2.Distance(p,new Vector2(Mathf.Clamp(p.x,coreRect.xMin,coreRect.xMax),Mathf.Clamp(p.y,coreRect.yMin,coreRect.yMax)));}
 Vector2 PathDirection(Vector2 p,int[,] field,Vector2 target){if(field==null)return (target-p).normalized;int x=Mathf.Clamp((int)p.x,1,W-2),y=Mathf.Clamp((int)p.y,1,H-2);int best=field[x,y];Vector2 next=p;
  foreach(var d in new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down}){int xx=x+d.x,yy=y+d.y;if(field[xx,yy]<best){best=field[xx,yy];next=new Vector2(xx+.5f,yy+.5f);}}
  if(next==p){if(best==0||LineClear(p,target))return (target-p).normalized;return Vector2.zero;}return (next-p).normalized;
 }
 void MakeMap(){map=new Texture2D(W,H);map.filterMode=FilterMode.Point;owned.Add(map);for(int x=0;x<W;x++)for(int y=0;y<H;y++)map.SetPixel(x,y,Blocked(new Vector2(x+.5f,y+.5f),.05f)?new Color(.6f,.54f,.4f):tile[x,y]==1?new Color(.4f,.47f,.45f):new Color(.23f,.33f,.28f));map.Apply();}
 void StartRun(){
  ResetInteriorEvents();
  foreach(var e in enemies)Destroy(e.view.gameObject);enemies.Clear();foreach(var b in bullets)Destroy(b.view.gameObject);bullets.Clear();foreach(var a in allies){Destroy(a.view.gameObject);Destroy(a.gun.gameObject);}allies.Clear();floaters.Clear();foreach(var fx in effects)Destroy(fx.view.gameObject);effects.Clear();
  foreach(var t in towers){t.rank=0;t.hp=0;t.fire=0;t.view.color=new Color(.5f,.6f,.55f,.5f);t.gun.gameObject.SetActive(false);}
  started=true;over=victory=paused=shop=activeWave=false;stage=remaining=spawned=kills=0;totalEarned=0;coins=MBRules.StartingCoins(mode);combo=0;comboTimer=overdriveTimer=overdriveTime=0;foreach(var d in medDrops)Destroy(d.view.gameObject);medDrops.Clear();weapon=0;gunRank=coreRank=squadRank=1;workshopRank=medicRank=mintRank=0;shotgun=cannon=false;hp=maxHp=120;coreHp=coreMax=500;position=spawn;dashTime=dashTimer=fireTimer=hurtTime=0;elapsed=0;prepTimer=25;navTimer=0;playerField=Field(position,false);cameraVelocity=Vector3.zero;cam.transform.position=new Vector3(32,12,-18);Toast(mode+" mode. "+coins+" coins. E: upgrades. Enter: begin. Q: Overdrive.");RefreshBuildings();
 }
 void Update(){if(!ready||InteriorOpen)return;float dt=Mathf.Min(Time.deltaTime,.04f);toastTimer-=Time.unscaledDeltaTime;screenFlash=Mathf.Max(0,screenFlash-dt*3);if(!started||over)return;
  if(MBInput.Down(KeyCode.Escape)){if(shop)shop=false;else paused=!paused;}
  if(MBInput.Down(KeyCode.E)&&!paused)shop=!shop;
  if(paused||shop){aimCursor.gameObject.SetActive(false);return;}
  if(MBInput.Down(KeyCode.Tab))trackedBuilding=(trackedBuilding+1)%MBBuildings.Doors.Length;
  if(TryEnterBuilding())return;
  if(!activeWave&&MBInput.Down(KeyCode.Return))BeginWave();
  elapsed+=dt;overdriveTimer=Mathf.Max(0,overdriveTimer-dt);overdriveTime=Mathf.Max(0,overdriveTime-dt);comboTimer-=dt;if(comboTimer<=0)combo=0;
  if(MBInput.Down(KeyCode.Q)&&overdriveTimer<=0){overdriveTime=7;overdriveTimer=28;Toast("OVERDRIVE: +40% weapon damage and faster fire for 7 seconds.");Sound("upgrade");}
  fireTimer-=dt;dashTimer-=dt;dashTime-=dt;hurtTime-=dt;navTimer-=dt;
  for(int k=0;k<3;k++)if(MBInput.Down((KeyCode)((int)KeyCode.Alpha1+k))&&(k==0||k==1&&shotgun||k==2&&cannon))weapon=k;
  if(MBInput.Down(KeyCode.Space)&&dashTimer<=0){dashTime=.16f;dashTimer=2.5f;hurtTime=.22f;}
  float x=(MBInput.Held(KeyCode.D)||MBInput.Held(KeyCode.RightArrow)?1:0)-(MBInput.Held(KeyCode.A)||MBInput.Held(KeyCode.LeftArrow)?1:0);float y=(MBInput.Held(KeyCode.W)||MBInput.Held(KeyCode.UpArrow)?1:0)-(MBInput.Held(KeyCode.S)||MBInput.Held(KeyCode.DownArrow)?1:0);Vector2 input=Vector2.ClampMagnitude(new Vector2(x,y),1);Vector2 before=position;position=Move(position,input*(dashTime>0?14:Speed)*dt,.28f);
  Ray ray=cam.ScreenPointToRay(new Vector3(MBInput.Mouse.x,MBInput.Mouse.y,0));float enter;Vector3 mouse=new Vector3(position.x,position.y,-.8f);if(new Plane(Vector3.forward,new Vector3(0,0,-.8f)).Raycast(ray,out enter))mouse=ray.GetPoint(enter);Vector2 aimPoint=new Vector2(mouse.x,mouse.y);Vector2 offset=aimPoint-(position);if(offset.sqrMagnitude>.01f)aim=offset.normalized;
  aimCursor.gameObject.SetActive(true);aimCursor.transform.position=new Vector3(mouse.x,mouse.y,-.8f);
  direction=Mathf.Abs(aim.x)>Mathf.Abs(aim.y)?(aim.x>0?2:1):(aim.y>0?3:0);
  if(MBInput.Button(0)&&fireTimer<=0&&!PointerOnUI())FirePlayer();
  if(navTimer<=0){playerField=Field(position,false);navTimer=.45f;}
  TickWave(dt);TickEnemies(dt);if(over)return;TickDefenses(dt);TickBullets(dt);if(over)return;TickHealing(dt);TickFX(dt);TickDrops(dt);
  for(int i=floaters.Count-1;i>=0;i--){floaters[i].life-=dt;floaters[i].p+=Vector2.up*dt*.6f;if(floaters[i].life<=0)floaters.RemoveAt(i);}
  UpdateActorVisuals(dt,(position-before).sqrMagnitude>.00001f);UpdateCamera(dt);
 }
 bool PointerOnUI(){float s=Screen.height/720f;Vector2 p=MBInput.Mouse;return p.y>Screen.height-95*s||p.y<75*s;}
 void UpdateCamera(float dt){float hx=cam.orthographicSize*cam.aspect;Vector3 goal=new Vector3(Mathf.Clamp(position.x+aim.x*1.3f,hx,W-hx),Mathf.Clamp(position.y+1.3f+aim.y*.7f,cam.orthographicSize,H-cam.orthographicSize)-9,-18);cam.transform.position=Vector3.SmoothDamp(cam.transform.position,goal,ref cameraVelocity,.14f,100,Mathf.Max(.001f,dt));}
 void UpdateActorVisuals(float dt,bool moving){animationTime+=dt;hero.sprite=moving?heroWalk[direction,(int)(animationTime*10)%6]:heroIdle[direction];hero.transform.position=new Vector3(position.x,position.y-.12f,-.1f);hero.sortingOrder=Depth(position.y)+1;hero.color=hurtTime>0&&Mathf.Sin(elapsed*45)>0?new Color(1,.6f,.5f):Color.white;gun.transform.position=(Vector3)(position+aim*.3f)+Vector3.back*.3f;gun.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);gun.sortingOrder=hero.sortingOrder+1;}
 float GunDamage=>(18+8*(gunRank-1)+5*WorkRank)*(overdriveTime>0?1.4f:1);
 void FirePlayer(){float damage=GunDamage;Vector2 from=position+aim*.55f;
  if(weapon==1){for(int i=-2;i<=2;i++)Emit(from,Rotate(aim,i*.12f),damage*.55f,false,14,false);fireTimer=Mathf.Max(.38f,.75f-gunRank*.04f);}
  else if(weapon==2){Emit(from,aim,damage*2.4f,false,12,true);fireTimer=Mathf.Max(.6f,1.05f-gunRank*.05f);}
  else {Emit(from,aim,damage,false,19,false);fireTimer=Mathf.Max(.11f,.25f-(gunRank-1)*.02f);}
  if(overdriveTime>0)fireTimer*=.65f;Sound("shoot");
 }
 Vector2 Rotate(Vector2 v,float radians){return new Vector2(v.x*Mathf.Cos(radians)-v.y*Mathf.Sin(radians),v.x*Mathf.Sin(radians)+v.y*Mathf.Cos(radians));}
 void Emit(Vector2 p,Vector2 dir,float damage,bool hostile,float speed,bool explosive){var sr=Sprite(hostile?"Acid shot":"Round",Art(hostile?"acid":"bullet",true),p);sr.transform.localScale=Vector3.one*(hostile?.5f:explosive?.9f:.5f);sr.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);sr.sortingOrder=50;sr.transform.position=new Vector3(p.x,p.y,-.55f);bullets.Add(new Bullet{p=p,v=dir*speed,damage=damage,hostile=hostile,explosive=explosive,radius=hostile?.22f:.12f,view=sr});}
 void BeginWave(){if(activeWave||(StageLimit>0&&stage>=StageLimit)||over)return;stage++;activeWave=true;remaining=MBRules.WaveCount(stage);spawned=0;spawnTimer=.6f;Sound("wave");Toast("STAGE "+stage+(stage%5==0?" - TITAN INCOMING":" - defend the command bunker"));}
 void TickWave(float dt){if(!activeWave){prepTimer-=dt;if(prepTimer<=0)BeginWave();return;}spawnTimer-=dt;if(remaining>0&&spawnTimer<=0&&enemies.Count<28){SpawnEnemy();remaining--;spawned++;spawnTimer=Mathf.Max(.4f,1.25f-stage*.065f);}if(remaining==0&&enemies.Count==0)ClearWave();}
 void SpawnEnemy(){int kind=stage%5==0&&spawned==0?3:stage>=6&&rng.NextDouble()<.20?5:stage>=4&&rng.NextDouble()<.22?4:stage>=3&&rng.NextDouble()<.25?2:stage>=2&&rng.NextDouble()<.35?1:0;Vector2 p=Vector2.zero;
  for(int tries=0;tries<100;tries++){int side=rng.Next(4);p=side==0?new Vector2(3,rng.Next(4,H-4)+.5f):side==1?new Vector2(W-3,rng.Next(4,H-4)+.5f):side==2?new Vector2(rng.Next(4,W-4)+.5f,3):new Vector2(rng.Next(4,W-4)+.5f,H-3);if(!Blocked(p,.7f)&&baseField[(int)p.x,(int)p.y]<9999)break;}
  if(Blocked(p,.7f)||baseField[(int)p.x,(int)p.y]>=9999)p=new Vector2(32.5f,3.5f);
  float h=(kind==3?650:kind==2?68:kind==1?35:kind==4?58:kind==5?95:48)*MBRules.HealthScale(mode,stage);var e=new Enemy{p=p,kind=kind,hp=h,maxHp=h,radius=kind==3?.62f:.32f,speed=kind==3?1.1f:kind==1?2.65f:kind==2?1.3f:kind==4?2.2f:kind==5?1.8f:1.55f,special=2.5f,reward=kind==3?85:kind==2?14:kind==1?9:kind==4?16:kind==5?18:7,shot=2};e.view=Sprite("Monster",enemyFrames[kind,0],p);e.view.transform.localScale=Vector3.one*(kind==3?1.3f:.72f);enemies.Add(e);
 }
 void TickEnemies(float dt){foreach(var e in enemies){e.attack-=dt;e.shot-=dt;e.flash-=dt;e.anim+=dt;e.special-=dt;e.burst=Mathf.Max(0,e.burst-dt);if(e.kind==4&&e.special<=0){e.burst=.5f;e.special=4.5f;}
  int targetType=0,targetIndex=-1;Vector2 target=coreRect.center;float best=999;
  float pd=Vector2.Distance(e.p,position);if(pd<8||coreHp<=0){best=pd;target=position;targetType=1;}
  for(int i=0;i<allies.Count;i++){float d=Vector2.Distance(e.p,allies[i].p);if(allies[i].hp>0&&d<5.5f&&d<best&&LineClear(e.p,allies[i].p)){best=d;target=allies[i].p;targetType=2;targetIndex=i;}}
  for(int i=0;i<towers.Count;i++){float d=Vector2.Distance(e.p,towers[i].p);if(towers[i].Built&&towers[i].hp>0&&d<5.5f&&d<best&&LineClear(e.p,towers[i].p)){best=d;target=towers[i].p;targetType=3;targetIndex=i;}}
  float dist=targetType==0?ToCore(e.p):Vector2.Distance(e.p,target);float range=e.kind==3?1.35f:.95f;
  bool canShoot=(e.kind==2||e.kind==3)&&dist<9&&dist>2&&LineClear(e.p,targetType==0?new Vector2(Mathf.Clamp(e.p.x,coreRect.xMin,coreRect.xMax),Mathf.Clamp(e.p.y,coreRect.yMin,coreRect.yMax)):target);
  if(canShoot&&e.shot<=0){Vector2 aimTo=targetType==0?coreRect.center:target;Vector2 d=(aimTo-(e.p)).normalized;Emit(e.p,d,(e.kind==3?20:10)*MBRules.DamageScale(mode,stage),true,7,false);if(e.kind==3){Emit(e.p,Rotate(d,.17f),14*MBRules.DamageScale(mode,stage),true,7,false);Emit(e.p,Rotate(d,-.17f),14*MBRules.DamageScale(mode,stage),true,7,false);}e.shot=e.kind==3?2.7f:2;}
  bool canMelee=dist<=range&&(targetType==0||LineClear(e.p,target));
  if(e.kind==5&&(canMelee||e.arming)){
   if(!e.arming){e.arming=true;e.fuse=.9f;Float(e.p,"FUSE LIT",new Color(1,.72f,.32f));}
   e.fuse-=dt;
   e.view.color=Mathf.Sin(e.fuse*36)>0?new Color(1,.42f,.18f):Color.white;
   if(e.fuse<=0){BomberBlast(e);e.dead=true;if(over)return;}
   continue;
  }
  if(!canMelee&&!(e.kind==2&&canShoot)){Vector2 dir=targetType==1?PathDirection(e.p,playerField,target):targetType==0?PathDirection(e.p,baseField,target):(target-e.p).normalized;e.p=Move(e.p,dir*e.speed*(e.burst>0?2.4f:1)*dt,e.radius);e.view.Face(dir);}
  else if(canMelee&&e.attack<=0){float damage=(e.kind==3?35:e.kind==1?7:12)*MBRules.DamageScale(mode,stage);DamageTarget(targetType,targetIndex,damage);e.attack=e.kind==3?1.2f:.85f;if(over)return;}
  e.view.transform.position=new Vector3(e.p.x,e.p.y-.1f,0);e.view.sortingOrder=Depth(e.p.y)+1;e.view.sprite=enemyFrames[e.kind,(int)(e.anim*7)%4];e.view.color=e.flash>0?new Color(1,.55f,.35f):Color.white;
 }
 for(int i=enemies.Count-1;i>=0;i--)if(enemies[i].dead){Destroy(enemies[i].view.gameObject);enemies.RemoveAt(i);}
 }
 void DamageTarget(int type,int index,float damage){if(over)return;if(type==0){coreHp=Mathf.Max(0,coreHp-damage);if(coreHp<=0){if(mode!=MBMode.Endless)Finish(false,"The command bunker has fallen.");else {RefreshBuildings();Toast("Bunker destroyed! Facilities offline; enemies now hunt you. Repair for 65 coins.");}}}else if(type==1){if(hurtTime>0)return;hp=Mathf.Max(0,hp-damage);hurtTime=.32f;screenFlash=.35f;if(hp<=0)Finish(false,"You fell defending the outpost.");}else if(type==2){var a=allies[index];a.hp=Mathf.Max(0,a.hp-damage);if(a.hp<=0){a.view.color=new Color(.35f,.4f,.38f);a.gun.gameObject.SetActive(false);}}else {var t=towers[index];t.hp=Mathf.Max(0,t.hp-damage);if(t.hp<=0){t.view.color=new Color(.3f,.35f,.33f);t.gun.gameObject.SetActive(false);}}}
 Enemy FindEnemy(Vector2 p,float range){Enemy nearest=null;float best=range;foreach(var e in enemies){float d=Vector2.Distance(p,e.p);if(d<best&&LineClear(p,e.p)){best=d;nearest=e;}}return nearest;}
 void TickDefenses(float dt){foreach(var t in towers){if(!t.Built||t.hp<=0)continue;t.fire-=dt;var e=FindEnemy(t.p,9+t.rank);if(e==null)continue;Vector2 aim=(e.p-(t.p)).normalized;t.gun.transform.position=t.p;t.gun.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);if(t.fire<=0){Emit(t.p+aim*.6f,aim,10+t.rank*7+WorkRank*2,false,17,false);t.fire=Mathf.Max(.18f,.65f-t.rank*.09f);}}
  foreach(var a in allies){if(a.hp<=0)continue;a.fire-=dt;var e=FindEnemy(a.p,11);if(e==null)continue;Vector2 aim=(e.p-(a.p)).normalized;int d=Mathf.Abs(aim.x)>Mathf.Abs(aim.y)?(aim.x>0?2:1):(aim.y>0?3:0);a.view.sprite=Art("ally_"+new[]{"down","left","right","up"}[d]+"_idle");a.gun.transform.position=(Vector3)(a.p+aim*.25f)+Vector3.back*.3f;a.gun.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);if(a.fire<=0){Emit(a.p+aim*.6f,aim,12+squadRank*5+WorkRank*2,false,18,false);a.fire=Mathf.Max(.2f,.8f-squadRank*.1f);}}
 }
 void TickBullets(float dt){for(int i=bullets.Count-1;i>=0;i--){var b=bullets[i];b.life-=dt;bool hit=false;int steps=Mathf.Max(1,Mathf.CeilToInt(b.v.magnitude*dt/.14f));for(int k=0;k<steps&&!hit;k++){
  b.p+=b.v*dt/steps;if(b.p.x<0||b.p.y<0||b.p.x>W||b.p.y>H){hit=true;break;}
  if(b.hostile){if(Vector2.Distance(b.p,position)<.5f){DamageTarget(1,-1,b.damage);hit=true;}
   for(int j=0;j<allies.Count&&!hit;j++)if(allies[j].hp>0&&Vector2.Distance(b.p,allies[j].p)<.55f){DamageTarget(2,j,b.damage);hit=true;}
   for(int j=0;j<towers.Count&&!hit;j++)if(towers[j].Built&&towers[j].hp>0&&Vector2.Distance(b.p,towers[j].p)<.7f){DamageTarget(3,j,b.damage);hit=true;}
   if(!hit&&coreRect.Contains(b.p)){DamageTarget(0,-1,b.damage);hit=true;}
  }else{for(int j=enemies.Count-1;j>=0;j--)if(Vector2.Distance(b.p,enemies[j].p)<enemies[j].radius+b.radius+.15f){if(b.explosive)Explode(b.p,b.damage);else Hit(enemies[j],b.damage);hit=true;break;}}
  if(!hit)foreach(var r in obstacles)if(r.Contains(b.p)){hit=true;if(b.explosive&&!b.hostile)Explode(b.p,b.damage);break;}
 }
 if(hit||b.life<=0){Destroy(b.view.gameObject);bullets.RemoveAt(i);}else b.view.transform.position=new Vector3(b.p.x,b.p.y,-.55f);
 if(over)return;
 }}
 void Hit(Enemy e,float damage){e.hp-=damage;e.flash=.10f;if(e.hp<=0){int reward=e.reward+Math.Min(combo,5);combo=Math.Min(combo+1,5);comboTimer=3.5f;coins+=reward;totalEarned+=reward;kills++;if(rng.NextDouble()<.16&&medDrops.Count<10)DropMedkit(e.p);Float(e.p,"+"+reward+" coins",new Color(1,.85f,.4f));CoinFX(e.p);Destroy(e.view.gameObject);enemies.Remove(e);Sound("coin",.4f);}}
 void Explode(Vector2 p,float damage){var ring=Sprite("Blast ring",Ring(),p);ring.sortingOrder=40;ring.color=new Color(1,.68f,.32f);effects.Add(new FX{view=ring,life=.3f,maxLife=.3f,ring=true});Float(p,"BURST",new Color(1,.65f,.35f));for(int i=enemies.Count-1;i>=0;i--)if(Vector2.Distance(enemies[i].p,p)<2.1f)Hit(enemies[i],damage);Sound("hit");}
 void CoinFX(Vector2 p){for(int i=0;i<3;i++){var sr=Sprite("Coin reward",Art("coin",true),p);sr.sortingOrder=45;sr.transform.localScale=Vector3.one*.5f;effects.Add(new FX{view=sr,v=new Vector2((i-1)*1.2f,2.5f),life=.65f,maxLife=.65f});}}
 void TickFX(float dt){for(int i=effects.Count-1;i>=0;i--){var fx=effects[i];fx.life-=dt;if(fx.life<=0){Destroy(fx.view.gameObject);effects.RemoveAt(i);continue;}if(fx.ring){float size=1+(1-fx.life/fx.maxLife)*5;fx.view.transform.localScale=Vector3.one*size;}else{fx.v.y-=5*dt;fx.view.transform.position+=new Vector3(fx.v.x*dt,0,-fx.v.y*dt);}var c=fx.view.color;c.a=fx.life/fx.maxLife;fx.view.color=c;}}
 void TickHealing(float dt){if(medicRank<=0||!FacilitiesOnline)return;float heal=medicRank*2f*dt;if(Vector2.Distance(position,coreRect.center)<13)hp=Mathf.Min(maxHp,hp+heal);foreach(var a in allies)if(a.hp>0)a.hp=Mathf.Min(AllyMax,a.hp+heal);}
 void ClearWave(){activeWave=false;int reward=25+Math.Min(stage,1000000)*5+(FacilitiesOnline?mintRank*25:0);coins+=reward;totalEarned+=reward;hp=Mathf.Min(maxHp,hp+(mode==MBMode.Easy?25:mode==MBMode.Extreme?8:15));if(FacilitiesOnline)coreHp=Mathf.Min(coreMax,coreHp+medicRank*25);foreach(var a in allies)if(a.hp>0)a.hp=Mathf.Min(AllyMax,a.hp+20);foreach(var b in bullets)Destroy(b.view.gameObject);bullets.Clear();prepTimer=25;
  PlayerPrefs.SetInt(BestKey,Mathf.Max(stage,PlayerPrefs.GetInt(BestKey,0)));PlayerPrefs.Save();if(MBRules.Complete(mode,stage)){Finish(true,mode+" complete! All "+StageLimit+" stages survived.");return;}Toast("Stage "+stage+" cleared! +"+reward+" coins. Press E to upgrade; Enter starts the next stage.");Sound("upgrade");}
 void Finish(bool won,string reason){over=true;victory=won;shop=paused=false;aimCursor.gameObject.SetActive(false);toast=reason;toastTimer=999;}
 void Float(Vector2 p,string text,Color c){floaters.Add(new Floater{p=p,text=text,color=c});}
 void Sound(string name,float volume=1){if(sound&&clips.ContainsKey(name)&&clips[name]!=null)audioSource.PlayOneShot(clips[name],volume);}
 void Toast(string text){toast=text;toastTimer=6;}
 bool Spend(int amount){if(coins<amount){Toast("Not enough coins.");return false;}coins-=amount;Sound("upgrade");return true;}
 float AllyMax=>80+squadRank*30;
 void Recruit(){if(allies.Count>=4)return;int cost=85+allies.Count*20;if(!Spend(cost))return;Vector2[] posts={new Vector2(28,20),new Vector2(36,20),new Vector2(28,30),new Vector2(36,30)};Vector2 p=posts[allies.Count];var a=new Ally{p=p,hp=AllyMax};a.view=Sprite("Allied soldier",Art("ally_down_idle"),p);a.view.transform.localScale=Vector3.one*.75f;a.gun=Sprite("Soldier rifle",Art("rifle",true),p);a.gun.transform.localScale=Vector3.one*.65f;a.gun.sortingOrder=a.view.sortingOrder+1;allies.Add(a);Toast("Soldier recruited. They hold a defensive post and fire automatically.");}
 void RefreshBuildings(){for(int i=1;i<4;i++){int rank=i==1?workshopRank:i==2?medicRank:mintRank;facilities[i].color=rank>0&&FacilitiesOnline?Color.white:new Color(.52f,.60f,.57f);}facilities[0].color=FacilitiesOnline?Color.white:new Color(.28f,.32f,.34f);}
 void BuyTower(int i){var t=towers[i];if(!t.Built){if(!Spend(90))return;t.rank=1;}else if(t.hp<=0){if(!Spend(50))return;}else{if(t.rank>=4||!Spend(65*t.rank))return;t.rank++;}t.hp=t.MaxHp;t.view.color=Color.white;t.gun.gameObject.SetActive(true);t.gun.transform.localScale=Vector3.one*(.85f+t.rank*.09f);t.gun.sortingOrder=t.view.sortingOrder+2;t.fire=0;}
 void Repair(){if(!Spend(65))return;hp=maxHp;coreHp=Mathf.Min(coreMax,coreHp+250);foreach(var t in towers)if(t.Built){t.hp=t.MaxHp;t.view.color=Color.white;t.gun.gameObject.SetActive(true);}foreach(var a in allies){a.hp=AllyMax;a.view.color=Color.white;a.gun.gameObject.SetActive(true);}RefreshBuildings();Toast("Repaired defenses, revived soldiers, restored your health and +250 bunker HP.");}
 void OnApplicationFocus(bool focus){if(!focus&&started&&!over&&!InteriorOpen)paused=true;}
 Color previousAmbient;UnityEngine.Rendering.AmbientMode previousAmbientMode;Light previousSun;bool lightingSet;
 void SetupLights(){previousAmbient=RenderSettings.ambientLight;previousAmbientMode=RenderSettings.ambientMode;previousSun=RenderSettings.sun;lightingSet=true;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.56f,.64f,.72f);var g=new GameObject("Sunlight");g.transform.SetParent(transform);g.transform.rotation=Quaternion.Euler(24,-30,0);var light=g.AddComponent<Light>();light.type=LightType.Directional;light.color=new Color(1,.92f,.78f);light.intensity=1.15f;light.shadows=LightShadows.Soft;RenderSettings.sun=light;}
 void DropMedkit(Vector2 p){var view=Sprite("Health pickup",Art("health"),p);medDrops.Add(new MedDrop{p=p,view=view});}
 void TickDrops(float dt){for(int i=medDrops.Count-1;i>=0;i--){var d=medDrops[i];d.life-=dt;d.view.transform.localRotation=Quaternion.Euler(0,0,elapsed*40);bool collect=Vector2.Distance(position,d.p)<.85f&&hp<maxHp;if(collect){hp=Mathf.Min(maxHp,hp+30);Float(position,"+30 HP",new Color(.55f,1,.65f));Sound("upgrade",.4f);}if(collect||d.life<=0){Destroy(d.view.gameObject);medDrops.RemoveAt(i);}}}
 void BomberBlast(Enemy e){float damage=28*MBRules.DamageScale(mode,stage);Float(e.p,"DETONATION",new Color(1,.5f,.25f));var v=Sprite("Enemy blast",Ring(),e.p);v.color=new Color(1,.45f,.2f);effects.Add(new FX{view=v,life=.4f,maxLife=.4f,ring=true});if(Vector2.Distance(e.p,position)<2.4f)DamageTarget(1,-1,damage);if(ToCore(e.p)<2.4f&&coreHp>0)DamageTarget(0,-1,damage);for(int i=0;i<allies.Count;i++)if(allies[i].hp>0&&Vector2.Distance(e.p,allies[i].p)<2.4f)DamageTarget(2,i,damage);for(int i=0;i<towers.Count;i++)if(towers[i].Built&&towers[i].hp>0&&Vector2.Distance(e.p,towers[i].p)<2.4f)DamageTarget(3,i,damage);Sound("hit");}
 void InitUI(){if(titleStyle!=null)return;white=Texture(Color.white);panelTex=Texture(new Color(.045f,.105f,.125f,.97f));buttonTex=Texture(new Color(.17f,.28f,.28f));accentTex=Texture(new Color(.59f,.64f,.40f));
  titleStyle=new GUIStyle(GUI.skin.label){fontSize=44,fontStyle=FontStyle.Bold};titleStyle.normal.textColor=new Color(.94f,.88f,.68f);
  bodyStyle=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true};bodyStyle.normal.textColor=new Color(.87f,.91f,.82f);smallStyle=new GUIStyle(bodyStyle){fontSize=13};
  buttonStyle=new GUIStyle(GUI.skin.button){fontSize=15,fontStyle=FontStyle.Bold};buttonStyle.normal.background=buttonTex;buttonStyle.normal.textColor=new Color(.94f,.9f,.72f);buttonStyle.hover.background=accentTex;buttonStyle.hover.textColor=new Color(.1f,.18f,.17f);buttonStyle.active.background=accentTex;
 }
 void Panel(Rect r){GUI.DrawTexture(r,panelTex);}void Label(float x,float y,float w,string text,GUIStyle style=null){GUI.Label(new Rect(x,y,w,70),text,style??bodyStyle);}
 bool Button(float x,float y,float w,string text){return GUI.Button(new Rect(x,y,w,40),text,buttonStyle);}
 void Bar(Rect r,float current,float maximum,Color color){GUI.color=new Color(.15f,.21f,.22f);GUI.DrawTexture(r,white);r.width*=Mathf.Clamp01(current/Mathf.Max(1,maximum));GUI.color=color;GUI.DrawTexture(r,white);GUI.color=Color.white;}
 Vector2 UIWorld(Vector2 p,float scale){var v=cam.WorldToScreenPoint(new Vector3(p.x,p.y,0));return new Vector2(v.x/scale,(Screen.height-v.y)/scale);}
 bool OnScreen(Vector2 p,float width){return p.x>0&&p.x<width&&p.y>90&&p.y<640;}
 string WeaponName=>weapon==0?"RIFLE":weapon==1?"SCATTERGUN":"BURST CANNON";
 void OnGUI(){if(!ready||InteriorOpen)return;InitUI();float scale=Screen.height/720f;GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(scale,scale,1));float width=Screen.width/scale;
  if(!started){float x=Mathf.Max(25,width*.065f);Panel(new Rect(x,40,535,645));Label(x+30,64,475,"3D SURVIVAL / CHOOSE YOUR CHALLENGE",smallStyle);Label(x+27,101,480,"BASTION 3D",titleStyle);Label(x+30,160,470,"Five modes. Six monster types. One outpost to defend.",bodyStyle);
   for(int i=0;i<5;i++){var option=(MBMode)i;if(option==mode)GUI.color=new Color(1,.88f,.52f);string cap=MBRules.Limit(option)==0?"Until you die":"Stages 1 - "+MBRules.Limit(option);if(Button(x+30,219+i*52,475,option.ToString().ToUpper()+"  /  "+cap))mode=option;GUI.color=Color.white;}
   Label(x+30,487,470,"Selected: "+mode+"  |  Best cleared: "+PlayerPrefs.GetInt(BestKey,0)+"  |  Starting coins: "+MBRules.StartingCoins(mode),smallStyle);
   if(Button(x+30,532,475,"DEPLOY - "+mode.ToString().ToUpper()))StartRun();Label(x+30,592,475,"WASD Move  |  Mouse Aim + Fire  |  Space Dash\nQ Overdrive  |  E Upgrades  |  Enter Start stage\nMonsters gain HP every stage, in every mode.",smallStyle);return;}

  Panel(new Rect(18,18,300,74));Label(33,26,270,"SURVIVOR   "+Mathf.CeilToInt(hp)+" / "+(int)maxHp,smallStyle);Bar(new Rect(33,49,266,9),hp,maxHp,new Color(.56f,.77f,.50f));Label(33,67,270,WeaponName+"  /  Rank "+gunRank,smallStyle);
  Panel(new Rect(width/2-190,18,380,74));Label(width/2-173,27,350,activeWave?"STAGE "+stage+" / "+StageCap+"   -   "+(remaining+enemies.Count)+" HOSTILES":"NEXT STAGE "+(stage+1)+"   -   "+Mathf.CeilToInt(prepTimer)+"s",bodyStyle);Label(width/2-173,58,350,"COMMAND BUNKER  "+Mathf.CeilToInt(coreHp)+" / "+(int)coreMax,smallStyle);Bar(new Rect(width/2-173,79,344,5),coreHp,coreMax,new Color(.63f,.72f,.79f));
  Panel(new Rect(width-290,18,272,74));Label(width-273,26,240,coins+" COINS",bodyStyle);Label(width-273,57,240,kills+" kills     E  BUILD & UPGRADE",smallStyle);
  if(!shop&&!paused&&!over){
   Rect mr=new Rect(width-180,112,150,112);Panel(new Rect(width-190,102,170,145));GUI.DrawTexture(mr,map);foreach(Vector2 door in MBBuildings.Doors)MapDot(mr,door,new Color(.3f,.88f,.8f),4);MapDot(mr,MBBuildings.Doors[trackedBuilding],Color.yellow,7);MapDot(mr,coreRect.center,new Color(.7f,.82f,1),6);MapDot(mr,position,Color.white,4);foreach(var e in enemies)MapDot(mr,e.p,new Color(1,.4f,.27f),3);foreach(var a in allies)if(a.hp>0)MapDot(mr,a.p,new Color(.4f,.85f,1),3);Label(width-180,230,150,"Gold: tracked door",smallStyle);Label(30,108,320,"Q OVERDRIVE: "+(overdriveTime>0?"ACTIVE "+overdriveTime.ToString("0.0")+"s":overdriveTimer>0?overdriveTimer.ToString("0")+"s":"READY")+"\nKILL CHAIN: +"+combo+" bonus coins\nEnemy HP scale: x"+MBRules.HealthScale(mode,Math.Max(1,stage)).ToString("0.00"),smallStyle);
   foreach(var e in enemies){var p=UIWorld(e.p+Vector2.up*(e.kind==3?3:1.65f),scale);if(OnScreen(p,width))Bar(new Rect(p.x-21,p.y,42,4),e.hp,e.maxHp,new Color(.83f,.39f,.28f));}
   foreach(var t in towers){var p=UIWorld(t.p+Vector2.up*1.5f,scale);if(OnScreen(p,width)){Label(p.x-48,p.y-15,120,!t.Built?"BUILD PAD":t.hp<=0?"DESTROYED":"TURRET R"+t.rank,smallStyle);if(t.Built)Bar(new Rect(p.x-32,p.y+7,64,4),t.hp,t.MaxHp,new Color(.6f,.77f,.63f));}}
   foreach(var a in allies){var p=UIWorld(a.p+Vector2.up*1.65f,scale);if(OnScreen(p,width))Bar(new Rect(p.x-23,p.y,46,4),a.hp,AllyMax,new Color(.45f,.75f,.91f));}
   foreach(var f in floaters){var p=UIWorld(f.p+Vector2.up*1.3f,scale);if(OnScreen(p,width)){GUI.color=f.color;Label(p.x-32,p.y,120,f.text,smallStyle);GUI.color=Color.white;}}
   if(!activeWave){Panel(new Rect(width/2-250,108,500,52));Label(width/2-234,118,470,"E: upgrades   |   F: enter building   |   Enter: next stage",smallStyle);}
  }
  Panel(new Rect(18,650,width-36,52));Label(35,660,width-70,"WASD Move   |   Mouse Aim + Fire   |   Space Dash "+(dashTimer>0?"("+dashTimer.ToString("0.0")+"s)":"READY")+"   |   1 Rifle   2 Scattergun"+(shotgun?"":" [locked]")+"   3 Cannon"+(cannon?"":" [locked]")+"   |   E Upgrades",smallStyle);
  if(toastTimer>0&&!shop&&!over){Panel(new Rect(width/2-310,583,620,53));Label(width/2-292,595,584,toast,smallStyle);}
  if(!shop&&!paused&&!over){
   DrawEntranceUI(width);
   string warning=coreHp<=0?"BUNKER OFFLINE   /   E to repair":coreHp<=coreMax*.25f?"BUNKER CRITICAL   /   E to repair":hp<=maxHp*.25f?"LOW HEALTH   /   Find a medkit or repair":"";
   if(warning.Length>0){Panel(new Rect(width/2-205,168,410,38));Label(width/2-192,174,390,warning,bodyStyle);}
  }
  if(shop)DrawShop(width);
  if(paused&&!shop&&!over){float x=width/2-215;Panel(new Rect(x,180,430,340));Label(x+30,205,370,"HOLDING POSITION",bodyStyle);if(Button(x+30,262,370,"RESUME"))paused=false;if(Button(x+30,315,370,"SOUND: "+(sound?"ON":"OFF")))sound=!sound;if(Button(x+30,368,370,"RESTART RUN"))StartRun();if(Button(x+30,421,370,"TITLE SCREEN")){started=false;paused=false;}Label(x+30,475,370,"Fresh run on restart. Best stage is saved per mode.",smallStyle);}
  if(over){float x=width/2-245;Panel(new Rect(x,160,490,405));Label(x+30,185,430,victory?"OUTPOST SECURED":"LAST LIGHT LOST",bodyStyle);Label(x+30,235,430,toast);Label(x+30,303,430,"Mode: "+mode+"   Stage: "+stage+" / "+StageCap+"     Kills: "+kills+"\nCoins earned: "+totalEarned+"     Time: "+Mathf.FloorToInt(elapsed/60)+"m "+Mathf.FloorToInt(elapsed%60)+"s",bodyStyle);if(Button(x+30,398,430,"START A NEW RUN"))StartRun();if(Button(x+30,453,430,"TITLE SCREEN"))started=false;}
  if(screenFlash>0&&!over){GUI.color=new Color(.7f,.1f,.05f,screenFlash*.25f);GUI.DrawTexture(new Rect(0,0,width,720),white);GUI.color=Color.white;}
 }
 void MapDot(Rect r,Vector2 p,Color c,float size){GUI.color=c;GUI.DrawTexture(new Rect(r.x+p.x/W*r.width-size/2,r.y+(1-p.y/H)*r.height-size/2,size,size),white);GUI.color=Color.white;}
 bool Row(float x,float y,string title,string detail,int cost,string action,bool available=true){Label(x,y,570,title,bodyStyle);Label(x,y+24,570,detail,smallStyle);bool previous=GUI.enabled;GUI.enabled=available&&coins>=cost;bool clicked=Button(x+600,y+2,195,action+(cost>0?"  "+cost: ""));GUI.enabled=previous;return clicked;}
 void DrawShop(float width){float x=width/2-435;Panel(new Rect(x,104,870,535));Label(x+28,121,500,"COMMAND & UPGRADES",bodyStyle);Label(x+610,124,230,coins+" coins  /  simulation paused",smallStyle);
  string[] tabs={"BASE FACILITIES","WEAPONS","TURRETS","ALLIED SOLDIERS"};for(int i=0;i<4;i++){if(i==shopTab)GUI.color=new Color(1,.94f,.65f);if(Button(x+25+i*205,162,200,tabs[i]))shopTab=i;GUI.color=Color.white;}
  float left=x+30,y=224;
  if(shopTab==0){
   if(Row(left,y,"Command bunker  /  Rank "+coreRank,"+250 maximum bunker HP, +180 current HP. Protect this building.",80*coreRank,coreRank>=5?"MAX RANK":"UPGRADE",coreRank<5)&&Spend(80*coreRank)){coreRank++;coreMax+=250;coreHp=Mathf.Min(coreMax,coreHp+180);RefreshBuildings();}
   if(Row(left,y+67,"Workshop  /  Rank "+workshopRank,"Each rank adds +5 player damage and +2 turret / soldier damage.",100+workshopRank*75,workshopRank>=3?"MAX RANK":"UPGRADE",workshopRank<3)&&Spend(100+workshopRank*75)){workshopRank++;RefreshBuildings();}
   if(Row(left,y+134,"Infirmary  /  Rank "+medicRank,"Heals nearby survivor and living soldiers; repairs bunker after each stage.",100+medicRank*80,medicRank>=3?"MAX RANK":"UPGRADE",medicRank<3)&&Spend(100+medicRank*80)){medicRank++;RefreshBuildings();}
   if(Row(left,y+201,"Supply depot  /  Rank "+mintRank,"Earn +25 extra coins per rank after every cleared stage.",100+mintRank*80,mintRank>=3?"MAX RANK":"UPGRADE",mintRank<3)&&Spend(100+mintRank*80)){mintRank++;RefreshBuildings();}
   if(Row(left,y+268,"Emergency repair & reinforcements","+250 bunker HP; full player / turret HP; revives and heals recruited soldiers.",65,"REPAIR"))Repair();
  }else if(shopTab==1){
   if(Row(left,y,"Weapon training  /  Rank "+gunRank,"+8 base damage per rank. Improves fire rate for all three weapons.",55*gunRank,gunRank>=5?"MAX RANK":"UPGRADE",gunRank<5)&&Spend(55*gunRank))gunRank++;
   if(Row(left,y+75,"Scattergun  /  Key 2","Five pellets per shot. Strong at close range; slower fire rate.",shotgun?0:170,shotgun?"EQUIP":"UNLOCK")){if(shotgun||Spend(170)){shotgun=true;weapon=1;}}
   if(Row(left,y+150,"Burst cannon  /  Key 3","Explosive rounds damage every monster within a 2.1-unit blast.",cannon?0:240,cannon?"EQUIP":"UNLOCK")){if(cannon||Spend(240)){cannon=true;weapon=2;}}
   if(Row(left,y+225,"Survivor armor  /  "+(int)maxHp+" maximum HP","+30 maximum health and full healing. Maximum 240 HP.",90,"UPGRADE",maxHp<240)&&Spend(90)){maxHp=Mathf.Min(240,maxHp+30);hp=maxHp;}
   if(Row(left,y+300,"Service rifle  /  Key 1","Reliable rapid fire. Unlimited ammunition. Current base damage: "+GunDamage,0,"EQUIP"))weapon=0;
  }else if(shopTab==2){
   string[] positions={"Southwest","Southeast","Northwest","Northeast"};for(int i=0;i<4;i++){var t=towers[i];int cost=!t.Built?90:t.hp<=0?50:65*t.rank;string action=!t.Built?"BUILD":t.hp<=0?"REBUILD":t.rank>=4?"MAX RANK":"UPGRADE";
    if(Row(left,y+i*78,positions[i]+" turret  /  "+(!t.Built?"empty pad":"Rank "+t.rank+" - HP "+(int)t.hp+" / "+(int)t.MaxHp),"Automatic fire. Higher ranks improve damage, range, fire rate and durability.",cost,action,!t.Built||t.hp<=0||t.rank<4))BuyTower(i);
   }
  }else {
   if(Row(left,y,"Recruit a soldier  /  "+allies.Count+" of 4 posts filled","Allies hold defensive posts and automatically shoot nearby monsters.",85+allies.Count*20,allies.Count>=4?"SQUAD FULL":"RECRUIT",allies.Count<4))Recruit();
   if(Row(left,y+80,"Squad training  /  Rank "+squadRank,"Raises all soldiers' damage, fire rate and maximum HP. Heals living soldiers.",85*squadRank,squadRank>=4?"MAX RANK":"UPGRADE",squadRank<4)&&Spend(85*squadRank)){squadRank++;foreach(var a in allies)if(a.hp>0)a.hp=AllyMax;}
   int living=0;foreach(var a in allies)if(a.hp>0)living++;Label(left,y+175,740,"SQUAD STATUS: "+living+" active / "+allies.Count+" recruited",bodyStyle);Label(left,y+213,740,"Fallen soldiers remain assigned to their posts. Use Emergency repair in Base Facilities to revive them. The infirmary heals living soldiers automatically.",bodyStyle);
  }
  if(Button(x+600,582,240,"CLOSE  [ E ]"))shop=false;Label(x+30,593,540,FacilitiesOnline?"All friendly kills pay coins. Chain kills add up to +5 coins each.":"BUNKER DOWN: workshop, healing and depot offline until repaired.",smallStyle);
 }
 void OnDestroy(){if(lightingSet){RenderSettings.ambientLight=previousAmbient;RenderSettings.ambientMode=previousAmbientMode;RenderSettings.sun=previousSun;}foreach(var o in owned)if(o!=null)Destroy(o);}
}
}
