using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

public class AdministradorDePersistencia : MonoBehaviour
{
    public List <PuntajePersistente> ObjetosAGuardar;

    public void OnEnable()
    {
        for (int i = 0;i< ObjetosAGuardar.Count; i++)
        {
            var so = ObjetosAGuardar[i];
            so.Cargar();
        }
    }

    public void OnDisable()
    {
        for (int i = 0; i < ObjetosAGuardar.Count; i++)
        {
            var SO = ObjetosAGuardar[i];
            SO.Guardar();
        }
    }
}
