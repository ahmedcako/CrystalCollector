using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
public static class CollectorInput
{
    public static bool Key(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        var k=Keyboard.current;if(k==null)return false;
        switch(key){
            case KeyCode.W:return k.wKey.isPressed;
            case KeyCode.A:return k.aKey.isPressed;
            case KeyCode.S:return k.sKey.isPressed;
            case KeyCode.D:return k.dKey.isPressed;
            case KeyCode.UpArrow:return k.upArrowKey.isPressed;
            case KeyCode.DownArrow:return k.downArrowKey.isPressed;
            case KeyCode.LeftArrow:return k.leftArrowKey.isPressed;
            case KeyCode.RightArrow:return k.rightArrowKey.isPressed;
        }
        return false;
#else
        return Input.GetKey(key);
#endif
    }
    public static bool Press(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        var k=Keyboard.current;if(k==null)return false;
        if(key==KeyCode.C)return k.cKey.wasPressedThisFrame;
        if(key==KeyCode.Return)return k.enterKey.wasPressedThisFrame;
        return false;
#else
        return Input.GetKeyDown(key);
#endif
    }
    public static bool Click(){
#if ENABLE_INPUT_SYSTEM
        return Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }
    public static Vector2 Pointer {
        get {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current!=null?Mouse.current.position.ReadValue():Vector2.zero;
#else
            return Input.mousePosition;
#endif
        }
    }
}
