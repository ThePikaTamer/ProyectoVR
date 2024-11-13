using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WyrmHealth : MonoBehaviour
{
    private float maxHealth = 100f;
    public float currentHealth;

    private WhackAMoleController controller;

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        controller = GameObject.FindGameObjectWithTag("Controller").GetComponent<WhackAMoleController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void takeDamage(float damage)
    {
        currentHealth -= damage;
        controller.healthBar.value = currentHealth;
        if (currentHealth > 0)
        {
            controller.moveMole();
        }

        if (currentHealth<=0)
        {
            currentHealth = 0; // Asegurar que no sea negativo
            controller.winCondition();
        }
    }
}
