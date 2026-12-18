using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartidaParkour : MonoBehaviour
{
    [SerializeField] private ControlAnim jugador;
    [SerializeField] private CamaraSeguimiento camara;
    [SerializeField] private Transform checkpointInicial;
    [SerializeField] private Transform limiteCaida;

    [SerializeField] private GameObject menuInicio;
    [SerializeField] private GameObject avisoFin;
    [SerializeField] private GameObject hud;
    [SerializeField] private Image[] corazones = new Image[5];

    [SerializeField] private TMP_Text avisoNivel;
    [SerializeField] private RivalSumo rival;
    [SerializeField] private Transform puntoVictoria;

    [SerializeField] private AudioSource musicaFondo;
    [SerializeField] private AudioSource sonidoNivel3;

    [SerializeField] private IntroParkour intro;
    [SerializeField] private HudParkour hudParkour;

    private const int VidasMaximas = 5;
    private const float DuracionCaida = 2f;
    private const float DuracionAviso = 3f;
    private Coroutine secuenciaNivel3;

    private enum Estado
    {
        Menu,
        Jugando,
        Cayendo,
        Intro
    }

    private Estado estado;
    private int vidas;
    private int nivelActual;
    private Transform checkpointActual;
    private float ocultarAvisoEn;
    private bool dueloGanado;

    private void Start()
    {
        MostrarMenu(false);
    }
    

    public void IniciarPartida()
    {
        if (estado != Estado.Menu)
            return;

        estado = Estado.Intro;
        menuInicio.SetActive(false);
        StartCoroutine(ComenzarDespuesDeIntro());
    }

    private IEnumerator ComenzarDespuesDeIntro()
    {
        if (intro != null)
            yield return intro.Reproducir(camara.transform);

        vidas = VidasMaximas;
        dueloGanado = false;
        nivelActual = 1;
        checkpointActual = checkpointInicial;
        ActualizarCorazones();

        jugador.enabled = true;
        camara.enabled = true;
        VolverAlCheckpoint();

        hud.SetActive(true);
        estado = Estado.Jugando;
        if (hudParkour != null)
            hudParkour.IniciarCronometro();
        MostrarAviso($"Nivel {nivelActual}");

        if (musicaFondo != null)
            musicaFondo.Play();
    }

    public void ActivarCheckpoint(int nivel, Transform punto, ControlAnim quienEntro)
    {
        if (estado != Estado.Jugando || quienEntro != jugador ||
            nivel != nivelActual + 1 || punto == null)
            return;

        nivelActual = nivel;

        checkpointActual = punto;
        if (nivel == 3 && sonidoNivel3 != null && sonidoNivel3.clip != null)
            secuenciaNivel3 = StartCoroutine(ReproducirSonidoNivel3());
        PrepararRivalSiCorresponde();
        MostrarAviso($"Nivel {nivelActual}");
    }

    private void MostrarAviso(string mensaje)
    {
        if (avisoNivel == null)
            return;

        avisoNivel.text = mensaje;
        avisoNivel.gameObject.SetActive(true);
        ocultarAvisoEn = Time.unscaledTime + DuracionAviso;
    }

    private void LateUpdate()
    {
        if (avisoNivel != null && avisoNivel.gameObject.activeSelf &&
            Time.unscaledTime >= ocultarAvisoEn)
        {
            avisoNivel.gameObject.SetActive(false);
        }

        if (estado != Estado.Jugando)
            return;

        float alturaLimite = limiteCaida.position.y;

        if (jugador.transform.position.y < alturaLimite)
        {
            estado = Estado.Cayendo;

            jugador.IniciarCaidaAlVacio();
            camara.SiguiendoCaida = true;

            if (rival != null)
                rival.Pausar();

            StartCoroutine(ResolverCaida());
            return;
        }

        if (rival != null && rival.EnCurso && rival.transform.position.y < alturaLimite)
        {
            dueloGanado = true;
            if (hudParkour != null)
                hudParkour.MostrarTiempoFinal();
            DetenerAudio();
            rival.Ocultar();
            jugador.Reaparecer(puntoVictoria != null ? puntoVictoria : checkpointActual);
            camara.CentrarEnObjetivo();
            MostrarAviso("¡FIN! LLegaste a la UMSA");
        }
    }

    private IEnumerator ResolverCaida()
    {
        yield return new WaitForSeconds(DuracionCaida);

        vidas--;
        ActualizarCorazones();

        if (vidas == 0)
        {
            MostrarMenu(true);
            yield break;
        }

        VolverAlCheckpoint();
        PrepararRivalSiCorresponde();
        estado = Estado.Jugando;
    }

    private void PrepararRivalSiCorresponde()
    {
       
        if (nivelActual == 3 && !dueloGanado && rival != null)
            rival.Preparar();
    }

    private void VolverAlCheckpoint()
    {
        jugador.Reaparecer(checkpointActual);

        camara.CentrarEnObjetivo();
    }

    private void MostrarMenu(bool finDePartida)
    {
        estado = Estado.Menu;
        DetenerAudio();
        jugador.EntradaBloqueada = true;
        jugador.enabled = false;
        camara.enabled = false;
        hud.SetActive(false);

        if (rival != null)
            rival.Ocultar();

        if (avisoNivel != null)
            avisoNivel.gameObject.SetActive(false);

        if (avisoFin != null)
            avisoFin.SetActive(finDePartida);

        menuInicio.SetActive(true);
    }

    private void ActualizarCorazones()
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
            {
                corazones[i].color = i < vidas
                    ? new Color32(239, 66, 82, 255)
                    : new Color32(98, 101, 113, 255);
            }
        }
    }
    private IEnumerator ReproducirSonidoNivel3()
    {
        if (musicaFondo != null)
            musicaFondo.Pause();

        sonidoNivel3.Play();
        yield return null;

        while (sonidoNivel3.isPlaying)
            yield return null;

        if (musicaFondo != null)
            musicaFondo.UnPause();

        secuenciaNivel3 = null;
    }

    private void DetenerAudio()
    {
        if (secuenciaNivel3 != null)
        {
            StopCoroutine(secuenciaNivel3);
            secuenciaNivel3 = null;
        }

        if (sonidoNivel3 != null)
            sonidoNivel3.Stop();

        if (musicaFondo != null)
            musicaFondo.Stop();
    }
}
