using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    [Header("Configuración de Transición")]
    public string nombreEscenaDestino;
    public string idDestinoEnOtraEscena;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instancia != null)
            {
                GameManager.instancia.idPuntoAparicion = idDestinoEnOtraEscena;
            }
            SceneManager.LoadScene(nombreEscenaDestino);
        }
    }
}
