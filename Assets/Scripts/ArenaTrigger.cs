using UnityEngine;

public class ArenaTrigger : MonoBehaviour
{
    public WaveManager waveManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            waveManager.TriggerArena();
            gameObject.SetActive(false);
        }
    }
}