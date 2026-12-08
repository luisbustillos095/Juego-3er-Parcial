using System.Collections;
using UnityEngine;
using TMPro;

public class PuertaCerrada : MonoBehaviour
{
    [Header("Configuración de la Puerta")]
    public string objetoRequerido = "Llave_Cuarto1";
    public Collider2D colliderBloqueo;
    public bool destruirPuertaAlAbrir = false;

    [Header("Estilo Novela Gráfica")]
    public GameObject cajaDialogoUI;
    public TMP_Text textoDialogoUI;
    [TextArea(2, 4)]
    public string mensajeCerrada = "Está cerrada con llave... Necesito encontrar la llave primero.";
    public float velocidadEscritura = 0.03f;
    public float tiempoVisibleAlTerminar = 6.0f;

    private bool estaAbierta = false;
    private Coroutine corrutinaDialogo;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (estaAbierta || !other.CompareTag("Player")) return;

        if (GameManager.instancia != null && GameManager.instancia.TieneObjeto(objetoRequerido))
        {
            AbrirPuerta();
        }
        else
        {
            MostrarDialogo(mensajeCerrada);
        }
    }

    void AbrirPuerta()
    {
        estaAbierta = true;

        if (cajaDialogoUI != null)
            cajaDialogoUI.SetActive(false);

        if (colliderBloqueo != null)
            colliderBloqueo.enabled = false;

        if (destruirPuertaAlAbrir)
            gameObject.SetActive(false);
    }

    void MostrarDialogo(string mensaje)
    {
        if (cajaDialogoUI == null || textoDialogoUI == null) return;

        if (corrutinaDialogo != null)
            StopCoroutine(corrutinaDialogo);

        corrutinaDialogo = StartCoroutine(EscribirNovelaGrafica(mensaje));
    }

    IEnumerator EscribirNovelaGrafica(string mensaje)
    {
        cajaDialogoUI.SetActive(true);
        textoDialogoUI.text = "";

        foreach (char letra in mensaje.ToCharArray())
        {
            textoDialogoUI.text += letra;
            yield return new WaitForSeconds(velocidadEscritura);
        }

        yield return new WaitForSeconds(tiempoVisibleAlTerminar);

        cajaDialogoUI.SetActive(false);
    }
}
