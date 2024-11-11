using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MonsterLoader : MonoBehaviour
{
    public List<Monster> monstruos;
    public AttackLoader attackLoader;

    // Start is called before the first frame update
    void Start()
    {
        LoadMonsters();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LoadMonsters()
    {
        string path = Application.streamingAssetsPath + "/monstruos.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            MonsterData data = JsonUtility.FromJson<MonsterData>(json);
            monstruos = new List<Monster>();

            foreach (Monster monster in data.monstruos)
            {
                // Convertir lista de IDs en lista de ataques reales
                List<Attack> ataques = new List<Attack>();
                foreach (string attackId in monster.ataquesIds)
                {
                    Attack ataque = attackLoader.GetAttackById(attackId);
                    if (ataque != null)
                    {
                        ataques.Add(ataque);
                    }
                }
                monster.ataques = ataques;
                monstruos.Add(monster);
            }
        }
        else
        {
            Debug.LogError("Archivo JSON de monstruos no encontrado en " + path);
        }
    }
}
