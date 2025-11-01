using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audiomanager;
    public List<AudioClip> clips;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Sounds(string nombreaudio)
    {

        AudioClip clip = Findsoun(nombreaudio);
        if (clip != null)
        {
            audiomanager.PlayOneShot(clip, 0.3f);

        }
    }



    public AudioClip Findsoun(string nombreclip)
    {
        for (int i = 0; i < clips.Count; i++)
        {
            if (nombreclip == clips[i].name)
            {
                return clips[i];
            }

        }

        return null;
    }
}

