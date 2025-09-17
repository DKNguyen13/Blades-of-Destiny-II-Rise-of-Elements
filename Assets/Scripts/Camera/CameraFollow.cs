using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private float _smoothSpeed = 0.125f;
    [SerializeField] private Vector3 _offset;

    [Header("Left Limit")]
    [SerializeField] private float leftLimitX = -0.02f;

    void LateUpdate()
    {
        if (_player == null) return;
        Vector3 _desiredPosition = _player.position + _offset;
        if(_desiredPosition.x < leftLimitX)
        {
            _desiredPosition.x = leftLimitX;
        }
        Vector3 _smoothedPosition = Vector3.Lerp(transform.position, _desiredPosition, _smoothSpeed);
        transform.position = new Vector3(_smoothedPosition.x, transform.position.y, transform.position.z);
    }
}
