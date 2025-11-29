using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
class Sound
{
    [SerializeField] private string name;
    [SerializeField] private AudioClip clip;

    public string Name => name;
    public AudioClip Clip => clip;
}

class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private Sound[] sounds;
    [SerializeField] private AudioSource mainSFX;
    private Dictionary<string, AudioClip> soundDict;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        soundDict = new Dictionary<string, AudioClip>();

        foreach (var s in sounds)
            if (!soundDict.ContainsKey(s.Name))
                soundDict.Add(s.Name, s.Clip);
    }

    public void PlaySound(string name, bool loop = false)
    {
        if (soundDict.TryGetValue(name, out AudioClip clip))
        {
            audioSource.loop = loop;
            if (loop)
            {
                audioSource.clip = clip;
                audioSource.Play();
            }
            else
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }


    public void StopSound()
    {
        audioSource.Stop();
        audioSource.loop = false;
    }

    public void PlayMusic()
    {
        mainSFX.enabled = true;
    }

    public void StopMusic()
    { 
        mainSFX.enabled = false; 
    }
}
