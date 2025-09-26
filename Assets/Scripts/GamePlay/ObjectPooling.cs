using System.Collections.Generic;
using UnityEngine;

public class ObjectPooling
{
    // Pool data structure - using GameObject as key instead of string
    private Dictionary<GameObject, Queue<GameObject>> _pools = new Dictionary<GameObject, Queue<GameObject>>();
    private Dictionary<GameObject, int> _poolSizes = new Dictionary<GameObject, int>();
    private Dictionary<GameObject, Transform> _poolParents = new Dictionary<GameObject, Transform>();

    // Auto-expand settings
    private Dictionary<GameObject, int> _maxPoolSizes = new Dictionary<GameObject, int>();
    private Dictionary<GameObject, int> _expandAmounts = new Dictionary<GameObject, int>();
    private Dictionary<GameObject, bool> _autoExpandEnabled = new Dictionary<GameObject, bool>();

    // Parent object to hold all pools
    private Transform _poolContainer;

    protected void Awake()
    {
        InitializePoolContainer();
    }

    private void InitializePoolContainer()
    {
        // Create parent object to hold all pools
        if (_poolContainer == null)
        {
            GameObject container = new GameObject("PoolContainer");
            _poolContainer = container.transform;
            // _poolContainer.SetParent(transform);

            Debug.Log("Pool container initialized");
        }
    }

    /// <summary>
    /// Add a new pool for a specific prefab
    /// </summary>
    /// <param name="prefab">The prefab to pool</param>
    /// <param name="size">Initial pool size</param>
    public void AddPool(GameObject prefab, int size)
    {
        AddPool(prefab, size, true, size * 2, size / 2);
    }

    /// <summary>
    /// Add a new pool with auto-expand settings
    /// </summary>
    /// <param name="prefab">The prefab to pool</param>
    /// <param name="initialSize">Initial pool size</param>
    /// <param name="autoExpand">Whether to auto-expand when pool is empty</param>
    /// <param name="maxSize">Maximum pool size (0 = unlimited)</param>
    /// <param name="expandAmount">How many objects to create when expanding</param>
    public void AddPool(GameObject prefab, int initialSize, bool autoExpand = true, int maxSize = 0, int expandAmount = 0)
    {
        if (_pools.ContainsKey(prefab))
        {
            Debug.LogWarning($"Pool for prefab '{prefab.name}' already exists!");
            return;
        }

        if (prefab == null)
        {
            Debug.LogError("Cannot create pool: prefab is null!");
            return;
        }

        // Ensure pool container exists
        InitializePoolContainer();

        // Create pool parent
        GameObject poolParent = new GameObject($"Pool_{prefab.name}");
        poolParent.transform.SetParent(_poolContainer);

        // Initialize pool
        Queue<GameObject> pool = new Queue<GameObject>();

        // Create initial objects
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = CreatePoolObject(prefab, poolParent.transform);
            pool.Enqueue(obj);
        }

        // Store pool data
        _pools[prefab] = pool;
        _poolSizes[prefab] = initialSize;
        _poolParents[prefab] = poolParent.transform;

        // Store auto-expand settings
        _maxPoolSizes[prefab] = maxSize;
        _expandAmounts[prefab] = expandAmount > 0 ? expandAmount : Mathf.Max(1, initialSize / 2);
        _autoExpandEnabled[prefab] = autoExpand;

