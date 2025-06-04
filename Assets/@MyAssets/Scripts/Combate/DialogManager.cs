using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogManager : MonoBehaviour
{
    public TextMeshProUGUI dialogText;
    public GameObject actionPanel;

    // Velocidad con la que se "escribe" el texto y el tiempo de espera
    public float typeDelay = 0.05f;
    public float holdTime = 1.0f;

    // Muestra el mensaje letra a letra y luego espera un tiempo
    public IEnumerator ShowDialog(string message)
    {
        // Desactivar la interfaz de acciones para evitar que se puedan pulsar botones mientras está el texto
        if (actionPanel != null)
            actionPanel.SetActive(false);

        dialogText.text = "";
        for (int i = 0; i < message.Length; i++)
        {
            dialogText.text += message[i];
            yield return new WaitForSeconds(typeDelay);
        }
        yield return new WaitForSeconds(holdTime);

        // Reactivar la interfaz
        if (actionPanel != null)
            actionPanel.SetActive(true);
    }

    // Limpia el diálogo (opcional)
    public void ClearDialog()
    {
        dialogText.text = "";
    }
}
