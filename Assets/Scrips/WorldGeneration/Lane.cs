using System.Collections.Generic;
using UnityEngine;

public class Lane : MonoBehaviour
{
    [Header("Puntos de aparición (en los extremos, fuera de la vista y a la altura del suelo)")]
    [Tooltip("Rotación Y = 90: los vehículos que salen de aquí viajan hacia la derecha (+X)")]
    [SerializeField] private Transform leftPoint;
    [Tooltip("Rotación Y = -90: los vehículos que salen de aquí viajan hacia la izquierda (-X)")]
    [SerializeField] private Transform rightPoint;

    public int Row { get; private set; }

    private LaneConfig config;
    private float tileSize;
    private int columnsEachSide;
    private float intervalMultiplier = 1f;

    private Transform spawnPoint;
    private Transform exitPoint;
    private float speed;
    private float spawnTimer;
    private readonly List<LaneVehicle> activeVehicles = new List<LaneVehicle>();

    private Transform logSpawnPoint;
    private Transform logExitPoint;
    private readonly List<LaneLog> activeLogs = new List<LaneLog>();

    public void Init(LaneConfig config, int row, float tileSize, int columnsEachSide,
                     float speedMultiplier, float intervalMultiplier,
                     int safeColumn, int nextSafeColumn, bool hasTraffic)
    {
        this.config = config;
        this.Row = row;
        this.tileSize = tileSize;
        this.columnsEachSide = columnsEachSide;
        this.intervalMultiplier = intervalMultiplier;

        if (config == null)
        {
            Debug.LogError($"Lane fila {row}: el LaneConfig es null.", this);
            return;
        }

        switch (config.type)
        {
            case LaneType.Grass:
            case LaneType.Gravel:
                SpawnObstacles(safeColumn, nextSafeColumn);
                break;

            case LaneType.Road:
                if (hasTraffic) SetupTraffic(speedMultiplier);
                break;

            case LaneType.Water:
                SetupLogs(speedMultiplier);
                break;

            case LaneType.Shooter:
                SetupTraffic(speedMultiplier, false);
                SpawnShooterEnemy();
                break;

            default:
                Debug.LogWarning($"LaneType '{config.type}' no tiene lógica en Lane.Init", this);
                break;
        }
    }

    private void Update()
    {
        if (spawnPoint != null)
        {
            spawnTimer -= Time.deltaTime;

            if (spawnTimer <= 0f)
            {
                SpawnVehicleAt(spawnPoint.position);
                spawnTimer = NextInterval();
            }
        }

        UpdateLogs();
    }


    //private void SpawnObstacles(int safeColumn, int nextSafeColumn)
    //{

    //    List<int> columns = new List<int>();
    //    for (int c = -columnsEachSide; c <= columnsEachSide; c++)
    //    {
    //        if (c != safeColumn && c != nextSafeColumn) columns.Add(c);
    //    }

    //    int min = Mathf.Max(0, config.minObstacles);
    //    int max = Mathf.Max(min, config.maxObstacles);
    //    int count = Mathf.Min(Random.Range(min, max + 1), columns.Count);

    //    //if (count == 0)
    //    //{
    //    //    Debug.LogWarning(
    //    //        $"Fila {Row} ('{config.name}'): 0 obstáculos " +
    //    //        $"(min={min}, max={max}, columnasLibres={columns.Count}, columnsEachSide={columnsEachSide}).", this);
    //    //    return;
    //    //}

    //    for (int i = columns.Count - 1; i > 0; i--)
    //    {
    //        int j = Random.Range(0, i + 1);
    //        (columns[i], columns[j]) = (columns[j], columns[i]);
    //    }

    //    for (int i = 0; i < count; i++)
    //    {
    //        GameObject prefab = config.obstaclePrefabs[Random.Range(0, config.obstaclePrefabs.Length)];

    //        if (prefab == null)
    //        {
    //            Debug.LogWarning($"LaneConfig '{config.name}' tiene un obstaclePrefab vacío (None).", this);
    //            continue;
    //        }

