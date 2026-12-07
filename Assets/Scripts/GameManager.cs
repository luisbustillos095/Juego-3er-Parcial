using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Inventario Persistente")]
    public List<string> llavesGuardadas = new List<string>();

    [Header("Punto de aparición al cambiar de escena")]
    public string idPuntoAparicion = "";

    private void Awake()
    {
        // Si no existe otro GameManager, este sobrevive entre escenas
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AgregarObjeto(string nombreObjeto)
    {
        if (!llavesGuardadas.Contains(nombreObjeto))
        {
            llavesGuardadas.Add(nombreObjeto);
            Debug.Log("Guardado en inventario global: " + nombreObjeto);
        }
    }

    public bool TieneObjeto(string nombreObjeto)
    {
        return llavesGuardadas.Contains(nombreObjeto);
    }
}
