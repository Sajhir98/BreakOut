using UnityEngine;

public class Bloque_Piedra : Bloque
{
    void Start()
    {
        resistencia = 5;
    }

    public override void RebotarBola()
    {
        base.RebotarBola();
        //este bloque realentizará la bola 
    }

}
 

 