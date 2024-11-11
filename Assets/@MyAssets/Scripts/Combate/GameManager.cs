using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public MonsterLoader monsterLoader; // Referencia para cargar monstruos
    public AttackLoader attackLoader;   // Referencia para cargar ataques
    public GameObject monsterPrefab;    // Prefab del monstruo base


    // Start is called before the first frame update
    void Start()
    {
        // Cargar ataques y monstruos desde los JSONs
        attackLoader = FindObjectOfType<AttackLoader>();
        monsterLoader = FindObjectOfType<MonsterLoader>();

        // Instanciar cada monstruo en una posición inicial
        foreach (var monsterData in monsterLoader.monstruos)
        {
            SpawnMonster(monsterData);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnMonster(Monster monsterData)
    {
        // Instanciar el prefab en la escena
        GameObject newMonster = Instantiate(monsterPrefab, GetRandomPosition(), Quaternion.identity);
        MonsterController controller = newMonster.GetComponent<MonsterController>();

        // Inicializar el monstruo con sus datos y el attack loader
        controller.Initialize(monsterData, attackLoader);
    }

    Vector3 GetRandomPosition()
    {
        // Genera una posición aleatoria dentro de un rango para que los monstruos se dispersen
        float x = Random.Range(-5f, 5f);
        float y = 0; // Asume terreno plano; ajusta según sea necesario
        float z = Random.Range(-5f, 5f);
        return new Vector3(x, y, z);
    }
}
