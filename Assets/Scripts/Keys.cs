using System.Collections;
using UnityEngine;
using TMPro;

public class ItemRecogible : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    public string nombreDelObjeto = "Llave_Cuarto1";

    [Header("Panel de dialogo")]
    public GameObject cajaDialogoUI;
    public TMP_Text textoDialogoUI;
    [TextArea(2, 4)]
    public string mensajeAlRecoger = "Has recogido la Llave del Cuarto 1.";
    public float velocidadEscritura = 0.03f;
    public float tiempoVisibleAlTerminar = 6.0f;

    private bool yaRecogido = false;

    private void Start()
    {
        if (GameManager.instancia != null && GameManager.instancia.TieneObjeto(nombreDelObjeto))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (yaRecogido || !other.CompareTag("Player")) return;

        yaRecogido = true;

        if (GameManager.instancia != null)
        {
            GameManager.instancia.AgregarObjeto(nombreDelObjeto);
        }

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) sprite.enabled = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (cajaDialogoUI != null && textoDialogoUI != null)
        {
            StartCoroutine(MostrarDialogoYDesactivar());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    IEnumerator MostrarDialogoYDesactivar()
    {
        cajaDialogoUI.SetActive(true);
        textoDialogoUI.text = "";

        foreach (char letra in mensajeAlRecoger.ToCharArray())
        {
            textoDialogoUI.text += letra;
            yield return new WaitForSeconds(velocidadEscritura);
        }

        yield return new WaitForSeconds(tiempoVisibleAlTerminar);

        cajaDialogoUI.SetActive(false);
        gameObject.SetActive(false);
    }
}
