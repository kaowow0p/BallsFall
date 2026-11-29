using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    private const float MinSpawnDelay = 1f;
    private const int MinPoolCapacity = 5;
    private const int MaxPoolCapacity = 50;

    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private float _spawnDelay = 1f;
    [SerializeField] private Vector3 _spawnAreaSize;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 20;

    private ObjectPool<Cube> _pool;

    private void OnValidate()
    {
        if (_spawnDelay < MinSpawnDelay)
            _spawnDelay = MinSpawnDelay;

        if (_poolCapacity < MinPoolCapacity)
            _poolCapacity = MinPoolCapacity;

        if (_poolMaxSize > MaxPoolCapacity)
            _poolCapacity = MaxPoolCapacity;
    }

    private void Awake()
    {
        _pool = new ObjectPool<Cube>(
            createFunc: CreateCube,
            actionOnGet: OnCubeGet,
            actionOnRelease: OnCubeRelease,
            actionOnDestroy: OnCubeDestroy,
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
            );
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position, _spawnAreaSize);
    }

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private Cube CreateCube()
    {
        Cube cube = Instantiate(_cubePrefab);
        cube.Expired += OnCubeExpired;
        return cube;
    }

    private void OnCubeGet(Cube cube) => cube.gameObject.SetActive(true);

    private void OnCubeRelease(Cube cube) => cube.gameObject.SetActive(false);

    private void OnCubeDestroy(Cube cube)
    {
        cube.Expired -= OnCubeExpired;
        Destroy(cube.gameObject);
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
        Cube cube = _pool.Get();
        cube.transform.position = GetRandomPosition();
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
        _pool.Release(cube);
    }
}
