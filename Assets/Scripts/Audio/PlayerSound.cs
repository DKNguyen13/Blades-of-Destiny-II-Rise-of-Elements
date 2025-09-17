using System;
using System.Collections.Generic;
using MessagePipe;
using UnityEngine;
using VContainer;

[RequireComponent(typeof(AudioSource))]
public class PlayerSound : MonoBehaviour
{
    public enum SoundKey { Idle, Defend, Run, Roll, Jump, Hurt, Death, Attack, Attack1, Attack2, Attack3, Special }

    [Serializable]
    public class NamedClip
    {
        public SoundKey key;
        public AudioClip clip;
    }

    [Header("Sound Library")]
    [SerializeField] private List<NamedClip> _clips = new List<NamedClip>();
    private Dictionary<SoundKey, AudioClip> _cache;
    private AudioSource _au;

    void Awake()
    {
        _au = GetComponent<AudioSource>();
        _cache = new Dictionary<SoundKey, AudioClip>();

        foreach (var c in _clips) _cache[c.key] = c.clip;
    }

    #region SFX
    public void PlaySFX(int keyInt)
    {
        var key = (SoundKey)keyInt;
        if (_cache.TryGetValue(key, out var clip) && clip != null)
            _au.PlayOneShot(clip);
        else
            Debug.LogWarning($"Sound {key} not found!");
    }

    public void StopSFX()
    {
        if (_au != null)
            _au.Stop();
    }
    #endregion

    void OnDisable()
    {
        _cache.Clear();
    }
}
