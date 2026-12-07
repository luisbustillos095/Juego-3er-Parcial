using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<string> objetos = new List<string>();

    public void AgregarObjeto(string nombreObjeto)
    {
        if (!objetos.Contains(nombreObjeto))
        {
            objetos.Add(nombreObjeto);
            Debug.Log("Recogiste: " + nombreObjeto);
        }
    }

    public bool TieneObjeto(string nombreObjeto)
    {
        return objetos.Contains(nombreObjeto);
    }
}
