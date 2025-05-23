using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeRecruit : MonoBehaviour
{
    [SerializeField] private float currentLife;
    private float maxLife;

    private bool isAddingWater = false; // Para controlar cuándo se invoca addWater
    //private bool hasTriggeredCapture = false;
    private BucketFillSystem currentBucket;    // <- guarda la ref. al cubo
    //public BucketFillSystem currentBucket;    // <- guarda la ref. al cubo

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
        if (currentLife >= maxLife)// && !hasTriggeredCapture)
        {
            //hasTriggeredCapture = true; //así se hace una sola vez
            catchActive.SetActive(true);
            GameManager.Instance.LevelSlimeCompleted = true;
            GameManager.Instance.AddMonsterToBox(0);
            Invoke(nameof(returnToMain), 5f);
        }
    }


    private void OnParticleCollision(GameObject other)
    {
        if (other.tag == "Water" && !isAddingWater) // Verifica que aún no se está invocando
        {
            // 1) guardamos el cubo que vierte
            currentBucket = other.GetComponentInParent<BucketFillSystem>();
            if (currentBucket == null) return;

            // 2) arrancamos la invocación
            isAddingWater = true;
            InvokeRepeating(nameof(AddWaterFromBucket), 1f, 1f);
        }
    }

    void AddWaterFromBucket()
    {
        // Si el cubo dejó de verter, cancelamos TODO
        if (currentBucket == null || !currentBucket.filling)
        {
            isAddingWater = false;
            CancelInvoke(nameof(AddWaterFromBucket));
            return;
        }

        // Si sigue vertiendo, le damos agua
        if (currentLife < maxLife)
        {
            currentLife += 0.1f;
            currentLife = Mathf.Min(currentLife, maxLife);
            Debug.Log("Vida actual del slime: " + currentLife);
        }
    }

    //si is Catchable= true--> activar el script de capturar monstruo
    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }
}