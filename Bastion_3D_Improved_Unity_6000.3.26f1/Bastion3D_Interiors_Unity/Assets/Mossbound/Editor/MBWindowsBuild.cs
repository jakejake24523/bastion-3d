using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Mossbound.Editor {
/// <summary>Windows x64 Mono build. Resumes safely after target/backend domain reloads.</summary>
[InitializeOnLoad]
public static class MBWindowsBuild {
 const string Pending="Bastion.WindowsBuild.Pending";
 const string PreviousBackend="Bastion.WindowsBuild.PreviousBackend";
 const string HasBackend="Bastion.WindowsBuild.HasBackend";
 const string ScenePath="Assets/Mossbound/Scenes/Bastion3D.unity";
 static bool busy;
 static MBWindowsBuild(){if(!string.IsNullOrEmpty(SessionState.GetString(Pending,"")))EditorApplication.delayCall+=Continue;}
 [MenuItem("Bastion 3D/Build Windows EXE")]
 public static void Build(){
  if(EditorApplication.isPlayingOrWillChangePlaymode){EditorUtility.DisplayDialog("Stop Play mode","Stop the game before building.","OK");return;}
  if(!string.IsNullOrEmpty(SessionState.GetString(Pending,""))||BuildPipeline.isBuildingPlayer){EditorUtility.DisplayDialog("Build already queued","Wait for the current build or cancel it from the Bastion 3D menu.","OK");return;}
  if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64)){EditorUtility.DisplayDialog("Install Windows build support","In Unity Hub, open Installs, find Unity 6000.3.26f1, choose Add modules, and install Windows Build Support. Then restart the Editor and retry. This command uses the Mono scripting backend.","OK");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!File.Exists(ScenePath)){MBSetup.CreateScene();if(!File.Exists(ScenePath))return;}
  string parent=EditorUtility.OpenFolderPanel("Choose where to save the Windows build",Path.GetFullPath(Path.Combine(Application.dataPath,"..")),"");if(string.IsNullOrEmpty(parent))return;
  // Always create a new subfolder; never overwrite a previous build.
  string output=Path.Combine(parent,"Bastion3D_Windows_"+DateTime.Now.ToString("yyyyMMdd_HHmmss"));int suffix=1;while(Directory.Exists(output))output=Path.Combine(parent,"Bastion3D_Windows_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+"_"+(suffix++));Directory.CreateDirectory(output);
  SessionState.SetString(Pending,output);SessionState.SetBool(HasBackend,false);EditorApplication.delayCall+=Continue;
 }
 [MenuItem("Bastion 3D/Cancel Queued Windows Build")]
 public static void Cancel(){SessionState.EraseString(Pending);RestoreBackend();Debug.Log("Queued Bastion Windows build canceled. An already-running Unity build must be canceled in Unity's build progress dialog.");}
 static void Continue(){
  if(busy)return;string output=SessionState.GetString(Pending,"");if(string.IsNullOrEmpty(output))return;
  if(EditorApplication.isCompiling||EditorApplication.isUpdating){EditorApplication.delayCall+=Continue;return;}
  busy=true;
  try {
   if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64){if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))throw new Exception("Unity could not activate the Windows target.");EditorApplication.delayCall+=Continue;return;}
   if(!SessionState.GetBool(HasBackend,false)){SessionState.SetInt(PreviousBackend,(int)PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone));SessionState.SetBool(HasBackend,true);}
   if(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone)!=ScriptingImplementation.Mono2x){PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);EditorApplication.delayCall+=Continue;return;}
   if(!MBPipelineSetup.Available())throw new Exception("Render-pipeline setup is incomplete.");
   var scene=EditorSceneManager.OpenScene(ScenePath);MBPipelineSetup.Surface();MBPipelineSetup.Camera(Camera.main);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   // Clear before building so post-build domain reload cannot produce a duplicate build.
   SessionState.EraseString(Pending);
   var options=new BuildPlayerOptions{scenes=MBInteriorSetup.BuildScenes(),target=BuildTarget.StandaloneWindows64,targetGroup=BuildTargetGroup.Standalone,locationPathName=Path.Combine(output,"Bastion3D.exe"),options=BuildOptions.None};
   var report=BuildPipeline.BuildPlayer(options);
   if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Unity reported "+report.summary.result+" with "+report.summary.totalErrors+" error(s). Open the Console for details.");
   if(!File.Exists(options.locationPathName))throw new Exception("Unity reported success but Bastion3D.exe was not found.");
   File.WriteAllText(Path.Combine(output,"START_HERE.txt"),"Run Bastion3D.exe on a 64-bit Windows computer.\nKeep every file and folder in this build together. Do not send only the EXE.\nTo share the game, ZIP this entire output folder.\n");
   EditorUtility.RevealInFinder(options.locationPathName);EditorUtility.DisplayDialog("Windows build completed","Created:\n"+options.locationPathName+"\n\nKeep the entire output folder together, including its Data folder and DLLs. ZIP the whole folder to share it.","OK");RestoreBackend();
  }catch(Exception e){SessionState.EraseString(Pending);RestoreBackend();Debug.LogException(e);EditorUtility.DisplayDialog("Windows build did not finish",e.Message,"OK");}
  finally {busy=false;}
 }
 static void RestoreBackend(){if(!SessionState.GetBool(HasBackend,false))return;int value=SessionState.GetInt(PreviousBackend,(int)ScriptingImplementation.Mono2x);SessionState.SetBool(HasBackend,false);if(PlayerSettings.GetScriptingBackend(NamedBuildTarget.Standalone)!=(ScriptingImplementation)value)PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,(ScriptingImplementation)value);}
}
}
