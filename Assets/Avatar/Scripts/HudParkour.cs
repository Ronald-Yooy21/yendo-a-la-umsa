using System;
using TMPro;
using UnityEngine;

public class HudParkour : MonoBehaviour
{
    [SerializeField] private TMP_Text textoCronometro;
    [SerializeField] private GameObject guiaControles;

    private bool contando;
    private double inicio;
    private int ultimoCentisegundo = -1;

    public void IniciarCronometro()
    {
        inicio = Time.unscaledTimeAsDouble;
        contando = true;
        ultimoCentisegundo = -1;
        MostrarTiempo(0, false);

        if (guiaControles != null)
            guiaControles.SetActive(true);
    }

    public void MostrarTiempoFinal()
    {
        if (!contando)
            return;

        contando = false;
        MostrarTiempo(Time.unscaledTimeAsDouble - inicio, true);

        if (guiaControles != null)
            guiaControles.SetActive(false);
    }

    private void Update()
    {
        if (contando)
            MostrarTiempo(Time.unscaledTimeAsDouble - inicio, false);
    }

    private void OnDisable()
    {
        // El HUD se oculta al volver al menú. La siguiente partida comienza desde cero.
        contando = false;
    }

    private void MostrarTiempo(double segundos, bool esFinal)
    {
        if (textoCronometro == null)
            return;

        int centisegundos = (int)Math.Floor(segundos * 100d);
        if (!esFinal && centisegundos == ultimoCentisegundo)
            return;

        ultimoCentisegundo = centisegundos;
        int minutos = centisegundos / 6000;
        int restoSegundos = centisegundos / 100 % 60;
        int fraccion = centisegundos % 100;

        string tiempo = $"{minutos:00}:{restoSegundos:00}.{fraccion:00}";
        textoCronometro.text = esFinal ? $"Tiempo final  {tiempo}" : tiempo;
    }
}
