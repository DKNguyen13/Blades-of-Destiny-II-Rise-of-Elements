using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [Serializable]
    public class NamedClip
    {
        public string key;
        public AudioClip clip;
    }

    [Header("Sound library")]
    [SerializeField] private string _chooseClip;
    [SerializeField] private List<NamedClip> _clips = new List<NamedClip>();
    private Dictionary<string, AudioClip> _audioCache;
    private AudioSource _audioSrc;
    void Awake()
    {
        _audioSrc = GetComponent<AudioSource>();
        _audioCache = new Dictionary<string, AudioClip>();

        foreach (var c in _clips)
        {
            if (!_audioCache.ContainsKey(c.key))
                _audioCache.Add(c.key, c.clip);
        }
    }

    void Start()
    {
        PlaySFX(_chooseClip);
    }

    #region SFX
    public void PlaySFX(string key)
    {
        if (_audioCache.TryGetValue(key, out var clip) && clip != null)
        {
            _audioSrc.clip = clip;
            _audioSrc.Play();
        }
        else
        {
            Debug.LogError("AudioManager string clip null");
        }
    }

    public void PlayOneShotSFX(string key)
    {
        if (_audioCache.TryGetValue(key, out var clip) && clip != null)
        {
            _audioSrc.PlayOneShot(clip);
        }
    }
    #endregion
}