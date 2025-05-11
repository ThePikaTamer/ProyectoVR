using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MonsterSlot : MonoBehaviour
{
    public Image iconImage;
    public Text nameText;
    public Toggle selectToggle;

    private int monsterIndex;
    private Action<int, bool> onToggle;

    /// <summary>
    /// Sólo recibe el índice y muestra un texto genérico.
    /// </summary>
    public void Setup(int index, Action<int, bool> callback)
    {
        monsterIndex = index;
        nameText.text = "Monstruo " + index;   // o cualquier etiqueta que prefieras

        //Aquí asignamos el sprite desde el GameManager
        var sprites = GameManager.Instance.monsterSprites;
        if (index >= 0 && index < sprites.Count)
            iconImage.sprite = sprites[index];
        else
            Debug.LogWarning($"No hay sprite para el índice {index}.");

        onToggle = callback;
        selectToggle.onValueChanged.AddListener(isOn => onToggle(monsterIndex, isOn));
    }
}
