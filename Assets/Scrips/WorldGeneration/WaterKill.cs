using UnityEngine;

/// <summary>
/// Va en un objeto con un Collider (Is Trigger) que cubre el agua del carril.
/// Si el jugador está dentro y no va encima de un tronco (LogPlatform),
/// al pasar el tiempo de gracia llama a PlayerDeath.Die().
/// </summary>
public class WaterKillZone : MonoBehaviour
{
    [Tooltip("Segundos que puede estar en el agua antes de ahogarse. Da tiempo a que el tronco lo enganche al aterrizar")]
    [SerializeField] private float graceTime = 0.1f;

    private float timeInWater;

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

        // Si va encima de un tronco, está a salvo
        Transform parent = death.transform.parent;
        if (parent != null && parent.GetComponent<LogPlatform>() != null)
        {
            timeInWater = 0f;
            return;
        }

        timeInWater += Time.deltaTime;
        if (timeInWater >= graceTime) death.Die();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) timeInWater = 0f;
    }

    private void OnDisable()
    {
        timeInWater = 0f;
    }
}
