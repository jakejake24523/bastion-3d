using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Mossbound.Editor {
public static class MBSetup {
 const string Root="Assets/Mossbound";
 static Material Surface(){return MBPipelineSetup.Surface();}
 static bool CheckPipeline(){return MBPipelineSetup.Available();}
 [MenuItem("Bastion 3D/Create Playable Scene")]
 [MenuItem("Mossbound/Create Playable Scene")]
 public static void CreateScene(){
  if(!CheckPipeline()||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;Surface();
  foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{Root+"/Resources/Mossbound/Art"}))AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(guid),ImportAssetOptions.ForceUpdate);
  Directory.CreateDirectory(Root+"/Scenes");string path=Root+"/Scenes/Bastion3D.unity";
  if(File.Exists(path)&&!EditorUtility.DisplayDialog("Scene exists","Recreate the generated Bastion 3D scene?","Recreate","Cancel"))return;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var camera=new GameObject("Main Camera");camera.tag="MainCamera";var cam=camera.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=10;cam.transform.position=new Vector3(32,14,-18);cam.transform.rotation=Quaternion.LookRotation(new Vector3(0,9,18),Vector3.up);camera.AddComponent<AudioListener>();MBPipelineSetup.Camera(cam);new GameObject("Bastion 3D Game").AddComponent<MBGame>();EditorSceneManager.SaveScene(scene,path);
  var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);if(!scenes.Exists(s=>s.path==path))scenes.Insert(0,new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=scenes.ToArray();MBInteriorSetup.Ensure();AssetDatabase.SaveAssets();AssetDatabase.Refresh();Selection.activeGameObject=GameObject.Find("Bastion 3D Game");EditorUtility.DisplayDialog("Bastion 3D ready","Press Play, choose a mode, then Deploy. F enters buildings. Approach NPCs inside for rewards. Q activates Overdrive. E opens upgrades. Enter starts the next stage. Models are generated at runtime. You can also generate editable model prefabs from the Bastion 3D menu.","Play");
 }
 [MenuItem("Bastion 3D/Generate Editable Model Prefabs")]
 public static void ModelPrefabs(){
  if(!CheckPipeline())return;Material mat=Surface();string folder=Root+"/Models";Directory.CreateDirectory(folder);AssetDatabase.Refresh();
  string[] ids={"hero_down_idle","ally_down_idle","enemy_0_0","enemy_1_0","enemy_2_0","enemy_3_0","enemy_4_0","enemy_5_0","facility_0","facility_1","facility_2","facility_3","turret_base","turret_gun","rifle","health","crate","tree_0","car_0"};
  string[] names={"Survivor","AlliedSoldier","Ironhide","Skitterer","Spitter","Titan","Wraith","Bomber","CommandBunker","Workshop","Infirmary","SupplyDepot","TurretBase","TurretGun","Rifle","Medkit","Crate","Tree","Car"};
  for(int i=0;i<ids.Length;i++){string path=folder+"/"+names[i]+".prefab";if(File.Exists(path))continue;var go=new GameObject(names[i]);var model=go.AddComponent<MBVisual>();model.Configure(ids[i],mat);PrefabUtility.SaveAsPrefabAsset(go,path);Object.DestroyImmediate(go);}
  AssetDatabase.SaveAssets();AssetDatabase.Refresh();Selection.activeObject=AssetDatabase.LoadAssetAtPath<Object>(folder);EditorUtility.DisplayDialog("3D models ready","Editable mesh-model prefabs are in Assets/Mossbound/Models. Existing prefabs were preserved. These use XY as the ground and negative Z as height, matching the game.","OK");
 }
 [MenuItem("Bastion 3D/Run Mode Rule Checks")]
 public static void ValidateRules(){
  foreach(MBMode mode in System.Enum.GetValues(typeof(MBMode))){int expected=mode==MBMode.Easy?5:mode==MBMode.Normal?10:mode==MBMode.Hard?15:mode==MBMode.Extreme?20:0;if(MBRules.Limit(mode)!=expected)throw new System.Exception("Mode limit mismatch: "+mode);
   for(int stage=1;stage<2000;stage++){if(MBRules.HealthScale(mode,stage+1)<=MBRules.HealthScale(mode,stage))throw new System.Exception("HP did not increase");if(MBRules.Complete(mode,stage)!=(expected>0&&stage>=expected))throw new System.Exception("Incorrect completion rule");}
  }
  if(MBRules.Complete(MBMode.Endless,1000000))throw new System.Exception("Endless ended");Debug.Log("Bastion mode limits, 1,999 HP increments per mode, and Endless completion checks passed.");
 }
}
public sealed class MBTextureImporter : AssetPostprocessor {
 void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Mossbound/Resources/Mossbound/Art/"))return;var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Default;t.filterMode=FilterMode.Point;t.textureCompression=TextureImporterCompression.Uncompressed;t.mipmapEnabled=false;t.alphaIsTransparency=true;t.npotScale=TextureImporterNPOTScale.None;t.wrapMode=TextureWrapMode.Clamp;t.maxTextureSize=2048;}
}
}
