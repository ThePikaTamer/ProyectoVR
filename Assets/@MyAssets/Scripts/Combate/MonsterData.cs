using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Monster
{
    public string nombre;
    public int puntosSalud;
    public int ataque;
    public int magia;
    public int defensa;
    public int resistencia;
    public int velocidad;
    public string elemento; // Elemento del ataque (fuego, agua, etc.)
    public List<Attack> ataquesIds; // Lista de IDs de ataques
    [System.NonSerialized] public List<Attack> ataques; // Lista de ataques reales, se asignará después
}

[System.Serializable]
public class Attack
{
    public string id;
    public string nombre;
    public int daño;
    public string tipo;
    public string elemento;
}

[System.Serializable]
public class MonsterData
{
    public List<Monster> monstruos; // Lista de monstruos
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
