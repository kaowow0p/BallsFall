using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody), typeof(Renderer))]
public class Cube : MonoBehaviour
{
    [SerializeField] private float _minLifeTime = 2f;
    [SerializeField] private float _maxLifeTime = 5f;
    [SerializeField] private Color _defaultColor = Color.red;

    public event Action<Cube> Expired;

    private Renderer _renderer;
    private Rigidbody _rigidbody;
    private bool _isTouched;

    private void OnValidate()
    {
        if (_minLifeTime < 0f)
            _minLifeTime = 0f;

        if (_maxLifeTime < _minLifeTime)
            _maxLifeTime = _minLifeTime;
    }

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Init()
    {
        _renderer.material.color = _defaultColor;
        _isTouched = false;

        _rigidbody.rotation = Quaternion.identity;
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    private void ChangeColor(Color color)
    {
        _renderer.material.color = color;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isTouched)
            return;

        if (collision.collider.TryGetComponent(out Platform _) == false)
            return;

        _isTouched = true;
        ChangeColor(ColorGenerator.GetRandomColor());
        StartCoroutine(ExpireRoutine());
    }

    private IEnumerator ExpireRoutine()
    {
        yield return new WaitForSeconds(Random.Range(_minLifeTime, _maxLifeTime));
        Expired?.Invoke(this);
    }
}
