using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomMusic : MonoBehaviour
{
    public AudioClip target;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(target, transform.position);
        }

    }
}
