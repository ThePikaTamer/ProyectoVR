using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WyrmHealth : MonoBehaviour
{
    private float maxHealth = 100f;
    public float currentHealth;

    private WhackAMoleController controller;
    public Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        controller = GameObject.FindGameObjectWithTag("Controller").GetComponent<WhackAMoleController>();
        anim = GetComponentInChildren<Animator>();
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
            anim.SetBool("IsDamaged", true);
            controller.OnDamageReceived();
        }

        if (currentHealth<=0)
        {
            currentHealth = 0;
            anim.SetBool("IsDeffeated", true);
            controller.winCondition();
        }
    }
}
