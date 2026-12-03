using UnityEngine;

public class ObjetoFlashback : MonoBehaviour
{
    [Header("Arrastra aquí la Image correspondiente del Canvas")]
    public GameObject imagenFlashback;

    [Header("Solo se usa si es una IMAGEN FIJA (sin animación)")]
    public float duracionImagenFija = 3.0f;

    [Header("Segundos extra después de terminar la animación (opcional)")]
    public float pausaAlTerminarAnimacion = 0.0f;

    private bool flashbackActivo = false;
    private float contadorTiempo = 0f;
    private float duracionCalculada = 0f;

    void OnMouseDown()
    {
        if (!flashbackActivo)
        {
            imagenFlashback.SetActive(true);
            flashbackActivo = true;
            contadorTiempo = 0f;
            Time.timeScale = 0f;

            // Revisa si la Image tiene un Animator para medir su duración exacta
            Animator anim = imagenFlashback.GetComponent<Animator>();
            if (anim != null && anim.runtimeAnimatorController != null && anim.runtimeAnimatorController.animationClips.Length > 0)
            {
                // Toma la duración exacta del clip de animación + la pequeña pausa final
                duracionCalculada = anim.runtimeAnimatorController.animationClips[0].length + pausaAlTerminarAnimacion;
            }
            else
            {
                // Si no tiene animación (es imagen fija), usa el tiempo manual
                duracionCalculada = duracionImagenFija;
            }
        }
    }

    void Update()
    {
        if (flashbackActivo)
        {
            contadorTiempo += Time.unscaledDeltaTime;

            if (contadorTiempo >= duracionCalculada)
            {
                imagenFlashback.SetActive(false);
                flashbackActivo = false;
                Time.timeScale = 1f;
            }
        }
    }
}

