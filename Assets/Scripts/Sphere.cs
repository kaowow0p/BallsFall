using UnityEngine;

public class Sphere : MonoBehaviour
{
    private Renderer _renderer;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    public void Init(Color color)
    {
        _renderer.material.color = color;
    }
}
