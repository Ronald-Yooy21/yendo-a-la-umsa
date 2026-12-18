using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator), typeof(CharacterController))]
public class ControlAnim : MonoBehaviour
{

    public bool EntradaBloqueada { get; set; }

    [SerializeField] private float velocidad = 1.5f;
    [SerializeField] private float velocidadCorrer = 3.5f;
    [SerializeField, Min(0.1f)] private float alturaSalto = 1f;
    [SerializeField] private Transform camara;
    
    private const float Gravedad = -18f;

    private Animator animator;
    private CharacterController controlador;
    private ImpactosSumo impactosSumo;
    private float velocidadVertical;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        controlador = GetComponent<CharacterController>();
        impactosSumo = GetComponent<ImpactosSumo>();
    }

    private void Update()
    {   
        
        var teclado = EntradaBloqueada ? null : Keyboard.current;
        var mouse = EntradaBloqueada ? null : Mouse.current;


        bool pulsoAtaque = (mouse != null && mouse.leftButton.wasPressedThisFrame)
            || (teclado != null && teclado.fKey.wasPressedThisFrame);

        ActualizarCombo(pulsoAtaque);

        if (!EntradaBloqueada)
            ActualizarCombo(pulsoAtaque);

        Vector3 direccion = Vector3.zero;


        bool enSuelo = controlador.isGrounded;

        if (enSuelo && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        if (teclado != null)
        {
         
            if (teclado.spaceKey.wasPressedThisFrame && enSuelo)
            {
                velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * Gravedad);
                animator.SetTrigger("Saltar");
            }
            

            if (teclado.wKey.isPressed) direccion += Vector3.forward;
            if (teclado.sKey.isPressed) direccion += Vector3.back;
            if (teclado.aKey.isPressed) direccion += Vector3.left;
            if (teclado.dKey.isPressed) direccion += Vector3.right;
        }

       
        if (camara != null)
        {
            Quaternion giroCamara = Quaternion.Euler(0f, camara.eulerAngles.y, 0f);
            direccion = giroCamara * direccion;
        }        

        bool caminando = direccion.sqrMagnitude > 0f;

        bool corriendo = caminando && teclado != null && teclado.eKey.isPressed;

        animator.SetBool("Caminando", caminando);
        animator.SetBool("Corriendo", corriendo);

       
        if (caminando)
        {
            direccion.Normalize();
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        velocidadVertical += Gravedad * Time.deltaTime;

        float velocidadActual = corriendo ? velocidadCorrer : velocidad;

        Vector3 movimiento = direccion * velocidadActual;
        movimiento.y = velocidadVertical;
        Vector3 desplazamiento = movimiento * Time.deltaTime;

        if (impactosSumo != null)
            desplazamiento += impactosSumo.ConsumirDesplazamiento(Time.deltaTime);

        controlador.Move(desplazamiento);

    }
    
    public void Reaparecer(Transform punto)
    {
        controlador.enabled = false;
        transform.SetPositionAndRotation(punto.position, punto.rotation);
        controlador.enabled = true;

        velocidadVertical = 0f;
        if (impactosSumo != null)
            impactosSumo.LimpiarEmpuje();
        siguienteAtaque = 0;
        ataquesPendientes = 0;

        animator.Rebind();
        animator.Update(0f);
        EntradaBloqueada = false;
    }
    

    private static readonly string[] AtaquesCombo =
    {
        "GolpearDerecho",
        "Patear",
        "Golpear"
    };

    private int siguienteAtaque;
    private int ataquesPendientes;

    private void ActualizarCombo(bool pulsoAtaque)
    {
   
        if (pulsoAtaque)
        {
            ataquesPendientes = Mathf.Min(ataquesPendientes + 1, 3);
        }

   
        if (animator.IsInTransition(0))
            return;

        var estado = animator.GetCurrentAnimatorStateInfo(0);

        if (estado.IsTag("Ataque"))
        {

            if (estado.normalizedTime < 0.9f)
                return;
        }
        else
        {
   
            siguienteAtaque = 0;
        }

        if (ataquesPendientes == 0)
            return;

        animator.SetTrigger(AtaquesCombo[siguienteAtaque]);
        siguienteAtaque = (siguienteAtaque + 1) % AtaquesCombo.Length;
        ataquesPendientes--;
    }    

    public void IniciarCaidaAlVacio()
    {
        EntradaBloqueada = true;
        ataquesPendientes = 0;

        animator.ResetTrigger("Saltar");
        animator.ResetTrigger("GolpearDerecho");
        animator.ResetTrigger("Golpear");
        animator.ResetTrigger("Patear");

        string estadoCaida = animator.GetLayerName(0) + ".CaidaVacio";
        animator.CrossFadeInFixedTime(estadoCaida, 0.08f, 0, 0f);
    }    

}