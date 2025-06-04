using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class RespawnObjects : MonoBehaviour
{
    [Header("Configuración de respawn")]
    public Transform referencePoint;

    public float respawnTime = 15f;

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
        timer = 0f;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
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
