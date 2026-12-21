using UnityEngine;
public class PhysicsMote : MonoBehaviour
{
    int contacts;
    void OnCollisionEnter(Collision collision)
    {
        contacts++;
        if(contacts>=3){Destroy(gameObject);return;}
        var body=GetComponent<Rigidbody>();
        body.AddForce(Vector3.up*1.2f,ForceMode.VelocityChange);
    }
}
