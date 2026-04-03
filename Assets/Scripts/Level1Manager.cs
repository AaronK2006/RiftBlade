using UnityEngine;

public class Level1Manager : MonoBehaviour
{
    public static Level1Manager Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
}