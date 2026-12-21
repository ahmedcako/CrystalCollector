using UnityEngine;
public class OrbitGuide : MonoBehaviour
{
    Transform pivot, orb;
    float time;
    readonly Vector3 a=new Vector3(-2,2,6), b=new Vector3(-2,5,6), c=new Vector3(2,5,6), d=new Vector3(2,2,6);
    public void Initialize(Material material)
    {
        pivot=new GameObject("Guide parent").transform;
        var child=new GameObject("Guide path").transform;child.SetParent(pivot,false);
        var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);sphere.name="Guide orb";
        sphere.transform.SetParent(child,false);sphere.transform.localScale=Vector3.one*.22f;
        sphere.GetComponent<Renderer>().sharedMaterial=material;Destroy(sphere.GetComponent<Collider>());orb=sphere.transform;
    }
    void Update()
    {
        if(!orb)return;
        time+=Time.deltaTime*.2f;
        float t=Mathf.PingPong(time,1);
        Vector3 ab=Vector3.Lerp(a,b,t),bc=Vector3.Lerp(b,c,t),cd=Vector3.Lerp(c,d,t);
        orb.localPosition=Vector3.Lerp(Vector3.Lerp(ab,bc,t),Vector3.Lerp(bc,cd,t),t);
        pivot.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(0,Mathf.Sin(time)*5,0),Time.deltaTime);
    }
}
