using UnityEngine;

public class Bloque_TNT : Bloque 
{
    void Start()
    {
        resistencia = 2;
    }

    public override void RebotarBola()
    {
        base.RebotarBola();
        //este bloque "explotará" y destruira 1 bloque por cada eje a su alrededor 
    }
}
