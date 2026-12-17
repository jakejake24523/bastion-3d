using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace Mossbound {
// Works with either Unity input backend. No Input Actions setup needed.
public static class MBInput {
 public static bool Held(KeyCode key) {
#if ENABLE_INPUT_SYSTEM
  var k=Keyboard.current;if(k==null)return false;var c=Control(key);return c!=null&&c.isPressed;
#else
  return Input.GetKey(key);
#endif
 }
 public static bool Down(KeyCode key) {
#if ENABLE_INPUT_SYSTEM
  var c=Control(key);return c!=null&&c.wasPressedThisFrame;
#else
  return Input.GetKeyDown(key);
#endif
 }
#if ENABLE_INPUT_SYSTEM
 static UnityEngine.InputSystem.Controls.KeyControl Control(KeyCode key){
  var k=Keyboard.current;if(k==null)return null;
  switch(key){case KeyCode.Tab:return k.tabKey;case KeyCode.F:return k.fKey;case KeyCode.Q:return k.qKey;case KeyCode.Return:return k.enterKey;case KeyCode.A:return k.aKey;case KeyCode.D:return k.dKey;case KeyCode.W:return k.wKey;case KeyCode.S:return k.sKey;case KeyCode.LeftArrow:return k.leftArrowKey;case KeyCode.RightArrow:return k.rightArrowKey;case KeyCode.UpArrow:return k.upArrowKey;case KeyCode.DownArrow:return k.downArrowKey;case KeyCode.Space:return k.spaceKey;case KeyCode.E:return k.eKey;case KeyCode.Escape:return k.escapeKey;case KeyCode.F5:return k.f5Key;case KeyCode.R:return k.rKey;case KeyCode.Alpha1:return k.digit1Key;case KeyCode.Alpha2:return k.digit2Key;case KeyCode.Alpha3:return k.digit3Key;case KeyCode.Alpha4:return k.digit4Key;case KeyCode.Alpha5:return k.digit5Key;case KeyCode.Alpha6:return k.digit6Key;case KeyCode.Alpha7:return k.digit7Key;case KeyCode.Alpha8:return k.digit8Key;case KeyCode.Alpha9:return k.digit9Key;}return null;
 }
#endif
 public static Vector2 Mouse {
 get {
#if ENABLE_INPUT_SYSTEM
 return UnityEngine.InputSystem.Mouse.current==null?Vector2.zero:UnityEngine.InputSystem.Mouse.current.position.ReadValue();
#else
 return Input.mousePosition;
#endif
 }}
 public static bool Button(int b){
#if ENABLE_INPUT_SYSTEM
 var m=UnityEngine.InputSystem.Mouse.current;return m!=null&&(b==0?m.leftButton.isPressed:m.rightButton.isPressed);
#else
 return Input.GetMouseButton(b);
#endif
 }
 public static float Wheel {
 get {
#if ENABLE_INPUT_SYSTEM
 return UnityEngine.InputSystem.Mouse.current==null?0:UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y;
#else
 return Input.mouseScrollDelta.y;
#endif
 }}
}
}
