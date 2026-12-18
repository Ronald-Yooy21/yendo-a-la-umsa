using UnityEngine;

public class ImpactosSumo : MonoBehaviour
{
    [SerializeField] private RivalSumo duelo;
    [SerializeField] private ImpactosSumo oponente;
    [SerializeField, Min(0.1f)] private float alcance = 1.4f;
    [SerializeField, Min(0f)] private float empujePuno = 6f;
    [SerializeField, Min(0f)] private float empujePatada = 8f;
    [SerializeField, Min(0.1f)] private float frenado = 18f;

    private Vector3 velocidadEmpuje;

    public bool EstaSiendoEmpujado => velocidadEmpuje.sqrMagnitude > 0.01f;

    // Unity llama a estos métodos desde los eventos de los clips existentes.
    public void ImpactoIzquierdo() => AplicarGolpe(empujePuno);
    public void ImpactoDerecho() => AplicarGolpe(empujePuno);
    public void ImpactoPatada() => AplicarGolpe(empujePatada);

    private void AplicarGolpe(float fuerza)
    {
        if (duelo == null || !duelo.EnCurso || oponente == null ||
            oponente == this || !oponente.isActiveAndEnabled)
            return;

        Vector3 haciaOponente = oponente.transform.position - transform.position;
        if (Mathf.Abs(haciaOponente.y) > 1f)
            return;

        haciaOponente.y = 0f;
        float distanciaCuadrada = haciaOponente.sqrMagnitude;
        if (distanciaCuadrada < 0.0001f || distanciaCuadrada > alcance * alcance)
            return;

        Vector3 direccion = haciaOponente.normalized;
        if (Vector3.Dot(transform.forward, direccion) < 0.35f)
            return;

        oponente.velocidadEmpuje = direccion * fuerza;
    }

    public Vector3 ConsumirDesplazamiento(float deltaTime)
    {
        Vector3 velocidadAnterior = velocidadEmpuje;
        velocidadEmpuje = Vector3.MoveTowards(
            velocidadEmpuje, Vector3.zero, frenado * deltaTime);
        return (velocidadAnterior + velocidadEmpuje) * (0.5f * deltaTime);
    }

    public void LimpiarEmpuje()
    {
        velocidadEmpuje = Vector3.zero;
    }
}
