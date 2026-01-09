using UnityEngine;

public class SomPorta : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Isso liga a variável ao componente de som do objeto
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Verifica se quem entrou no sensor foi o Player
        if (other.CompareTag("Player"))
        {
            audioSource.Play();
        }
    }
}