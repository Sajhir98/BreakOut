using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Bloque : MonoBehaviour
{
    public int resistencia = 1;

    void Update()
    {
        if (resistencia <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public virtual void RebotarBola()
    {

    }
}


