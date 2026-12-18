using System.Collections;
using UnityEngine;

public class IntroParkour : MonoBehaviour
{
    [SerializeField] private Transform tomaUMSA;
    [SerializeField] private Transform tomaInicio;
    [SerializeField] private GameObject textoMision;
    [SerializeField, Range(7f, 10f)] private float duracion = 8f;

    private bool enCurso;
    private float volumenAnterior;

    public IEnumerator Reproducir(Transform camara)
    {
        if (camara == null || tomaUMSA == null || tomaInicio == null)
        {
            Debug.LogWarning("Asigna la cámara y las dos tomas de la intro.", this);
            yield break;
        }

        enCurso = true;
        volumenAnterior = AudioListener.volume;
        AudioListener.volume = 0f;

        if (textoMision != null)
            textoMision.SetActive(true);

        for (float tiempo = 0f; enCurso && tiempo < duracion;
             tiempo += Time.unscaledDeltaTime)
        {
            // Suaviza el arranque y la llegada de la cámara.
            float avance = Mathf.SmoothStep(0f, 1f, tiempo / duracion);
            Vector3 posicion = Vector3.Lerp(tomaUMSA.position, tomaInicio.position, avance);
            Quaternion giro = Quaternion.Slerp(tomaUMSA.rotation, tomaInicio.rotation, avance);
            camara.SetPositionAndRotation(posicion, giro);
            yield return null;
        }

        if (!enCurso)
            yield break;

        camara.SetPositionAndRotation(tomaInicio.position, tomaInicio.rotation);
        Terminar();
    }

    private void OnDisable()
    {
        Terminar();
    }

    private void Terminar()
    {
        if (!enCurso)
            return;

        AudioListener.volume = volumenAnterior;
        if (textoMision != null)
            textoMision.SetActive(false);

        enCurso = false;
    }
}
