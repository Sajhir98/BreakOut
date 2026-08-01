using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[CreateAssetMenu(fileName = "opciones", menuName = "Herramientas/opciones", order = 1)]
public class Opciones : PuntajePersistente

{

    public float velocidadBola = 30;
    public dificultad NivelDificultad = dificultad.facil;
    
    public enum dificultad
    {
        facil,
        normal,
        dificil
    }

    public void cambiarVelocidad(float nuevaVelocidad)
    {
        velocidadBola = nuevaVelocidad;
    }

    public void CambiarDificultad(int nuevaDificultad)
    {
        NivelDificultad = (dificultad)nuevaDificultad;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
