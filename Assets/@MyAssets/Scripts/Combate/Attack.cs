using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Attack
{
    public string id;
    public string nombre;
    public int poder;
    public string tipo; // "físico" o "especial"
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
    public static MonsterSummon monsterSummon;


    public static IEnumerator ExecuteAttack(Monster atacante, Monster defensor, Attack attack, DialogManager dialogManager)
    {
        //Animación de ataque
        if (monsterSummon != null)
        {
            Debug.Log($"[AttackExecutor] PlayAttackAnimation({atacante.nombre})");
            monsterSummon.PlayAttackAnimation(atacante);
        }
        yield return new WaitForSeconds(1.0f);

        //Cálculo de efectividad y daño
        float efectividad = 1f;
        string attackElement = attack.elemento;

        // Ataque elemental
        if (attackElement != "ninguno" && elementosData != null)
        {
            // Tomamos el elemento del defensor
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

        // Según el tipo de ataque, usamos la estadística adecuada
        int estadisticaAtaque = (attack.tipo == "físico") ? atacante.ataque : atacante.magia;
        int estadisticaDefensa = (attack.tipo == "físico") ? defensor.defensa : defensor.resistencia;

        //Fórmula de daño: (((P + A) * E) * B) – D
        float damageCalculated = (((attack.poder + estadisticaAtaque) * efectividad) * bonus) - estadisticaDefensa;
        //Aseguramos que se cause al menos 1 punto de daño
        int finalDamage = Mathf.Max(Mathf.RoundToInt(damageCalculated), 1);

        string message = atacante.nombre + " usa " + attack.nombre + " en " + defensor.nombre + " causando " + finalDamage + " de daño.";
        Debug.Log(message);
        yield return dialogManager.ShowDialog(message);

        //Mensaje de efectividad
        if (efectividad == 2f)
        {
            yield return dialogManager.ShowDialog("¡Es super efectivo!");
        }
        else if (efectividad == 0.5f)
        {
            yield return dialogManager.ShowDialog("Es poco efectivo...");
        }

        //Animación de dañado
        if (monsterSummon != null)
        {
            Debug.Log($"[AttackExecutor] PlayDamagedAnimation({defensor.nombre})");
            monsterSummon.PlayDamagedAnimation(defensor);
        }
        yield return new WaitForSeconds(1.0f);

        defensor.RecibirDaño(finalDamage);

        //Detener animaciones de ataque y daño
        if (monsterSummon != null)
        {
            Debug.Log($"[AttackExecutor] StopAttackAnimation({atacante.nombre})");
            monsterSummon.StopAttackAnimation(atacante);
            Debug.Log($"[AttackExecutor] StopDamagedAnimation({defensor.nombre})");
            monsterSummon.StopDamagedAnimation(defensor);
        }

        //Animación de derrota
        if (defensor.IsDefeated() && monsterSummon != null)
        {
            Debug.Log($"[AttackExecutor] PlayDefeatedAnimation({defensor.nombre})");
            monsterSummon.PlayDefeatedAnimation(defensor);
            yield return new WaitForSeconds(1.0f);
        }

        yield break;
    }

    //Determinar la efectividad según la relación entre el elemento del ataque y el del defensor.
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