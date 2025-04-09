using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Attack
{
    public string id;
    public string nombre;
    public int poder;
    public string tipo; // "físico" o "mágico"
    public string elemento;
}

[System.Serializable]
public class AttackList
{
    public List<Attack> ataques;
}

public class AttackExecutor
{
    public static ElementosData elementosData;

    // NUEVO: referencia estática a MonsterSummon para llamar a las animaciones
    public static MonsterSummon monsterSummon;


    public static IEnumerator ExecuteAttack(Monster atacante, Monster defensor, Attack attack, DialogManager dialogManager)
    {
        // ==============================
        // 1) Activar animación de ataque
        // ==============================
        if (monsterSummon != null)
        {
            monsterSummon.PlayAttackAnimation(atacante);
        }
        // Esperamos un tiempo (aprox. la duración de la animación de ataque)
        // Ajusta este valor según tus clips de animación
        yield return new WaitForSeconds(1.0f);

        // =====================================
        // 2) Cálculo de efectividad y daño
        // =====================================
        float efectividad = 1f;
        string attackElement = attack.elemento;

        // Si el ataque tiene un elemento (distinto de "ninguno") y tenemos datos de elementos
        if (attackElement != "ninguno" && elementosData != null)
        {
            // Tomamos el primer elemento del defensor (suponiendo que tiene al menos uno)
            string defenderElement = (defensor.elemento != null && defensor.elemento.Count > 0) ? defensor.elemento[0] : "";
            efectividad = GetEffectiveness(attackElement, defenderElement);
        }

        // Determinar el bonus (B): si el elemento del atacante coincide con el elemento del ataque
        float bonus = 1f;
        string attackerElement = (atacante.elemento != null && atacante.elemento.Count > 0) ? atacante.elemento[0] : "";
        if (attackElement != "ninguno" && attackerElement == attackElement)
        {
            bonus = 1.3f;
        }

        // Según el tipo de ataque, usamos la estadística adecuada.
        // Asumimos que attack.tipo es "físico" o "mágico".
        int estadisticaAtaque = (attack.tipo == "físico") ? atacante.ataque : atacante.magia;
        int estadisticaDefensa = (attack.tipo == "físico") ? defensor.defensa : defensor.resistencia;

        // Calcula el daño efectivo usando la fórmula: (((P + A) * E) * B) – D
        float damageCalculated = (((attack.poder + estadisticaAtaque) * efectividad) * bonus) - estadisticaDefensa;
        // Se asegura que se cause al menos 1 punto de daño
        int finalDamage = Mathf.Max(Mathf.RoundToInt(damageCalculated), 1);

        string message = atacante.nombre + " usa " + attack.nombre + " en " + defensor.nombre + " causando " + finalDamage + " de daño.";
        Debug.Log(message);
        yield return dialogManager.ShowDialog(message);

        // Mostrar mensaje de efectividad si aplica
        if (efectividad == 2f)
        {
            yield return dialogManager.ShowDialog("Es super efectivo.");
        }
        else if (efectividad == 0.5f)
        {
            yield return dialogManager.ShowDialog("Es poco efectivo.");
        }

        // ================================
        // 3) Animación de daño del defensor
        // ================================
        if (monsterSummon != null)
        {
            monsterSummon.PlayDamagedAnimation(defensor);
        }

        // Esperamos un poquito, simulando la animación de "daño"
        yield return new WaitForSeconds(0.5f);

        // Aplicamos daño
        defensor.RecibirDaño(finalDamage);


        // ================================
        // 4) Apagar animaciones de ataque/daño
        // ================================
        if (monsterSummon != null)
        {
            monsterSummon.StopAttackAnimation(atacante);
            monsterSummon.StopDamagedAnimation(defensor);
        }

        // ====================================
        // 5) Si el defensor se quedó sin vida
        // ====================================
        if (defensor.IsDefeated() && monsterSummon != null)
        {
            monsterSummon.PlayDefeatedAnimation(defensor);
            // Esperamos la animación de "derrotado"
            yield return new WaitForSeconds(1.0f);
        }

        yield break;
    }

    // Método auxiliar que determina la efectividad según la relación entre el elemento del ataque y el del defensor.
    private static float GetEffectiveness(string attackElement, string defenderElement)
    {
        float result = 1f;
        if (elementosData != null)
        {
            if (elementosData.IsEffective(attackElement, defenderElement))
            {
                result = 2f;
            }
            else if (elementosData.IsResistant(attackElement, defenderElement))
            {
                result = 0.5f;
            }
        }
        return result;
    }
}