using UnityEngine;

public class Bloque_Esmeralda : Bloque
{
    void Start()
    {
        resistencia = 8;
    }
    public override void RebotarBola()
    {
        base.RebotarBola();
        //este bloque hará que la bola aumente su velocidad progresivamente
    }
}
