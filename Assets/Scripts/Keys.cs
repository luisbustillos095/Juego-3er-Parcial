using System.Collections;
using UnityEngine;
using TMPro;

public class ItemRecogible : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    public string nombreDelObjeto = "Llave_Cuarto1";

    [Header("Estilo Novela Gráfica")]
    public GameObject cajaDialogoUI;     // Arrastra aquí 'CajaDialogo'
    public TMP_Text textoDialogoUI;      // Arrastra aquí 'TextoDialogo'
    [TextArea(2, 4)]
    public string mensajeAlRecoger = "Has recogido la Llave del Cuarto 1.";
    public float velocidadEscritura = 0.03f;
    public float tiempoVisibleAlTerminar = 6.0f;

    private bool yaRecogido = false;

    private void Start()
    {
        // Si ya la recogiste antes y vuelves a entrar a este piso, desaparece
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

        // Oculta visualmente la llave y desactiva su colisión
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null) sprite.enabled = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Muestra el texto de novela gráfica y desactiva el objeto al terminar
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
