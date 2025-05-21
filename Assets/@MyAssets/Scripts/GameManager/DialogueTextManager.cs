using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueTextManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;          // Panel que contiene el diálogo completo
    public TextMeshProUGUI dialogueText;      // Texto donde se escribe
    public Button nextButton;                 // Botón “Siguiente”
    public GameObject repeatPromptPanel;      // Panel con prompt de “¿Repetir?”
    public Button yesRepeatButton;
    public Button noRepeatButton;

    [Header("Type Settings")]
    public float typeDelay = 0.05f;

    private string[] sentences;
    private int index = 0;
    private Coroutine typingCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        // 1) Forzamos la carga
        if (DialogueLoader.Dialogues == null)
        {
            Debug.LogError("[DialogueManager] ¡Los diálogos no han cargado!");
            return;
        }

        // 2) Luego buscamos la escena actual
        string sceneKey = SceneManager.GetActiveScene().name.ToLower();
        if (!DialogueLoader.Dialogues.TryGetValue(sceneKey, out sentences))
        {
            Debug.LogWarning($"[DialogueManager] No hay diálogos para la escena '{sceneKey}'");
            return;
        }

        // 3) Hook de botones
        nextButton.onClick.AddListener(OnNextClicked);
        yesRepeatButton.onClick.AddListener(OnYesRepeat);
        noRepeatButton.onClick.AddListener(OnNoRepeat);

        // 4) Iniciar primer frase
        ShowSentence();
    }

    void ShowSentence()
    {
        dialoguePanel.SetActive(true);
        repeatPromptPanel.SetActive(false);
        dialogueText.text = "";
        typingCoroutine = StartCoroutine(TypeSentence(sentences[index]));
    }

    IEnumerator TypeSentence(string sentence)
    {
        nextButton.interactable = false;
        foreach (char c in sentence)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typeDelay);
        }
        nextButton.interactable = true;
    }

    void OnNextClicked()
    {
        // Si aún está tipeando, saltar al final
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = sentences[index];
            nextButton.interactable = true;
            typingCoroutine = null;
            return;
        }

        index++;
        if (index < sentences.Length)
        {
            ShowSentence();
        }

        else
        {
            // Fin de todas las frases: mostrar prompt de repetición
            dialoguePanel.SetActive(false);
            repeatPromptPanel.SetActive(true);
        }
    }

    void OnYesRepeat()
    {
        index = 0;
        ShowSentence();
    }

    void OnNoRepeat()
    {
        repeatPromptPanel.SetActive(false);
        // Aquí puedes notificar al resto del sistema que el diálogo ha terminado
        // e.g.: SendMessage("OnDialogueFinished");
    }
}
