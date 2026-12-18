using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraSeguimiento : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    [SerializeField, Min(0.1f)] private float distanciaOrbita = 3.2f;
    [SerializeField] private float alturaMira = 1.5f;
    [SerializeField] private float sensibilidad = 0.2f;
    [SerializeField, Min(0.01f)] private float suavizado = 0.12f;

    private float giroHorizontal;
    private float inclinacion = 12f;
    private Vector3 puntoSeguimiento;
    private Vector3 velocidadSeguimiento;
    private bool cursorCapturado;
    public bool SiguiendoCaida { get; set; }
    
    private void Start()
    {
        if (objetivo != null)
        {
            puntoSeguimiento = objetivo.position + Vector3.up * alturaMira;
        }
    }

    private void LateUpdate()
    {
        if (objetivo == null)
            return;

        var mouse = Mouse.current;

        if (mouse != null && mouse.rightButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            cursorCapturado = true;
        }

        if (cursorCapturado)
        {
            if (mouse == null || !mouse.rightButton.isPressed ||
                Cursor.lockState != CursorLockMode.Locked)
            {
                LiberarCursor();
            }
            else
            {
                Vector2 movimiento = mouse.delta.ReadValue();
                giroHorizontal += movimiento.x * sensibilidad;
                inclinacion = Mathf.Clamp(
                    inclinacion - movimiento.y * sensibilidad, -10f, 65f);
            }
        }

        Vector3 puntoMira = objetivo.position + Vector3.up * alturaMira;

        if (SiguiendoCaida)
        {
            puntoSeguimiento = puntoMira;
            velocidadSeguimiento = Vector3.zero;
        }
        else
        {
            puntoSeguimiento = Vector3.SmoothDamp(
                puntoSeguimiento, puntoMira, ref velocidadSeguimiento, suavizado);
        }

        Quaternion rotacion = Quaternion.Euler(inclinacion, giroHorizontal, 0f);
        Vector3 posicion = puntoSeguimiento - rotacion * Vector3.forward * distanciaOrbita;
        transform.SetPositionAndRotation(posicion, rotacion);
    }

    private void OnDisable()
    {
        LiberarCursor();
    }

    private void LiberarCursor()
    {
        if (!cursorCapturado)
            return;

        Cursor.lockState = CursorLockMode.None;
        cursorCapturado = false;
    }

    public void CentrarEnObjetivo()
    {
        SiguiendoCaida = false;
        
        if (objetivo == null)
            return;

        puntoSeguimiento = objetivo.position + Vector3.up * alturaMira;
        velocidadSeguimiento = Vector3.zero;
        giroHorizontal = objetivo.eulerAngles.y;
        inclinacion = 12f;
    }
}