using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
namespace Mossbound.Editor {
public static class MBPipelineSetup {
 const string Root="Assets/Mossbound/Resources/Mossbound";
 public static bool Available(){if(!MBRendering.KnownPipeline){EditorUtility.DisplayDialog("Custom render pipeline", "This update supports Built-In, URP and an unlit HDRP fallback. Active pipeline: "+MBRendering.Pipeline,"OK");return false;}if(MBRendering.FindShader()==null){EditorUtility.DisplayDialog("Shader unavailable","Unity could not find the shader for "+MBRendering.Pipeline+". Let the pipeline package finish importing, then retry.","OK");return false;}return true;}
 public static Material Surface(){
  Directory.CreateDirectory(Root+"/Materials");AssetDatabase.Refresh();string path=Root+"/Materials/ModelSurface.mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(m==null){m=new Material(MBRendering.FindShader());m.name="ModelSurface";AssetDatabase.CreateAsset(m,path);}Undo.RecordObject(m,"Repair Bastion material");MBRendering.Configure(m);EditorUtility.SetDirty(m);return m;
 }
 static ScriptableObject Renderer(){
  if(MBRendering.Pipeline!="URP")return null;
  string path=Root+"/Rendering/Bastion3DRenderer.asset";var data=AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
  if(data==null){Type type=MBRendering.FindType("UnityEngine.Rendering.Universal.UniversalRendererData");if(type==null)throw new InvalidOperationException("URP UniversalRendererData type was not found.");Directory.CreateDirectory(Root+"/Rendering");AssetDatabase.Refresh();data=ScriptableObject.CreateInstance(type);data.name="Bastion3DRenderer";AssetDatabase.CreateAsset(data,path);}
  // Use forward rendering. Other project renderer settings and the default renderer are left intact.
  var serialized=new SerializedObject(data);var rendering=serialized.FindProperty("m_RenderingMode");if(rendering!=null){rendering.intValue=0;serialized.ApplyModifiedProperties();}
  var assets=new HashSet<RenderPipelineAsset>();if(GraphicsSettings.currentRenderPipeline!=null)assets.Add(GraphicsSettings.currentRenderPipeline);if(GraphicsSettings.defaultRenderPipeline!=null)assets.Add(GraphicsSettings.defaultRenderPipeline);
  for(int i=0;i<QualitySettings.names.Length;i++){var a=QualitySettings.GetRenderPipelineAssetAt(i);if(a!=null)assets.Add(a);}
  foreach(var a in assets){if(!a.GetType().FullName.Contains("Universal"))continue;var so=new SerializedObject(a);var list=so.FindProperty("m_RendererDataList");if(list==null||!list.isArray)throw new InvalidOperationException("URP renderer list was not found on "+a.name);bool exists=false;for(int i=0;i<list.arraySize;i++)if(list.GetArrayElementAtIndex(i).objectReferenceValue==data){exists=true;break;}if(exists)continue;
   Undo.RecordObject(a,"Register Bastion 3D renderer");int index=list.arraySize;list.arraySize++;list.GetArrayElementAtIndex(index).objectReferenceValue=data;so.ApplyModifiedProperties();EditorUtility.SetDirty(a);
  }
  EditorUtility.SetDirty(data);return data;
 }
 public static void Camera(Camera camera){if(camera==null)return;var data=Renderer();MBRendering.CameraData(camera.gameObject);var bridge=camera.GetComponent<MBPipelineCamera>();if(bridge==null)bridge=Undo.AddComponent<MBPipelineCamera>(camera.gameObject);bridge.Assign(data);EditorUtility.SetDirty(bridge);}
 [MenuItem("Bastion 3D/Repair Materials & Camera")]
 public static void Repair(){
  if(!Available())return;Surface();var camera=UnityEngine.Camera.main;if(camera!=null){Camera(camera);UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(camera.gameObject.scene);}AssetDatabase.SaveAssets();SceneView.RepaintAll();
  EditorUtility.DisplayDialog("Bastion compatibility updated","Active pipeline: "+MBRendering.Pipeline+". Materials have been updated."+(camera==null?" Create the playable scene next.":" The Main Camera is configured. Save the scene, then press Play.")+(MBRendering.Pipeline=="HDRP"?" HDRP uses an unlit material fallback.":""),"OK");
 }
}
}
