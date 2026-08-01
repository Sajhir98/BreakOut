using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Bloque_Madera : Bloque
{
    void Start()
    {
        switch (opciones.NivelDificultad)
        {
            case Opciones.dificultad.facil:
                resistencia = 2;
                break;

            case Opciones.dificultad.normal:
                resistencia = 3;
                break;

            case Opciones.dificultad.dificil:
                resistencia = 4;
                break;
        }
    }
    public override void RebotarBola(Collision collision)
    {
        base.RebotarBola(collision);
    }
}
