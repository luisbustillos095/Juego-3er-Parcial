using UnityEngine;

public class PuertaCerrada : MonoBehaviour
{
    [Header("Configuración de la Puerta")]
    public string objetoRequerido = "Llave_Cuarto1";
    public Collider2D colliderBloqueo;
    public bool destruirPuertaAlAbrir = false;

    private bool estaAbierta = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (estaAbierta || !other.CompareTag("Player")) return;

        PlayerInventory inventario = other.GetComponent<PlayerInventory>();

        if (inventario != null && inventario.TieneObjeto(objetoRequerido))
        {
            AbrirPuerta();
        }
        else
        {
            Debug.Log("Puerta cerrada. Necesitas: " + objetoRequerido);
        }
    }

    void AbrirPuerta()
    {
        estaAbierta = true;
        Debug.Log("¡Puerta abierta!");

        if (colliderBloqueo != null)
            colliderBloqueo.enabled = false;

        if (destruirPuertaAlAbrir)
            gameObject.SetActive(false);
    }
}
