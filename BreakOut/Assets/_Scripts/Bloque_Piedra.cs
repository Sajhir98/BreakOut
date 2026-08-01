using UnityEngine;

public class Bloque_Piedra : Bloque
{
    void Start()
    {
        switch (opciones.NivelDificultad)
        {
            case Opciones.dificultad.facil:
                resistencia = 4;
                break;

            case Opciones.dificultad.normal:
                resistencia = 5;
                break;

            case Opciones.dificultad.dificil:
                resistencia = 6;
                break;
        }
    }

    public override void RebotarBola(Collision collision)
      
    {
        base.RebotarBola(collision);
        //este bloque realentizará la bola 
    }

}
 

 