using UnityEngine;

public class PuntoAparicion : MonoBehaviour
{
    [Header("Debe coincidir con 'idDestinoEnOtraEscena' de la escalera")]
    public string idEstePunto;

    private void Start()
    {
        if (GameManager.instancia != null && GameManager.instancia.idPuntoAparicion == idEstePunto)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = transform.position;
            }
        }
    }
}
