using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WhackAMoleController : MonoBehaviour
{
    public Transform playerVR;

    public Transform[] positions;
    public GameObject wyrm;
    public GameObject wyrmCollision;

    public Slider healthBar;

    public float timeToMove = 5.0f; // Tiempo de espera entre movimientos
    public float stayVisibleTime = 2.0f; // Tiempo de visibilidad
    public float animationDuration = 0.5f; // Duración de la animación de subida/bajada
    public float height = 1.0f; // altura en la que sube

    private Coroutine moveCoroutine;

    [Header("Audio")]
    public AudioSource audioSource;
    //public AudioClip growlSource;

    // Start is called before the first frame update
    void Start()
    {
        healthBar.value = wyrm.GetComponent<WyrmHealth>().currentHealth;
        moveCoroutine = StartCoroutine(MoveMolePeriodically());
    }

    // Update is called once per frame
    void Update()
    {
        //healthBar.value = wyrm.GetComponent<WyrmHealth>().currentHealth;
    }

    public void moveMole()
    {
        StartCoroutine(MoveWyrm());
    }


    IEnumerator MoveMolePeriodically()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeToMove);
            StartCoroutine(MoveWyrm());
        }
    }

    private IEnumerator MoveWyrm()
    {
        // Elegir una posición aleatoria y mover el wyrm
        int randomIndex = Random.Range(0, positions.Length);
        wyrm.transform.position = positions[randomIndex].position;
        wyrm.transform.LookAt(new Vector3(playerVR.position.x, wyrm.transform.position.y, playerVR.position.z));

        // Guardar la posición actual del wyrm como punto de inicio
        Vector3 originalPos = wyrm.transform.position;
        Vector3 targetPos = originalPos + Vector3.up * height; // Ajusta la altura de la subida

        wyrmCollision.GetComponent<BoxCollider>().enabled = false;

        if (audioSource != null)
            audioSource.Play();
        // Animación de subida
        yield return StartCoroutine(MoveVertically(wyrm, originalPos, targetPos, animationDuration));
        

        wyrmCollision.GetComponent<BoxCollider>().enabled = true;

        // Mantener visible por un tiempo
        yield return new WaitForSeconds(stayVisibleTime);
        if (audioSource != null)
            audioSource.Stop();

        wyrmCollision.GetComponent<BoxCollider>().enabled = false;

        // Animación de bajada
        yield return StartCoroutine(MoveVertically(wyrm, targetPos, originalPos, animationDuration));

        wyrmCollision.GetComponent<BoxCollider>().enabled = true;
    }

    private IEnumerator MoveVertically(GameObject obj, Vector3 startPos, Vector3 endPos, float duration)
    {
        
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            obj.transform.position = Vector3.Lerp(startPos, endPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        obj.transform.position = endPos;
        wyrm.GetComponent<WyrmHealth>().anim.SetBool("IsDamaged", false);
    }


    public void OnDamageReceived()
    {
        // Detener el movimiento actual si está en curso
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        StopAllCoroutines();
        StartCoroutine(DamageReaction());
        moveCoroutine = StartCoroutine(MoveMolePeriodically());
    }

    private IEnumerator DamageReaction()
    {
        //wyrm.GetComponent<WyrmHealth>().anim.SetBool("IsDamaged", true);
        wyrmCollision.GetComponent<BoxCollider>().enabled = false;

        Vector3 shakePos = wyrm.transform.position + Vector3.up * 0.2f;
        float reactionTime = 0.2f;
        float elapsedTime = 0;
        while (elapsedTime < reactionTime)
        {
            wyrm.transform.position = Vector3.Lerp(wyrm.transform.position, shakePos, elapsedTime / reactionTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        wyrm.transform.position = shakePos;

        yield return StartCoroutine(MoveVertically(wyrm, wyrm.transform.position, wyrm.transform.position - Vector3.up * height, animationDuration));

        wyrmCollision.GetComponent<BoxCollider>().enabled = true;
    }

    public void winCondition()
    {
        Debug.Log("¡Has ganado!");
        StopAllCoroutines(); // Detener todos los coroutines para que el wyrm no se mueva más
                             //wyrm.SetActive(false);

        GameManager.Instance.playVictorySound();
        GameManager.Instance.LevelWyrmCompleted = true;
        GameManager.Instance.AddMonsterToBox(4);
        Invoke(nameof(returnToMain), 5f);
    }

    void returnToMain()
    {
        GameManager.Instance.LoadLoby();
    }
}