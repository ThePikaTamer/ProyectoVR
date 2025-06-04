using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hammer : MonoBehaviour
{
    public float force;
    public WyrmHealth wyrmHealth;
    
    private void calculateForce()
    {



    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wyrm"))
        {
            wyrmHealth.takeDamage(force);
        }
    }
}
