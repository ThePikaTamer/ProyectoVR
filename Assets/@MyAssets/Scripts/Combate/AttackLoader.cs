using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class Attack
{
    public string id;         // Identificador único para cada ataque
    public string nombre;
    public int daño;
    public string tipo;
    public string elemento;    // Elemento del ataque (fuego, agua, etc.)
}

[System.Serializable]
public class AttackData
{
    public List<Attack> ataques;
}

public class AttackLoader : MonoBehaviour
{
    public Dictionary<string, Attack> ataquesDictionary;

    // Start is called before the first frame update
    void Start()
    {
        LoadAttacks();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LoadAttacks()
    {
        string path = Application.streamingAssetsPath + "/ataques.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            AttackData data = JsonUtility.FromJson<AttackData>(json);
            ataquesDictionary = new Dictionary<string, Attack>();

            foreach (Attack ataque in data.ataques)
            {
                ataquesDictionary[ataque.id] = ataque;
            }
        }
        else
        {
            Debug.LogError("Archivo JSON de ataques no encontrado en " + path);
        }
    }

    public Attack GetAttackById(string id)
    {
        return ataquesDictionary.ContainsKey(id) ? ataquesDictionary[id] : null;
    }
}
