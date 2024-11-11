using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatchMonster : MonoBehaviour
{
    public bool isCatchable;

    // Start is called before the first frame update
    void Start()
    {
        isCatchable = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(isCatchable==true)
        {
            //activar captura
        }
    }

    //llamar al símbolo, si es igual-->éxito

}
