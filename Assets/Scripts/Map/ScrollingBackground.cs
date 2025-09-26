using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float _scrollSpeed = 0.02f;
    [SerializeField] private Vector2 _offset;
    private MeshRenderer _meshRenderer;

    void Start()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _meshRenderer.material = new Material(_meshRenderer.material);
    }

    void Update()
    {
        _offset.x += _scrollSpeed * Time.deltaTime;
        _offset.x %= 1f;
        _meshRenderer.material.mainTextureOffset = _offset;
    }
}
