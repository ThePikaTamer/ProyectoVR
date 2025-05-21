using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class RespawnObjects : MonoBehaviour
{
    [Header("Configuración de respawn")]
    [Tooltip("Transform vacío que marca la posición y rotación de respawn")]
    public Transform referencePoint;

    [Tooltip("Tiempo en segundos antes de teletransportar si se pierde")]
    public float respawnTime = 15f;

    [Tooltip("Distancia mínima desde referencePoint para considerar perdido")]
    public float distanceThreshold = 0.5f;

    XRGrabInteractable grabInteractable;
    Rigidbody rb;

    bool isGrabbed = false;
    float timer = 0f;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnDestroy()
    {
        // Para evitar fugas al cambiar de escena
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        timer = 0f; // reiniciamos por si estaba contando
    }

    void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
        // el timer seguirá contando en Update si está fuera del umbral
    }

    void Update()
    {
        // Si no está agarrado Y está más lejos de lo permitido
        if (!isGrabbed && Vector3.Distance(transform.position, referencePoint.position) > distanceThreshold)
        {
            timer += Time.deltaTime;
            if (timer >= respawnTime)
                Respawn();
        }
        else
        {
            // Si lo cogen o lo devuelven cerca, reseteamos el contador
            timer = 0f;
        }
    }

    void Respawn()
    {
        // Detenemos toda física
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Teletransportamos a la posición y rotación original
        transform.SetPositionAndRotation(referencePoint.position, referencePoint.rotation);

        // Reiniciamos el timer
        timer = 0f;
    }
}
