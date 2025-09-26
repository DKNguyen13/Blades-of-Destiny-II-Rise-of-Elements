using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnEnemy : MonoBehaviour
{
    public GameObject _enemyPrefab;
    
    [Header("Setting")]
    [SerializeField] private float _respawnTime = 2f;
    [SerializeField] private float _startPositionX;
    [SerializeField] private float _spawnDistance = 4f;
    [SerializeField] private int _spawnQuantity = 4;
    [SerializeField] private Transform _parent;

    [SerializeField] private List<GameObject> enemyList = new List<GameObject>();

    private bool isRespawning = false;

    void Start()
    {
        float x = _startPositionX;
        _parent = GameObject.Find("Map/BG/Enemy/Dummy").transform;

        for (int i = 0; i < _spawnQuantity; i++)
        {
            GameObject enemy = Instantiate(_enemyPrefab, new Vector2(x, -2.2f), Quaternion.identity, _parent);
            enemyList.Add(enemy);
            x += _spawnDistance;
        }
    }

    void Update()
    {
        if (!isRespawning)
        {
            for (int i = 0; i < enemyList.Count; i++)
            {
                if (enemyList[i] == null)
                {
                    float x = _startPositionX + i * _spawnDistance;
                    StartCoroutine(WaitToRespawn(x, i));
                    break;
                }
            }
        }
    }

    IEnumerator WaitToRespawn(float x, int i)
    {
        isRespawning = true;
        yield return new WaitForSeconds(_respawnTime);
        GameObject ene = Instantiate(_enemyPrefab, new Vector2(x, -2.2f), Quaternion.identity, _parent);
        enemyList[i] = ene;
        isRespawning = false;
    }
}
