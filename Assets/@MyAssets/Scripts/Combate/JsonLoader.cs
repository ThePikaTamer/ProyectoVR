using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using UnityEngine.Events;

public class JsonLoader : MonoBehaviour
{
    public MonsterList monsterList;
    public AttackList attackList;
    //public ElementosData elementosData;

    public UnityEvent onJsonLoaded;

    void Awake()
    {
        if (onJsonLoaded == null)
            onJsonLoaded = new UnityEvent();

        StartCoroutine(LoadData());
    }

    IEnumerator LoadData()
    {
        string monstruosPath = Path.Combine(Application.streamingAssetsPath, "monstruos.json");
        string ataquesPath = Path.Combine(Application.streamingAssetsPath, "ataques.json");
        string elementosPath = Path.Combine(Application.streamingAssetsPath, "elementos.json");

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

        // Cargar elementos.json
        UnityWebRequest requestElementos = UnityWebRequest.Get(elementosPath);
        yield return requestElementos.SendWebRequest();
        if (requestElementos.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error cargando elementos.json: " + requestElementos.error);
        }
        else
        {
            ElementosData elementosData = JsonUtility.FromJson<ElementosData>(requestElementos.downloadHandler.text);
            AttackExecutor.elementosData = elementosData;
        }

        //unity event UnityEvent blabla = new UnityEvent();  blabla.Invoke();
        onJsonLoaded.Invoke();
    }
}
