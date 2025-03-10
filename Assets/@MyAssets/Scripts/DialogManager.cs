using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogManager : MonoBehaviour
{
    /*public float delay=0.1f;
    public string fullText;
    private string currentText = "";

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ShowText());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator ShowText()
    {
        for (int i = 0; i < fullText.Length; i++)
        {
            currentText = fullText.Substring(0, i);
            this.GetComponent<TextMeshProUGUI>().text = currentText;
            yield return new WaitForSeconds(delay);
        }
    }*/
    // Referencia al TextMeshProUGUI donde se mostrará el diálogo.
    public TextMeshProUGUI dialogText;

    // Velocidad con la que se "escribe" el texto y el tiempo de espera tras completarlo.
    public float typeDelay = 0.05f;
    public float holdTime = 1.0f;

    // Muestra el mensaje letra a letra y luego espera un tiempo
    public IEnumerator ShowDialog(string message)
    {
        dialogText.text = "";
        for (int i = 0; i < message.Length; i++)
        {
            dialogText.text += message[i];
            yield return new WaitForSeconds(typeDelay);
        }
        yield return new WaitForSeconds(holdTime);
    }

    // Limpia el diálogo (opcional)
    public void ClearDialog()
    {
        dialogText.text = "";
    }
}
