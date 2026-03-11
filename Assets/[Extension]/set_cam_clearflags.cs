using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class set_cam_clearflags : MonoBehaviour
{
    public Camera cam;
    public CameraClearFlags clearFlags = CameraClearFlags.SolidColor;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cam.clearFlags = clearFlags;
        }
    }
}
