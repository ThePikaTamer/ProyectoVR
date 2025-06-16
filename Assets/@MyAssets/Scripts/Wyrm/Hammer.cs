using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hammer : MonoBehaviour
{
    public float force;
    public WyrmHealth wyrmHealth;

    private AudioSource audioSource;
    public AudioClip hitClip;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void calculateForce()
    {



    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wyrm"))
        {
            if (hitClip != null)
                audioSource.PlayOneShot(hitClip);

            wyrmHealth.takeDamage(force);
        }
    }
}
