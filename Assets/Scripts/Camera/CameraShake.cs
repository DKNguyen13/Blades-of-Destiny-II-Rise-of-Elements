using System;
using DG.Tweening;
using MessagePipe;
using UnityEngine;
using VContainer;

public class CameraShake : MonoBehaviour
{
    [Inject] private readonly ISubscriber<CameraShakeMessage> _cameraShakeSubscriber;
    private IDisposable _cameraSub;
    private Tween _currentShake;
    private Vector3 _originalPos;

    void Start()
    {
        _originalPos = transform.localPosition;
        _cameraSub = _cameraShakeSubscriber.Subscribe(OnShake);
    }

    private void OnShake(CameraShakeMessage msg)
    {
        Shake(msg.Duration, msg.Strength, msg.Vibrato, msg.Randomness);
    }

    /*
        duration : độ dài rung
        strength : độ mạnh rung
        vibrato : số lần rung
        randomness : độ ngẫu nhiên run theo hướng. 
        0 → rung chỉ theo 1 hướng cố định. 90 → rung trong góc ±90° (ngẫu nhiên trong bán cầu). 180 → rung tự do theo mọi hướng.
        
    */
    public void Shake(float duration, float strength, int vibrato, float randomness)
    {
        _currentShake?.Kill();
        transform.localPosition = _originalPos;

        _currentShake = transform.DOShakePosition(duration, strength, vibrato, randomness)
                                 .SetUpdate(true)
                                 .OnComplete(() => transform.localPosition = _originalPos); // đảm bảo trả về chỗ cũ
    }

    void OnDisable()
    {
        _cameraSub?.Dispose();
        _currentShake?.Kill();
    }
}
