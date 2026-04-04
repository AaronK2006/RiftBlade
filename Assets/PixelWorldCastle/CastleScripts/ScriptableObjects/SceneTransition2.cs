using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneTransition2 : MonoBehaviour
{
    public string sceneToLoad;
    public Vector2 playerPosition2;
    public VectorValue2 playerStorage;
   
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && !other.isTrigger)
        {
            playerStorage.initialValue2 = playerPosition2;
            SceneManager.LoadScene(sceneToLoad);
        }
    }

}

