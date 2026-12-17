using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
namespace Mossbound {
/// <summary>Find the Bastion renderer on the active URP quality asset, instead of relying on one hardcoded index.</summary>
[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public sealed class MBPipelineCamera:MonoBehaviour {
 [SerializeField] ScriptableObject rendererData;
 RenderPipelineAsset previous;
 bool configured;
 public void Assign(ScriptableObject data){rendererData=data;configured=false;Refresh();}
 void OnEnable(){configured=false;Refresh();}
 void Update(){if(!configured||previous!=GraphicsSettings.currentRenderPipeline)Refresh();}
 void Refresh(){
  previous=GraphicsSettings.currentRenderPipeline;configured=true;
  var component=MBRendering.CameraData(gameObject);if(MBRendering.Pipeline!="URP"||component==null||previous==null)return;
  if(rendererData==null)rendererData=Resources.Load<ScriptableObject>("Mossbound/Rendering/Bastion3DRenderer");
  if(rendererData==null)return;
  var field=previous.GetType().GetField("m_RendererDataList",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);
  var list=field==null?null:field.GetValue(previous) as System.Array;if(list==null)return;
  for(int i=0;i<list.Length;i++)if(ReferenceEquals(list.GetValue(i),rendererData)){
   var method=component.GetType().GetMethod("SetRenderer",new[]{typeof(int)});if(method!=null)method.Invoke(component,new object[]{i});return;
  }
  Debug.LogWarning("Bastion renderer is not registered on this URP asset. Use Bastion 3D > Repair Materials & Camera.",this);
 }
}
}
