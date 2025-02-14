using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class JsonLoader : MonoBehaviour
{
    public MonsterList monsterList;
    public AttackList attackList;
    // Si en el futuro quieres usar los datos de elementos, crea una clase similar

    void Awake()
    {
        StartCoroutine(LoadData());
    }

    IEnumerator LoadData()
    {
        string monstruosPath = System.IO.Path.Combine(Application.streamingAssetsPath, "monstruos.json");
        string ataquesPath = System.IO.Path.Combine(Application.streamingAssetsPath, "ataques.json");
        string elementosPath = System.IO.Path.Combine(Application.streamingAssetsPath, "elementos.json");

        // Cargar monstruos.json
        UnityWebRequest requestMonstruos = UnityWebRequest.Get(monstruosPath);
        yield return requestMonstruos.SendWebRequest();

        if (requestMonstruos.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error cargando monstruos.json: " + requestMonstruos.error);
        }
        else
        {
            monsterList = JsonUtility.FromJson<MonsterList>(requestMonstruos.downloadHandler.text);
            // Inicializamos la salud de cada monstruo
            foreach (Monster m in monsterList.monstruos)
            {
                m.Initialize();
            }
        }

        // Cargar ataques.json
        UnityWebRequest requestAtaques = UnityWebRequest.Get(ataquesPath);
        yield return requestAtaques.SendWebRequest();

        if (requestAtaques.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error cargando ataques.json: " + requestAtaques.error);
        }
        else
        {
            attackList = JsonUtility.FromJson<AttackList>(requestAtaques.downloadHandler.text);
        }
    }
}
