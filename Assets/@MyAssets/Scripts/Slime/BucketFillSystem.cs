using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BucketFillSystem : MonoBehaviour
{
    public Slider fillSlider;
    public float currentWater;

    [SerializeField] bool isFilled;
    public bool filling=false;

    public GameObject waterParticles;

    private bool isInvoking = false; // Para controlar cuándo está invocando removeWater


    // Start is called before the first frame update
    void Start()
    {
        fillSlider.value = 0.0f;
        isFilled = false;
        waterParticles.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //if ((Vector3.Angle(Vector3.down, transform.forward) <= 90f)&&isFilled==true)
        if (this.transform.rotation.eulerAngles.z>=90 &&isFilled==true)
        {
            filling = true;
            waterParticles.SetActive(true);

            if (!isInvoking) // Solo invoca si no se está ya invocando
            {
                InvokeRepeating("removeWater", 1f, 1f);
                isInvoking = true;
            }
        }
        
        else
        {
            filling = false;
            waterParticles.SetActive(false);

            if (isInvoking) // Cancela si ya no se cumple la condición
            {
                CancelInvoke("removeWater");
                isInvoking = false;
            }
        }

        if (currentWater <= 0.0f)
            isFilled = false;

        fillSlider.value= currentWater;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Water")
        {
            currentWater = fillSlider.maxValue;
            isFilled = true;
        }
    }

    void removeWater()
    {
        if (currentWater > fillSlider.minValue)
        {
            currentWater -= 0.1f;
        }
        else
        {
            CancelInvoke("removeWater"); // Detén cuando el agua llegue al mínimo
            isInvoking = false;
        }
    }
}

//código arreglado con sugerencias de ChatGPT