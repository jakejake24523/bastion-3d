using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Mossbound.Editor {
[InitializeOnLoad]
public static class MBInteriorSetup {
 const string Main="Assets/Mossbound/Scenes/Bastion3D.unity";
 static MBInteriorSetup(){EditorApplication.delayCall+=RegisterExisting;}
 static void RegisterExisting(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)return;
  var entries=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);bool changed=false;
  for(int i=0;i<5;i++){string p=MBBuildings.Path(i);if(!File.Exists(p))continue;var match=entries.Find(x=>x.path==p);if(match==null){entries.Add(new EditorBuildSettingsScene(p,true));changed=true;}else if(!match.enabled){match.enabled=true;changed=true;}}
  if(changed)EditorBuildSettings.scenes=entries.ToArray();
 }
 [MenuItem("Bastion 3D/Install Building Interiors")]
 public static void Install(){
  if(EditorApplication.isPlayingOrWillChangePlaymode){EditorUtility.DisplayDialog("Stop Play mode","Install the scenes outside Play mode.","OK");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  Ensure();EditorUtility.DisplayDialog("Five interiors ready","Five separate interior scenes are registered for builds. Existing scenes were preserved. Play Bastion3D, Deploy, and press F near a teal entrance. Each interior has a walkable room, exit and unique NPC trigger.","OK");
 }
 public static void Ensure(){
  Directory.CreateDirectory("Assets/Mossbound/Scenes");var active=SceneManager.GetActiveScene();
  for(int i=0;i<5;i++)if(!File.Exists(MBBuildings.Path(i))){
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
   var root=new GameObject(MBBuildings.Names[i]+" Interior");SceneManager.MoveGameObjectToScene(root,scene);root.AddComponent<MBInteriorController>().buildingId=i;
   EditorSceneManager.SaveScene(scene,MBBuildings.Path(i));EditorSceneManager.CloseScene(scene,true);
  }
  if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);AssetDatabase.Refresh();RegisterExisting();
 }
 public static string[] BuildScenes(){Ensure();var paths=new List<string>{Main};for(int i=0;i<5;i++)paths.Add(MBBuildings.Path(i));return paths.ToArray();}
 [MenuItem("Bastion 3D/Validate Building Scenes")]
 public static void Validate(){
  for(int i=0;i<5;i++){
   if(AssetDatabase.LoadAssetAtPath<SceneAsset>(MBBuildings.Path(i))==null)throw new Exception("Missing interior: "+MBBuildings.Path(i));
   bool enabled=false;foreach(var s in EditorBuildSettings.scenes)if(s.path==MBBuildings.Path(i)&&s.enabled)enabled=true;
   if(!enabled)throw new Exception("Interior not enabled in scene list: "+MBBuildings.Scenes[i]);
  }
  Debug.Log("All five separate interior scenes exist and are enabled. Run the Play-mode checklist in INTERIORS_README.md to validate transitions and NPC events.");
 }
}
}
