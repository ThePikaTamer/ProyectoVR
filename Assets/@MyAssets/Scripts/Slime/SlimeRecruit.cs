using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeRecruit : MonoBehaviour
{
    [SerializeField] private float currentLife;
    private float maxLife;

    private bool isAddingWater = false; // Para controlar cuándo se invoca addWater

    private CatchMonster isCatchable;
    public GameObject catchActive;
    
    // Start is called before the first frame update
    void Start()
    {
        maxLife = 5;
        currentLife = Random.Range(0.0f, 2.5f);
        catchActive.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(currentLife>=maxLife)
        {
            catchActive.SetActive(true); //cambiar: animación de slime
            //isCatchable.isCatchable=true;
            
            GameManager.Instance.LevelSlimeCompleted = true;
            Invoke(nameof(returnToMain), 5f);
        }
    }

    public void addWater(BucketFillSystem fill)
    {
        if(fill.filling && currentLife < maxLife)
        {
            currentLife += 0.1f;
            currentLife = Mathf.Min(currentLife, maxLife); // Asegura que no pase de maxLife
            Debug.Log("Vida actual del slime: " + currentLife);
        }
    }

    /*private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Water" && !isAddingWater) // Verifica que aún no se está invocando
        {
            BucketFillSystem bucket = other.GetComponentInParent<BucketFillSystem>();

            if (bucket != null)
            {
                isAddingWater = true;
                InvokeRepeating("AddWaterFromBucket", 1f, 1f);
            }
        }
    }*/

    private void OnParticleCollision(GameObject other)
    {
        if (other.tag == "Water" && !isAddingWater) // Verifica que aún no se está invocando
        {
            BucketFillSystem bucket = other.GetComponentInParent<BucketFillSystem>();

            if (bucket != null)
            {
                isAddingWater = true;
                InvokeRepeating("AddWaterFromBucket", 1f, 1f);
            }
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Water")
        {
            isAddingWater = false;
            CancelInvoke("AddWaterFromBucket"); // Detén la invocación cuando salga del agua
        }
    }

    void AddWaterFromBucket()
    {
        if (isAddingWater)
        {
            BucketFillSystem bucket = FindObjectOfType<BucketFillSystem>(); // Obtén el cubo que está llenando
            if (bucket != null)
            {
                addWater(bucket);
            }
        }
    }

    //si is Catchable= true--> activar el script de capturar monstruo

    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }
}