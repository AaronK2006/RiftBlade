using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalNextLevel : MonoBehaviour
{
public string nextSceneName = "Level-2";

private void OnTriggerEnter2D(Collider2D other)
{
if (!other.CompareTag("Player")) return;

if (Level1Manager.Instance != null && Level1Manager.Instance.chronoFixed)
{
SceneManager.LoadScene(nextSceneName);
}
}
}