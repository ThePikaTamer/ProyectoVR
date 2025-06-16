using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeRecruit : MonoBehaviour
{
    [SerializeField] private float currentLife;
    private float maxLife;

    private bool isAddingWater = false;
    private bool hasTriggeredCapture = false;
    private BucketFillSystem currentBucket;

    public GameObject catchActive;

    [SerializeField] private Animator slimeAnimator;


    void Start()
    {
        maxLife = 5;
        currentLife = Random.Range(0.0f, 2.5f);
        catchActive.SetActive(false);
    }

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

            if (!hasTriggeredCapture)
            {
                hasTriggeredCapture = true;
                catchActive.SetActive(true);
                GameManager.Instance.playVictorySound();
                GameManager.Instance.LevelSlimeCompleted = true;
                GameManager.Instance.AddMonsterToBox(0);
                Invoke(nameof(returnToMain), 5f);
            }
        }
    }


    private void OnParticleCollision(GameObject other)
    {
        if (other.tag == "Water" && !isAddingWater)
        {
            currentBucket = other.GetComponentInParent<BucketFillSystem>();
            if (currentBucket == null) return;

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

    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }
}