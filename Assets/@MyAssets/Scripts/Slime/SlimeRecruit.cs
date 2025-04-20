using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeRecruit : MonoBehaviour
{
    [SerializeField] private float currentLife;
    private float maxLife;

    private bool isAddingWater = false; // Para controlar cuándo se invoca addWater
    private bool hasTriggeredCapture = false;

    private CatchMonster isCatchable;
    public GameObject catchActive;

    [SerializeField] private Animator slimeAnimator;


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
        /*float normalizedLife = Mathf.Clamp01(currentLife / maxLife);
        slimeAnimator.Play("Revive", 0, normalizedLife);
        // Si se desea congelar la animación en ese frame, habilitar la siguiente línea:
        slimeAnimator.speed = 0;

        if (currentLife>=maxLife)
        {
            catchActive.SetActive(true); //cambiar: animación de slime
            //isCatchable.isCatchable=true;
            slimeAnimator.Play("Idle");
            
            //GameManager.Instance.LevelSlimeCompleted = true;
            //Invoke(nameof(returnToMain), 5f);
        }*/

        if (currentLife < maxLife)
        {
            // Actualiza el parámetro para que la transición quede en "Revive"
            slimeAnimator.SetBool("IsGood", false);

            float normalizedLife = Mathf.Clamp01(currentLife / maxLife);
            // Reproduce la animación "Revive" en el frame proporcional según la vida
            slimeAnimator.Play("Revive", 0, normalizedLife);
            // Congela la animación en ese punto
            slimeAnimator.speed = 0;
        }
        else
        {
            // Actualiza el parámetro para activar la transición a Idle
            slimeAnimator.SetBool("IsGood", true);
            // Restaura la velocidad para reproducir la animación Idle normalmente
            slimeAnimator.speed = 1;
        }

        // Lógica para activar el catchActive y otros eventos de nivel completado
        if (currentLife >= maxLife && !hasTriggeredCapture)
        {
            hasTriggeredCapture = true; //así se hace una sola vez
            catchActive.SetActive(true);
            GameManager.Instance.LevelSlimeCompleted = true;
            GameManager.Instance.AddMonsterToBox(0);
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