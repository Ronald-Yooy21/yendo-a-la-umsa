using UnityEngine;
using UnityEngine.UI;

public class VidaPelota : MonoBehaviour
{
    [SerializeField] private Slider barra;

    private const int VidaMaxima = 5;
    private int vidaActual;

    private void Awake()
    {
        vidaActual = VidaMaxima;

        if (barra != null)
        {
            barra.minValue = 0;
            barra.maxValue = VidaMaxima;
            barra.value = vidaActual;
        }
    }

    public void RecibirGolpe()
    {
        if (vidaActual <= 0)
            return;

        vidaActual--;

        if (barra != null)
            barra.value = vidaActual;

        if (vidaActual == 0)
            Destroy(gameObject);
    }
}