    //        GameObject obstacle = Instantiate(prefab, transform);
    //        Vector3 local = obstacle.transform.localPosition;
    //        obstacle.transform.localPosition = new Vector3(columns[i] * tileSize, local.y, 0f);
    //    }
    //}
    private void SpawnObstacles(int safeColumn, int nextSafeColumn)
    {
        List<int> columns = new List<int>();
        for (int c = -columnsEachSide; c <= columnsEachSide; c++)
        {
            if (c != safeColumn && c != nextSafeColumn) columns.Add(c);
        }

        int min = Mathf.Max(0, config.minObstacles);
        int max = Mathf.Max(min, config.maxObstacles);
        int count = Mathf.Min(Random.Range(min, max + 1), columns.Count);

        if (count == 0) return;

        if (config.obstaclePrefabs == null || config.obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning(
                $"LaneConfig '{config.name}' pide {count} obstáculos pero Obstacle Prefabs está vacío.", config);
            return;
        }

        for (int i = columns.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (columns[i], columns[j]) = (columns[j], columns[i]);
        }

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = config.obstaclePrefabs[Random.Range(0, config.obstaclePrefabs.Length)];

            if (prefab == null)
            {
                Debug.LogWarning($"LaneConfig '{config.name}' tiene un obstaclePrefab vacío (None).", this);
                continue;
            }

            GameObject obstacle = Instantiate(prefab, transform);
            Vector3 local = obstacle.transform.localPosition;
            obstacle.transform.localPosition = new Vector3(columns[i] * tileSize, local.y, 0f);
        }
    }


    private void SetupTraffic(float speedMultiplier, bool prewarm = true)
    {
        if (config.vehiclePrefabs == null || config.vehiclePrefabs.Length == 0)
        {
            Debug.LogWarning($"LaneConfig '{config.name}' no tiene vehiclePrefabs.", this);
            return;
        }

        if (leftPoint == null || rightPoint == null)
        {
            Debug.LogError("Lane: faltan leftPoint o rightPoint en el prefab del carril.", this);
            return;
        }

        bool leftToRight = Random.value < 0.5f;
        spawnPoint = leftToRight ? leftPoint : rightPoint;
        exitPoint = leftToRight ? rightPoint : leftPoint;

        speed = Random.Range(config.speedRange.x, config.speedRange.y) * speedMultiplier;

        if (prewarm) PrewarmVehicles();
        spawnTimer = NextInterval();
    }

    private void SpawnShooterEnemy()
    {
        if (spawnPoint == null || config.enemyPrefab == null) return;
        Instantiate(config.enemyPrefab, spawnPoint.position, spawnPoint.rotation, transform);
    }

    private float NextInterval()
    {
        float interval = Random.Range(config.spawnIntervalRange.x, config.spawnIntervalRange.y) * intervalMultiplier;
        float minInterval = config.minGapUnits / Mathf.Max(speed, 0.01f);
        return Mathf.Max(interval, minInterval);
    }

    private void PrewarmVehicles()
    {
        Vector3 start = spawnPoint.position;
        Vector3 direction = (exitPoint.position - start).normalized;
        float laneLength = Vector3.Distance(start, exitPoint.position);

        float distance = Random.Range(0f, speed * NextInterval());
        while (distance < laneLength)
        {
            SpawnVehicleAt(start + direction * distance);
            distance += speed * NextInterval();
        }
    }

    private void SpawnVehicleAt(Vector3 position)
    {
        if (config.type == LaneType.Shooter)
            position += Vector3.up * config.projectileHeight;

        GameObject prefab = config.vehiclePrefabs[Random.Range(0, config.vehiclePrefabs.Length)];
        GameObject instance = PoolManager.Instance.Get(prefab, position, spawnPoint.rotation);

        LaneVehicle vehicle = instance.GetComponent<LaneVehicle>();
        if (vehicle == null)
        {
            Debug.LogError($"El prefab '{prefab.name}' necesita el componente LaneVehicle.", this);
            PoolManager.Instance.Release(instance);
            return;
        }

        vehicle.Init(speed, exitPoint.position, OnVehicleFinished);
        activeVehicles.Add(vehicle);
    }

    private void OnVehicleFinished(LaneVehicle vehicle)
    {
        activeVehicles.Remove(vehicle);
        PoolManager.Instance.Release(vehicle.gameObject);
    }

    private class LogInfo
    {
        public LaneLog log;
        public float speed;
        public float length;
    }

    private static readonly Dictionary<GameObject, float> logLengthCache = new Dictionary<GameObject, float>();

    private Vector3 logDir;
    private float logLaneLength;
    private float logSpeedMultiplier;
    private float nextLogGap;
    private GameObject nextLogPrefab;
    private LogInfo lastLog; 

    private void SetupLogs(float speedMultiplier)
    {
        if (config.logPrefabs == null || config.logPrefabs.Length == 0)
        {
            Debug.LogWarning($"LaneConfig '{config.name}' no tiene logPrefabs.", this);
            return;
        }

        if (leftPoint == null || rightPoint == null)
        {
            Debug.LogError("Lane: faltan leftPoint o rightPoint en el prefab del carril.", this);
            return;
        }

        bool leftToRight = Random.value < 0.5f;
        logSpawnPoint = leftToRight ? leftPoint : rightPoint;
        logExitPoint = leftToRight ? rightPoint : leftPoint;

        Vector3 delta = logExitPoint.position - logSpawnPoint.position;
        logLaneLength = delta.magnitude;
        logDir = delta / Mathf.Max(logLaneLength, 0.01f);
        logSpeedMultiplier = speedMultiplier;

        nextLogGap = NextLogGap();
        PrewarmLogs();
        nextLogPrefab = PickLogPrefab();
        nextLogGap = NextLogGap();
    }

    private void PrewarmLogs()
    {
        for (int i = 0; i < 40; i++)
        {
            GameObject prefab = PickLogPrefab();
            if (prefab == null) return;
            if (!SpawnLog(prefab, nextLogGap, true)) return; 
            nextLogGap = NextLogGap();
        }
    }

    private void UpdateLogs()
    {
        if (logSpawnPoint == null) return;

        if (nextLogPrefab == null)
        {
            nextLogPrefab = PickLogPrefab();
            if (nextLogPrefab == null) return;
        }

        if (lastLog != null)
        {
            float estimatedLength = logLengthCache.TryGetValue(nextLogPrefab, out float l) ? l : 0f;
            float gap = LogCenter(lastLog) - lastLog.length * 0.5f - estimatedLength * 0.5f;
            if (gap < nextLogGap) return;
        }

        if (SpawnLog(nextLogPrefab, nextLogGap, false))
        {
            nextLogPrefab = PickLogPrefab();
            nextLogGap = NextLogGap();
        }
    }

    private GameObject PickLogPrefab()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject prefab = config.logPrefabs[Random.Range(0, config.logPrefabs.Length)];
            if (prefab != null) return prefab;
        }
        Debug.LogWarning($"LaneConfig '{config.name}' tiene logPrefabs vacíos (None).", this);
        return null;
    }

    private float NextLogGap()
    {
        float gap = Random.Range(config.logGapRange.x, config.logGapRange.y) * intervalMultiplier;
        return Mathf.Max(gap, config.logMinGapUnits);
    }

    private float LogCenter(LogInfo info)
    {
        return Vector3.Dot(info.log.transform.position - logSpawnPoint.position, logDir);
    }

    private float MeasureLogLength(GameObject prefab, GameObject instance)
    {
        if (logLengthCache.TryGetValue(prefab, out float cached)) return cached;

        float length = 2f; 
        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);

            Vector3 size = bounds.size;
            length = Mathf.Abs(logDir.x) * size.x + Mathf.Abs(logDir.y) * size.y + Mathf.Abs(logDir.z) * size.z;
        }

        length = Mathf.Max(0.1f, length);
        logLengthCache[prefab] = length;
        return length;
    }

    private bool SpawnLog(GameObject prefab, float gap, bool prewarm)
    {
        GameObject instance = PoolManager.Instance.Get(prefab, logSpawnPoint.position, logSpawnPoint.rotation);

        LaneLog log = instance.GetComponent<LaneLog>();
        if (log == null)
        {
            Debug.LogError($"El prefab '{prefab.name}' necesita LaneLog.", this);
            PoolManager.Instance.Release(instance);
            logSpawnPoint = null; 
            return false;
        }

        float length = MeasureLogLength(prefab, instance);
        float s = 0f;                         
        float speedLimit = float.PositiveInfinity;

        if (lastLog != null)
        {
            float prevCenter = LogCenter(lastLog);
            float prevBack = prevCenter - lastLog.length * 0.5f;

            if (prewarm) s = prevBack - gap - length * 0.5f;

            float gapNow = prevBack - (s + length * 0.5f);
            if (s < 0f || gapNow < config.logMinGapUnits)
            {
                PoolManager.Instance.Release(instance);
                return false;
            }
            float timeToExit = (logLaneLength - prevCenter) / Mathf.Max(lastLog.speed, 0.01f);
            if (timeToExit > 0.01f)
                speedLimit = lastLog.speed + (gapNow - config.logMinGapUnits) / timeToExit;
        }
        else if (prewarm)
        {
            s = Mathf.Max(0f, logLaneLength - Random.Range(0f, gap));
        }

        float minSpeed = config.logSpeedRange.x * logSpeedMultiplier;
        float maxSpeed = Mathf.Min(config.logSpeedRange.y * logSpeedMultiplier, speedLimit);
        float speed = Random.Range(minSpeed, Mathf.Max(minSpeed, maxSpeed));

        instance.transform.position = logSpawnPoint.position + logDir * s;
        log.Init(speed, logExitPoint.position, OnLogFinished);
        activeLogs.Add(log);

        lastLog = new LogInfo { log = log, speed = speed, length = length };
        return true;
    }

    private void OnLogFinished(LaneLog log)
    {
        activeLogs.Remove(log);
        if (lastLog != null && lastLog.log == log) lastLog = null;
        PoolManager.Instance.Release(log.gameObject);
    }


    public void Retire()
    {
        foreach (LaneVehicle vehicle in activeVehicles)
            PoolManager.Instance.Release(vehicle.gameObject);
        activeVehicles.Clear();

        foreach (LaneLog log in activeLogs)
            PoolManager.Instance.Release(log.gameObject);
        activeLogs.Clear();
        lastLog = null;

        Destroy(gameObject);
    }
}