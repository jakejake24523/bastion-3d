using System;
using UnityEngine;
using UnityEngine.Rendering;
namespace Mossbound {
/// <summary>Pipeline selection without a mandatory URP/HDRP assembly dependency.</summary>
public static class MBRendering {
 public static string Pipeline {
  get {var asset=GraphicsSettings.currentRenderPipeline;if(asset==null)return "Built-In";string name=asset.GetType().FullName;if(name.Contains("Universal"))return "URP";if(name.Contains("HDRenderPipeline"))return "HDRP";return name;}
 }
 public static Shader FindShader(){string p=Pipeline;return Shader.Find(p=="Built-In"?"Standard":p=="URP"?"Universal Render Pipeline/Lit":p=="HDRP"?"HDRP/Unlit":"Hidden/InternalErrorShader");}
 public static bool KnownPipeline=>Pipeline=="Built-In"||Pipeline=="URP"||Pipeline=="HDRP";
 public static void Configure(Material m){
  Shader shader=FindShader();if(shader==null)throw new InvalidOperationException("Missing shader for "+Pipeline+". Check the render-pipeline package installation.");
  if(m.shader!=shader){m.shader=shader;m.shaderKeywords=new string[0];}
  SetFloat(m,"_Metallic",.12f);SetFloat(m,"_Glossiness",.28f);SetFloat(m,"_Smoothness",.28f);SetFloat(m,"_Surface",0);SetFloat(m,"_SurfaceType",0);SetFloat(m,"_ZWrite",1);
  foreach(string property in new[]{"_Color","_BaseColor","_UnlitColor"})if(m.HasProperty(property))m.SetColor(property,Color.white);
  m.renderQueue=-1;
 }
 static void SetFloat(Material m,string property,float value){if(m.HasProperty(property))m.SetFloat(property,value);}
 public static void SetTexture(Material m,Texture texture){foreach(string p in new[]{"_MainTex","_BaseMap","_BaseColorMap","_UnlitColorMap"})if(m.HasProperty(p))m.SetTexture(p,texture);if(m.HasProperty("_UnlitColorMap"))m.EnableKeyword("_UNLIT_COLOR_MAP");}
 public static void SetTint(MaterialPropertyBlock block,Color color){block.SetColor("_Color",color);block.SetColor("_BaseColor",color);block.SetColor("_UnlitColor",color);}
 public static Type FindType(string fullName){foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){Type type=assembly.GetType(fullName,false);if(type!=null)return type;}return null;}
 public static Component CameraData(GameObject camera){string name=Pipeline=="URP"?"UnityEngine.Rendering.Universal.UniversalAdditionalCameraData":Pipeline=="HDRP"?"UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData":null;if(name==null)return null;Type t=FindType(name);return t==null?null:camera.GetComponent(t)??camera.AddComponent(t);}
}
}
