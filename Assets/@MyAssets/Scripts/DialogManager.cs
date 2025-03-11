using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogManager : MonoBehaviour
{
    // Referencia al TextMeshProUGUI donde se mostrará el diálogo.
    public TextMeshProUGUI dialogText;

    // Referencia al panel de la UI con los botones que se quiere desactivar mientras se muestra el diálogo.
    public GameObject actionPanel;

    // Velocidad con la que se "escribe" el texto y el tiempo de espera tras completarlo.
    public float typeDelay = 0.05f;
    public float holdTime = 1.0f;

    // Muestra el mensaje letra a letra y luego espera un tiempo
    public IEnumerator ShowDialog(string message)
    {
        // Desactivar la interfaz de acciones para evitar que se puedan pulsar botones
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
