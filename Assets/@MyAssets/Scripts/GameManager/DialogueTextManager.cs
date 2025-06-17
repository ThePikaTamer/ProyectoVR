using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueTextManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Button nextButton;
    public GameObject repeatPromptPanel;
    public Button yesRepeatButton;
    public Button noRepeatButton;

    [Header("Type Settings")]
    public float typeDelay = 0.05f;

    private string[] sentences;
    private int index = 0;
    private Coroutine typingCoroutine;

    void Start()
    {
        if (DialogueLoader.Dialogues == null)
        {
            Debug.LogError("[DialogueManager] ¡Los diálogos no han cargado!");
            return;
        }

        string sceneKey = SceneManager.GetActiveScene().name.ToLower();
        if (!DialogueLoader.Dialogues.TryGetValue(sceneKey, out sentences))
        {
            Debug.LogWarning($"[DialogueManager] No hay diálogos para la escena '{sceneKey}'");
            return;
        }

        nextButton.onClick.AddListener(OnNextClicked);
        yesRepeatButton.onClick.AddListener(OnYesRepeat);
        noRepeatButton.onClick.AddListener(OnNoRepeat);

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

        typingCoroutine = null;
    }

    void OnNextClicked()
    {
        // Si aún está escribiendo, saltar al final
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
    }
}
