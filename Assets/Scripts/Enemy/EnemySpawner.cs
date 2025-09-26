using System.Collections.Generic;
using UnityEngine;
using VContainer;

[System.Serializable]
public struct EnemySpawn
{
    public int poolSize;
    public bool autoExpand;
    public int maxPoolSize;
    public int expandAmount;
    public GameObject enemyPrefab;
    public List<Vector3> positionSpawn;
}

public class EnemySpawner : MonoBehaviour
{
    [Inject] private readonly ObjectPooling _objectPooling;

    [Header("Enemy")]
    [SerializeField] private List<EnemySpawn> _enemyList = new();

    void Start()
    {
        if (_objectPooling != null)
        {
            foreach (var _enemy in _enemyList)
            {
                _objectPooling.AddPool(_enemy.enemyPrefab, _enemy.poolSize, _enemy.autoExpand, _enemy.maxPoolSize, _enemy.expandAmount);
            }
        }
        else
        {
            Debug.LogError("Object pooling null");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log(_enemyList.Count);
            for (int i = 0; i < _enemyList.Count; i++)
            {
                for (int j = 0; j < _enemyList[i].poolSize; j++)
                {
                    _objectPooling.GetFromPool(_enemyList[i].enemyPrefab, _enemyList[i].positionSpawn[j], Quaternion.identity);
                }
            }
        }
    }

    void OnDisable()
    {
        _enemyList.Clear();
    }
}