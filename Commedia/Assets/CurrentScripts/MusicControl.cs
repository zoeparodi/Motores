using UnityEngine;

public class MusicControl : MonoBehaviour
{
    public AudioClip[] playlist;

    public AudioSource audioSource;
    void Start()
    {
        if (playlist.Length == 0)
        {
            Debug.LogError("La lista de reproducción está vacía. Asigna los clips de audio en el Inspector.");
            return;
        }
        if (audioSource == null)
        {
            Debug.LogError("No se encontró el componente AudioSource.");
            return;
        }
        int randomIndex = Random.Range(0, playlist.Length);
        
        audioSource.clip = playlist[randomIndex];
        audioSource.Play();
    }


   
    /*public void PlayNextRandomSong()
    {
        AudioClip currentClip = audioSource.clip;
        int newIndex;
        do
        {
            newIndex = Random.Range(0, playlist.Length);
        } while (playlist[newIndex] == currentClip);
        audioSource.clip = playlist[newIndex];
        audioSource.Play();

    }*/
}
