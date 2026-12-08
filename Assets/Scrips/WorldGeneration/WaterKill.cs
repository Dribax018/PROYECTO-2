
using UnityEngine;

public class WaterKillZone : MonoBehaviour
{
    [SerializeField] private float graceTime = 0.3f;
    public float GraceTime => graceTime;

    private float timeInWater;
    private BoxCollider zonaAgua;

    private void Awake()
    {
        zonaAgua = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        timeInWater = 0f;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerDeath death = other.GetComponentInParent<PlayerDeath>();

        if (death == null || death.IsDead) return;

        // Comprobar si está realmente en la fila de agua
        Vector3 posicion = transform.InverseTransformPoint(death.transform.position);

        float distanciaZ = Mathf.Abs(posicion.z - zonaAgua.center.z);

        if (distanciaZ >= zonaAgua.size.z / 2f)
        {
            timeInWater = 0f;
            return;
        }

        // Si está encima de un tronco, está a salvo
        Transform parent = death.transform.parent;

        if (parent != null && parent.GetComponent<LogPlatform>() != null)
        {
            timeInWater = 0f;
            return;
        }

        timeInWater += Time.deltaTime;

        if (timeInWater >= graceTime)
        {
            SoundManager.PlaySound(SoundType.agua);
            death.Die();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            timeInWater = 0f;
    }

    private void OnDisable()
    {
        timeInWater = 0f;
    }
}

