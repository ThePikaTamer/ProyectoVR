using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hammer : MonoBehaviour
{
    public float force;
    public WyrmHealth wyrmHealth;
    
    // Start is called before the first frame update
    void Start()
    {
        //wyrmHealth=
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void calculateForce()
    {



    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wyrm"))
        {
            //other.GetComponent<WyrmHealth>().takeDamage(force);
            wyrmHealth.takeDamage(force);
        }
    }
}
