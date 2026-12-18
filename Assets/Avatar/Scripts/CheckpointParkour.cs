using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class CheckpointParkour : MonoBehaviour
{
    [SerializeField] private PartidaParkour partida;
    [SerializeField, Range(2, 3)] private int nivel = 2;
    [SerializeField] private Transform puntoRespawn;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;

        Rigidbody cuerpo = GetComponent<Rigidbody>();
        cuerpo.isKinematic = true;
        cuerpo.useGravity = false;
    }

    private void OnTriggerEnter(Collider otro)
    {
        ControlAnim jugador = otro.GetComponentInParent<ControlAnim>();
        if (jugador != null && partida != null)
        {
            partida.ActivarCheckpoint(nivel, puntoRespawn, jugador);
        }
    }
}