        Debug.Log($"Pool for prefab '{prefab.name}' created with {initialSize} objects. Auto-expand: {autoExpand}, Max size: {maxSize}, Expand amount: {_expandAmounts[prefab]}");
    }

    /// <summary>
    /// Get an object from the pool with auto-expand
    /// </summary>
    /// <param name="prefab">Pool prefab</param>
    /// <param name="position">Spawn position</param>
    /// <param name="rotation">Spawn rotation</param>
    /// <returns>The spawned object or null if pool doesn't exist</returns>
    public GameObject GetFromPool(GameObject prefab, Vector3 position = default, Quaternion rotation = default)
    {
        if (!_pools.ContainsKey(prefab))
        {
            Debug.LogError($"Pool for prefab '{prefab.name}' does not exist!");
            return null;
        }

        Queue<GameObject> pool = _pools[prefab];
        GameObject obj = null;

        // Find an inactive object in the pool
        int poolCount = pool.Count;
        for (int i = 0; i < poolCount; i++)
        {
            GameObject candidate = pool.Dequeue();

            // Check if object is inactive
            if (candidate != null && !candidate.activeInHierarchy)
            {
                obj = candidate;
                break;
            }
            else
            {
                // Put it back in the queue if it's active
                pool.Enqueue(candidate);
            }
        }

        // If no inactive object found, try to expand pool
        if (obj == null)
        {
            if (_autoExpandEnabled[prefab])
            {
                int currentTotalSize = _poolSizes[prefab];
                int maxSize = _maxPoolSizes[prefab];
                int expandAmount = _expandAmounts[prefab];

                // Check if we can expand
                if (maxSize == 0 || currentTotalSize + expandAmount <= maxSize)
                {
                    Debug.Log($"Pool for prefab '{prefab.name}' has no inactive objects! Auto-expanding by {expandAmount} objects...");
                    ExpandPool(prefab, expandAmount);

                    // Try to get the newly created object
                    if (pool.Count > 0)
                    {
                        obj = pool.Dequeue();
                    }
                }
                else
                {
                    Debug.LogWarning($"Pool for prefab '{prefab.name}' has no inactive objects and cannot expand further (max size: {maxSize})!");
                    return null;
                }
            }
            else
            {
                Debug.LogWarning($"Pool for prefab '{prefab.name}' has no inactive objects and auto-expand is disabled!");
                return null;
            }
        }

        // If still no object found, return null
        if (obj == null)
        {
            Debug.LogError($"Failed to get object from pool for prefab '{prefab.name}'!");
            return null;
        }

        // Setup object
        if (position != default)
            obj.transform.position = position;
        if (rotation != default)
            obj.transform.rotation = rotation;

        obj.SetActive(true);

        // Notify IPoolable components
        IPoolable[] poolables = obj.GetComponents<IPoolable>();
        foreach (var poolable in poolables)
        {
            poolable.OnSpawnFromPool();
        }

        return obj;
    }

    /// <summary>
    /// Expand pool by creating additional objects
    /// </summary>
    /// <param name="prefab">Pool prefab</param>
    /// <param name="amount">Number of objects to add</param>
    public void ExpandPool(GameObject prefab, int amount)
    {
        if (!_pools.ContainsKey(prefab))
        {
            Debug.LogError($"Pool for prefab '{prefab.name}' does not exist!");
            return;
        }

        Queue<GameObject> pool = _pools[prefab];
        int currentSize = _poolSizes[prefab];
        int maxSize = _maxPoolSizes[prefab];

        // Check if we can expand
        if (maxSize > 0 && currentSize + amount > maxSize)
        {
            amount = maxSize - currentSize;
            if (amount <= 0)
            {
                Debug.LogWarning($"Pool for prefab '{prefab.name}' is already at maximum size ({maxSize})!");
                return;
            }
        }

        // Create additional objects
        for (int i = 0; i < amount; i++)
        {
            GameObject obj = CreatePoolObject(prefab, _poolParents[prefab]);
            pool.Enqueue(obj);
        }

        _poolSizes[prefab] += amount;
        Debug.Log($"Pool for prefab '{prefab.name}' expanded by {amount} objects. New total: {_poolSizes[prefab]}");
    }

    /// <summary>
    /// Shrink pool by removing excess objects
    /// </summary>
    /// <param name="prefab">Pool prefab</param>
    /// <param name="amount">Number of objects to remove</param>
    public void ShrinkPool(GameObject prefab, int amount)
    {
        if (!_pools.ContainsKey(prefab))
        {
            Debug.LogError($"Pool for prefab '{prefab.name}' does not exist!");
            return;
        }

        Queue<GameObject> pool = _pools[prefab];
        int currentSize = _poolSizes[prefab];
        int availableCount = pool.Count;

        // Don't shrink below available objects
        int maxShrinkAmount = currentSize - availableCount;
        if (amount > maxShrinkAmount)
        {
            amount = maxShrinkAmount;
        }

        if (amount <= 0)
        {
            Debug.LogWarning($"Cannot shrink pool for prefab '{prefab.name}': no excess objects to remove!");
            return;
        }

        // Remove objects from pool
        for (int i = 0; i < amount; i++)
        {
            if (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                if (obj != null)
                {
                    UnityEngine.Object.Destroy(obj);
                }
            }
        }

        _poolSizes[prefab] -= amount;
        Debug.Log($"Pool for prefab '{prefab.name}' shrunk by {amount} objects. New total: {_poolSizes[prefab]}");
    }

    /// <summary>
    /// Configure auto-expand settings for an existing pool
    /// </summary>
    /// <param name="prefab">Pool prefab</param>
    /// <param name="autoExpand">Whether to auto-expand</param>
    /// <param name="maxSize">Maximum pool size (0 = unlimited)</param>
    /// <param name="expandAmount">How many objects to create when expanding</param>
    public void ConfigureAutoExpand(GameObject prefab, bool autoExpand, int maxSize = 0, int expandAmount = 0)
    {
        if (!_pools.ContainsKey(prefab))
        {
            Debug.LogError($"Pool for prefab '{prefab.name}' does not exist!");
            return;
        }

        _autoExpandEnabled[prefab] = autoExpand;
        _maxPoolSizes[prefab] = maxSize;

        if (expandAmount > 0)
        {
            _expandAmounts[prefab] = expandAmount;
        }

        Debug.Log($"Pool for prefab '{prefab.name}' auto-expand configured: Enabled={autoExpand}, MaxSize={maxSize}, ExpandAmount={_expandAmounts[prefab]}");
    }

    /// <summary>
    /// Return an object to the pool
    /// </summary>
    /// <param name="prefab">Pool prefab</param>
    /// <param name="obj">Object to return</param>
    public void ReturnToPool(GameObject prefab, GameObject obj)
    {
        if (!_pools.ContainsKey(prefab))
        {
            Debug.LogError($"Pool for prefab '{prefab.name}' does not exist!");
            return;
        }

        if (obj == null)
        {
            Debug.LogWarning("Cannot return null object to pool!");
            return;
        }

        // Notify IPoolable components
        IPoolable[] poolables = obj.GetComponents<IPoolable>();
        foreach (var poolable in poolables)
        {
            poolable.OnReturnToPool();
        }

        // Reset object
        obj.SetActive(false);
        obj.transform.SetParent(_poolParents[prefab]);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one;

        // Return to pool
        _pools[prefab].Enqueue(obj);
    }

    /// <summary>
    /// Return an object to the pool using the object's prefab reference
    /// </summary>
    /// <param name="obj">Object to return</param>
    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;

        // Try to find pool by object's prefab reference
        GameObject prefab = GetPrefabFromObject(obj);
        if (prefab != null)
        {
            ReturnToPool(prefab, obj);
        }
        else
        {
            Debug.LogWarning($"Could not find pool for object: {obj.name}");
        }
    }

    /// <summary>
    /// Create a new pool object
    /// </summary>
    private GameObject CreatePoolObject(GameObject prefab, Transform parent)
    {
        GameObject obj = UnityEngine.Object.Instantiate(prefab, parent);
        obj.SetActive(false);

        // Add PoolObject component for tracking
        PoolObject poolObject = obj.GetComponent<PoolObject>();
        if (poolObject == null)
        {
            poolObject = obj.AddComponent<PoolObject>();
        }
        poolObject.Initialize(prefab);

        return obj;
    }

    /// <summary>
    /// Get prefab reference from object
    /// </summary>
    private GameObject GetPrefabFromObject(GameObject obj)
    {
        PoolObject poolObject = obj.GetComponent<PoolObject>();
        if (poolObject != null)
        {
            return poolObject.Prefab;
        }
        return null;
    }

    /// <summary>
    /// Clear all pools
    /// </summary>
    public void ClearAllPools()
    {
        foreach (var pool in _pools.Values)
        {
            while (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                if (obj != null)
                {
                    UnityEngine.Object.Destroy(obj);
                }
            }
        }

        _pools.Clear();
        _poolSizes.Clear();
        _poolParents.Clear();
        _maxPoolSizes.Clear();
        _expandAmounts.Clear();
        _autoExpandEnabled.Clear();

        Debug.Log("All pools cleared");
    }

    /// <summary>
    /// Get pool status for debugging
    /// </summary>
    public void LogPoolStatus()
    {
        Debug.Log("=== Pool Status ===");
        foreach (var kvp in _pools)
        {
            GameObject prefab = kvp.Key;
            Queue<GameObject> pool = kvp.Value;
            int total = _poolSizes[prefab];
            int maxSize = _maxPoolSizes[prefab];
            bool autoExpand = _autoExpandEnabled[prefab];
            int expandAmount = _expandAmounts[prefab];

            // Count inactive objects
            int inactiveCount = 0;
            int activeCount = 0;
            var tempQueue = new Queue<GameObject>(pool);

            while (tempQueue.Count > 0)
            {
                GameObject obj = tempQueue.Dequeue();
                if (obj != null)
                {
                    if (obj.activeInHierarchy)
                        activeCount++;
                    else
                        inactiveCount++;
                }
            }

            string maxSizeText = maxSize == 0 ? "Unlimited" : maxSize.ToString();
            Debug.Log($"Pool for prefab '{prefab.name}': {inactiveCount} inactive, {activeCount} active, {total} total (Max: {maxSizeText}, Auto-expand: {autoExpand}, Expand amount: {expandAmount})");
        }
    }

    /// <summary>
    /// Get pool info
    /// </summary>
    public PoolInfo GetPoolInfo(GameObject prefab)
    {
        if (!_pools.ContainsKey(prefab))
        {
            return null;
        }

        Queue<GameObject> pool = _pools[prefab];
        int inactiveCount = 0;
        int activeCount = 0;
        var tempQueue = new Queue<GameObject>(pool);

        while (tempQueue.Count > 0)
        {
            GameObject obj = tempQueue.Dequeue();
            if (obj != null)
            {
                if (obj.activeInHierarchy)
                    activeCount++;
                else
                    inactiveCount++;
            }
        }

        return new PoolInfo
        {
            Prefab = prefab,
            AvailableCount = inactiveCount,
            ActiveCount = activeCount,
            TotalSize = _poolSizes[prefab],
            MaxSize = _maxPoolSizes[prefab],
            AutoExpandEnabled = _autoExpandEnabled[prefab],
            ExpandAmount = _expandAmounts[prefab]
        };
    }

    /// <summary>
    /// Check if pool exists
    /// </summary>
    public bool HasPool(GameObject prefab)
    {
        return _pools.ContainsKey(prefab);
    }

    /// <summary>
    /// Get all pool prefabs
    /// </summary>
    public GameObject[] GetAllPoolPrefabs()
    {
        GameObject[] prefabs = new GameObject[_pools.Count];
        _pools.Keys.CopyTo(prefabs, 0);
        return prefabs;
    }

    /// <summary>
    /// Get pool statistics
    /// </summary>
    public PoolStatistics GetPoolStatistics()
    {
        int totalPools = _pools.Count;
        int totalObjects = 0;
        int totalInactive = 0;
        int totalActive = 0;

        foreach (var kvp in _pools)
        {
            totalObjects += _poolSizes[kvp.Key];

            Queue<GameObject> pool = kvp.Value;
            var tempQueue = new Queue<GameObject>(pool);

            while (tempQueue.Count > 0)
            {
                GameObject obj = tempQueue.Dequeue();
                if (obj != null)
                {
                    if (obj.activeInHierarchy)
                        totalActive++;
                    else
                        totalInactive++;
                }
            }
        }

        return new PoolStatistics
        {
            TotalPools = totalPools,
            TotalObjects = totalObjects,
            TotalInactive = totalInactive,
            TotalActive = totalActive
        };
    }

    /// <summary>
    /// Get pool container transform
    /// </summary>
    public Transform GetPoolContainer()
    {
        InitializePoolContainer();
        return _poolContainer;
    }

    /// <summary>
    /// Destroy pool container and all pools
    /// </summary>
    public void DestroyPoolContainer()
    {
        if (_poolContainer != null)
        {
            ClearAllPools();
            UnityEngine.Object.Destroy(_poolContainer.gameObject);
            _poolContainer = null;
            Debug.Log("Pool container destroyed");
        }
    }
}

/// <summary>
/// Interface for objects that need to be notified when spawned/returned to pool
/// </summary>
public interface IPoolable
{
    void OnSpawnFromPool();
    void OnReturnToPool();
}

/// <summary>
/// Component to track pool information on pooled objects
/// </summary>
public class PoolObject : MonoBehaviour
{
    public GameObject Prefab { get; private set; }

    public void Initialize(GameObject prefab)
    {
        Prefab = prefab;
    }
}

/// <summary>
/// Pool information structure
/// </summary>
public class PoolInfo
{
    public GameObject Prefab;
    public int AvailableCount; // Inactive objects
    public int ActiveCount;    // Active objects
    public int TotalSize;
    public int MaxSize;
    public bool AutoExpandEnabled;
    public int ExpandAmount;
}

/// <summary>
/// Pool statistics structure
/// </summary>
public class PoolStatistics
{
    public int TotalPools;
    public int TotalObjects;
    public int TotalInactive;
    public int TotalActive;
}