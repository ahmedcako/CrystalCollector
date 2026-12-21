using UnityEngine;
[RequireComponent(typeof(Camera))]
public class ScreenFinish : MonoBehaviour
{
    Material effect;
    void OnEnable(){var shader=Shader.Find("Collector/ScreenFinish");if(shader && shader.isSupported)effect=new Material(shader);}
    void OnRenderImage(RenderTexture src,RenderTexture dst){if(effect)Graphics.Blit(src,dst,effect);else Graphics.Blit(src,dst);}
    void OnDisable(){if(effect)Destroy(effect);}
}
