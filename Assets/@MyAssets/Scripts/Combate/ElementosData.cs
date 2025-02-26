using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Relationship
{
    public string key;
    public List<string> values;
}


[System.Serializable]
public class ElementosData
{
    public List<Relationship> efectividades;
    public List<Relationship> resistencias;

    public bool IsEffective(string attackElement, string defenderElement)
    {
        if (efectividades != null)
        {
            foreach (Relationship rel in efectividades)
            {
                if (rel.key == attackElement && rel.values != null && rel.values.Contains(defenderElement))
                    return true;
            }
        }
        return false;
    }

    public bool IsResistant(string attackElement, string defenderElement)
    {
        if (resistencias != null)
        {
            foreach (Relationship rel in resistencias)
            {
                if (rel.key == attackElement && rel.values != null && rel.values.Contains(defenderElement))
                    return true;
            }
        }
        return false;
    }
}