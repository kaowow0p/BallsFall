using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    private const float MinSpawnDelay = 1f;
    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private float _spawnDelay = 1f;
    [SerializeField] private Vector3 _spawnAreaSize;

    private readonly Stack<Cube> _inactive = new Stack<Cube>();

    public Cube Get()
    {
        Cube cube;

        if (_inactive.Count > 0)
            cube = _inactive.Pop();
        else
            cube = Object.Instantiate(_cubePrefab);

        cube.gameObject.SetActive(true);
        return cube;
    }

    public void Release(Cube cube)
    {
        cube.gameObject.SetActive(false);
        _inactive.Push(cube);
    }

    private void Awake()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position, _spawnAreaSize);
    }

    private void OnValidate()
    {
        if (_spawnDelay < MinSpawnDelay)
            _spawnDelay = MinSpawnDelay;
    }

    //private void OnEnable()
    //{
    //    _cubePrefab.Expired += OnCubeExpired;
    //}

    //private void OnDisable()
    //{
    //    _cubePrefab.Expired -= OnCubeExpired;
    //}

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_spawnDelay);

        while (true)
        {
            yield return wait;
            Spawn();
        }
    }

    private void Spawn()
    {
        Cube cube = Instantiate(_cubePrefab, GetRandomPosition(), Quaternion.identity);

        cube.Init();
    }

    private Vector3 GetRandomPosition()
    {
        Bounds area = new Bounds(transform.position, _spawnAreaSize);

        float randomX = Random.Range(area.min.x, area.max.x);
        float randomZ = Random.Range(area.min.z, area.max.z);

        return new Vector3(randomX, transform.position.y, randomZ);
    }

    private void OnCubeExpired(Cube cube)
    {
        cube.Expired -= OnCubeExpired;
        Destroy(cube.gameObject);
    }
}
