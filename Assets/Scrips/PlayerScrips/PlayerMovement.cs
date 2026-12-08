

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public static event System.Action<Vector3> OnPlayerMoved;

    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private float distancia = 1f;
    [SerializeField] private float duracion = 0.15f;
    [SerializeField] private float salto = 0.3f;
    [SerializeField] private LayerMask obstaculos;

    [SerializeField] public int puntos = 0;

    [Header("Agacharse")]
    [SerializeField] private BoxCollider colliderJugador;
    [SerializeField] private float alturaAgachado = 1f;
    [SerializeField] private Transform modeloSoldado;
    [SerializeField] private float escalaAgachado = 0.5f;

    private Vector3 escalaOriginal;
    private Vector3 sizeOriginal;
    private Vector3 centerOriginal;

    private bool agachado;
    private List<Vector2Int> pos = new List<Vector2Int>();

    private bool moviendose;

    private void Awake()
    {
        if (colliderJugador == null) colliderJugador = GetComponent<BoxCollider>();

        sizeOriginal = colliderJugador.size;
        centerOriginal = colliderJugador.center;

        if (modeloSoldado != null) escalaOriginal = modeloSoldado.localScale;
    }

    private void OnEnable()
    {
        inputReader.MovePressed += MoverJugador;
        inputReader.CrouchChanged += CambiarAgachado;
    }

    private void OnDisable()
    {
        inputReader.MovePressed -= MoverJugador;
        inputReader.CrouchChanged -= CambiarAgachado;
    }

    private void CambiarAgachado(bool agachar)
    {
        agachado = agachar;

        if (agachado)
        {
            float diferencia = sizeOriginal.y - alturaAgachado;

            colliderJugador.size = new Vector3(sizeOriginal.x, alturaAgachado, sizeOriginal.z);

            colliderJugador.center = new Vector3(centerOriginal.x, centerOriginal.y - diferencia / 2f, centerOriginal.z);

            if (modeloSoldado != null)
            {
                modeloSoldado.localScale = new Vector3(escalaOriginal.x, escalaOriginal.y * escalaAgachado, escalaOriginal.z);
            }
        }
        else
        {
            colliderJugador.size = sizeOriginal;
            colliderJugador.center = centerOriginal;

            if (modeloSoldado != null) modeloSoldado.localScale = escalaOriginal;
        }
    }

    private void MoverJugador(Vector2 input)
    {
        if (moviendose || input == Vector2.zero) return;

        Vector3 direccion;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            direccion = new Vector3(Mathf.Sign(input.x), 0, 0);
        }
        else
        {
            direccion = new Vector3(0, 0, Mathf.Sign(input.y));
        }

        if (Physics.Raycast(transform.position, direccion, distancia, obstaculos)) return;

        StartCoroutine(Mover(direccion));
    }

    private IEnumerator Mover(Vector3 direccion)
    {
        moviendose = true;
        //SoundManager.PlaySound(SoundType.pisadas);
        Vector3 inicio = transform.position;
        Vector3 final = inicio + direccion * distancia;

        transform.rotation = Quaternion.LookRotation(direccion);

        float tiempo = 0;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;

            float porcentaje = Mathf.Clamp01(tiempo / duracion);

            Vector3 posicion = Vector3.Lerp(inicio, final, porcentaje);

            if (!agachado)
            {
                posicion.y += Mathf.Sin(porcentaje * Mathf.PI) * salto;
            }

            transform.position = posicion;

            yield return null;
        }

        transform.position = final;

        WaterKillZone agua = BuscarAgua();

        if (agua != null)
        {
            // Dar tiempo a detectar el tronco
            yield return new WaitForFixedUpdate();

            PlayerDeath death = GetComponent<PlayerDeath>();
            float tiempoAgua = 0f;

            while (!EstaSobreTronco() &&
                   tiempoAgua < agua.GraceTime &&
                   !death.IsDead)
            {
                tiempoAgua += Time.deltaTime;
                yield return null;
            }

            if (!EstaSobreTronco() && !death.IsDead)
            {
                death.Die();
            }

            if (death.IsDead) yield break;
        }

        moviendose = false;
    }

    private bool EstaSobreTronco()
    {
        return transform.parent != null && transform.parent.GetComponent<LogPlatform>() != null;

    }


    private WaterKillZone BuscarAgua()
    {
        Collider[] colliders = Physics.OverlapBox(transform.position, new Vector3(0.02f, 3f, 0.02f), Quaternion.identity, ~0, QueryTriggerInteraction.Collide);



        foreach (Collider col in colliders)
        {
            WaterKillZone agua = col.GetComponent<WaterKillZone>();

            if (agua != null) return agua;
        }

        return null;
    }
}
