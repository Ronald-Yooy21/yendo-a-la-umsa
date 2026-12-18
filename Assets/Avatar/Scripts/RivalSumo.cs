using UnityEngine;

[RequireComponent(typeof(Animator), typeof(CharacterController), typeof(ImpactosSumo))]
public class RivalSumo : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private Transform puntoInicio;
    [SerializeField] private LayerMask sueloRing;
    [SerializeField, Min(0f)] private float velocidad = 1.9f;
    [SerializeField, Min(0.1f)] private float distanciaAtaque = 1.15f;
    [SerializeField, Min(0.1f)] private float intervaloAtaque = 1.25f;

    private const float Gravedad = -18f;

    private CharacterController controlador;
    private Animator animator;
    private ImpactosSumo impactos;
    private float velocidadVertical;
    private float proximoAtaque;

    public bool EnCurso { get; private set; }

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        impactos = GetComponent<ImpactosSumo>();
    }

    public void Preparar()
    {
        if (puntoInicio == null || jugador == null)
            return;

        gameObject.SetActive(true);
        controlador.enabled = false;
        transform.SetPositionAndRotation(puntoInicio.position, puntoInicio.rotation);
        controlador.enabled = true;

        velocidadVertical = 0f;
        proximoAtaque = Time.time + intervaloAtaque;
        impactos.LimpiarEmpuje();
        animator.Rebind();
        animator.Update(0f);
        EnCurso = true;
    }

    public void Pausar()
    {
        EnCurso = false;
    }

    public void Ocultar()
    {
        Pausar();
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!EnCurso)
            return;

        float delta = Time.deltaTime;
        bool enSuelo = controlador.isGrounded;
        if (enSuelo && velocidadVertical < 0f)
            velocidadVertical = -2f;

        Vector3 movimiento = Vector3.zero;
        bool atacando = animator.GetCurrentAnimatorStateInfo(0).IsTag("Ataque");

        if (enSuelo && !atacando && !impactos.EstaSiendoEmpujado)
            movimiento = Actuar();

        animator.SetBool("Caminando", movimiento.sqrMagnitude > 0f);

        velocidadVertical += Gravedad * delta;
        movimiento.y = velocidadVertical;
        controlador.Move(movimiento * delta + impactos.ConsumirDesplazamiento(delta));
    }

    private Vector3 Actuar()
    {
        Vector3 haciaJugador = jugador.position - transform.position;
        if (Mathf.Abs(haciaJugador.y) > 1f)
            return Vector3.zero;

        haciaJugador.y = 0f;
        float distancia = haciaJugador.magnitude;
        if (distancia < 0.001f)
            return Vector3.zero;

        Vector3 direccion = haciaJugador / distancia;
        transform.rotation = Quaternion.LookRotation(direccion);

        if (distancia <= distanciaAtaque)
        {
            if (Time.time >= proximoAtaque)
            {
                animator.SetTrigger("GolpearDerecho");
                proximoAtaque = Time.time + intervaloAtaque;
            }

            return Vector3.zero;
        }

        Bounds capsula = controlador.bounds;
        Vector3 origen = new Vector3(capsula.center.x, capsula.min.y + 0.4f, capsula.center.z);
        float distanciaSondeo = Mathf.Max(capsula.extents.x, capsula.extents.z) + 0.12f;
        origen += direccion * distanciaSondeo;

        bool hayPiso = Physics.Raycast(
            origen, Vector3.down, 0.75f, sueloRing, QueryTriggerInteraction.Ignore);

        return hayPiso ? direccion * velocidad : Vector3.zero;
    }
}
