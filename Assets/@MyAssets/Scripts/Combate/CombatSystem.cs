using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    public ElementLoader _elementLoader;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int CalcularDaño(Monster atacante, Monster defensor, Attack ataque)
    {
        int dañoBase = ataque.daño;
        int dañoReal = dañoBase + atacante.ataque - defensor.defensa;

        // Verificar si el elemento del ataque es efectivo o resistente
        if (_elementLoader.EsEfectivoContra(ataque.elemento, defensor.elemento))
        {
            dañoReal = (int)(dañoReal * 1.5f); // Daño aumentado en 50%
        }
        else if (_elementLoader.EsResistenteContra(ataque.elemento, defensor.elemento))
        {
            dañoReal = (int)(dañoReal * 0.5f); // Daño reducido en 50%
        }

        return Mathf.Max(dañoReal, 0);
    }

    // Método para iniciar el combate, ejemplo de uso
    public void RealizarAtaque(Monster atacante, Monster defensor, Attack ataque)
    {
        int daño = CalcularDaño(atacante, defensor, ataque);
        defensor.puntosSalud -= daño;
        Debug.Log($"{atacante.nombre} usa {ataque.nombre} contra {defensor.nombre} y causa {daño} de daño. Salud restante del defensor: {defensor.puntosSalud}");
    }
}
