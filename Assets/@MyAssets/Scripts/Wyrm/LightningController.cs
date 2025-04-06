using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningController : MonoBehaviour
{
    public GameObject lightning1;
    public GameObject lightning2;
    public GameObject lightning3;

    private AudioSource audioSource;
    public AudioClip[] lightningAudios;

    // Start is called before the first frame update
    void Start()
    {
        lightning1.SetActive(false);
        lightning2.SetActive(false);
        lightning3.SetActive(false);

        audioSource = gameObject.GetComponent<AudioSource>();
        Invoke("CallLightning", 1.75f);//hacerlo más largo, quizás?
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CallLightning()
    {
        int rand = Random.Range(0, 3); //cada 30 seconds?
        //change to switch?
        if(rand==0)
        {
            lightning1.SetActive(true);
            Invoke("EndLightning", .125f);
            Invoke("CallThunder", .375f);
        }
        else if (rand==1)
        {
            lightning2.SetActive(true);
            Invoke("EndLightning", .105f);
            Invoke("CallThunder", .195f);
        }
        else
        {
            lightning3.SetActive(true);
            Invoke("EndLightning", .75f);
            CallThunder();
        }
    }


    void EndLightning()
    {
        lightning1.SetActive(false);
        lightning2.SetActive(false);
        lightning3.SetActive(false);

        float randTime = Random.Range(3.5f, 7.7f);
        Invoke("CallLightning", randTime);//hacerlo más largo, quizás?
    }

    void CallThunder()
    {
        //lightningAudio.SetActive(true); //añadir más con random para crear más variedad
        int r = Random.Range(0, lightningAudios.Length);
        audioSource.PlayOneShot(lightningAudios[r]);
        //Invoke("EndThunder", 3.4f);
    }

    void EndThunder()
    {
        //lightningAudio.SetActive(false);
    }
}
