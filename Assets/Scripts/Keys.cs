using UnityEngine;

public class ItemRecogible : MonoBehaviour
{
    public string nombreDelObjeto = "Llave_Cuarto1";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventario = other.GetComponent<PlayerInventory>();
            if (inventario != null)
            {
                inventario.AgregarObjeto(nombreDelObjeto);
                Destroy(gameObject);
            }
        }
    }
}
