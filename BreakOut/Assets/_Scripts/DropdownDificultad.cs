using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropdownDificultad : MonoBehaviour
{

    public Opciones opciones;
    private TMP_Dropdown dificultad;
    
   private void Start()
    {
        dificultad = GetComponent<TMP_Dropdown>();
        dificultad.value = (int)opciones.NivelDificultad;
        dificultad.onValueChanged.AddListener(delegate
        { 
            opciones.CambiarDificultad(dificultad.value);
        });
    }

    
}
