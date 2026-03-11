using UnityEngine;

public class FollowerNoSmooth : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;

    void Update()
    {
        this.transform.position = target.transform.position + offset;
    }
}
