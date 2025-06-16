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

    public ParticleSystem waterParticles;

    private bool isInvoking = false; // Para controlar cuándo está invocando removeWater

    private AudioSource audioSource;
    public AudioClip waterSource;


    void Start()
    {
        fillSlider.value = 0.0f;
        isFilled = false;
        //waterParticles.SetActive(false);

        waterParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        waterParticles.Clear();


        // AudioSource
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.clip = waterSource;
    }

    void Update()
    {
        if (this.transform.rotation.eulerAngles.z>=90 &&isFilled==true)
        {
            filling = true;

            if (!waterParticles.isEmitting)
            {
                waterParticles.Clear();
                waterParticles.Play();

                if (audioSource != null && !audioSource.isPlaying) //reproduce el sonido si no se está reproduciendo de antes
                    audioSource.Play();
            }

            if (!isInvoking)
            {
                InvokeRepeating(nameof(removeWater), 1f, 1f);
                isInvoking = true;
            }
        }
        
        else
        {
            filling = false;
            //waterParticles.SetActive(false);
            // Para el sistema y borra partículas activas
            if (waterParticles.isEmitting)
            {
                waterParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

                if (audioSource != null && audioSource.isPlaying)
                    audioSource.Stop();
            }

            if (isInvoking)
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
            waterParticles.Clear();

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
            CancelInvoke("removeWater");
            isInvoking = false;
        }
    }
}