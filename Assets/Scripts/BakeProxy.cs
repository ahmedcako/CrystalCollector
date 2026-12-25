using UnityEngine;

// The editor uses this geometry and light to bake the probe data.
// Gameplay creates its own floor and lights when the scene starts.
public sealed class BakeProxy : MonoBehaviour
{
    void Awake() { gameObject.SetActive(false); }
}
