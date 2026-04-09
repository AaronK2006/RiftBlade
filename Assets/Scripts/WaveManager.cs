using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject wavePanel;
    public GameObject arenaPopup;
    public Image wavePanelImage;
    public Sprite wave1Sprite;
    public Sprite wave2Sprite;
    public Sprite wave3Sprite;

    [Header("Wave Enemy Groups")]
    public GameObject wave1Enemies;
    public GameObject wave2Enemies;
    public GameObject wave3Enemies;

    [Header("Teleport")]
    public GameObject teleportObject;  // ADD THIS

    [Header("Settings")]
    public float popupDuration = 3f;
    public float timeBetweenWaves = 3f;

    private bool triggered = false;

    void Start()
    {
        wavePanel.SetActive(false);
        arenaPopup.SetActive(false);
        if (teleportObject != null)
            teleportObject.SetActive(false);
    }

    public void TriggerArena()
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(StartArena());
    }

    IEnumerator StartArena()
    {
        arenaPopup.SetActive(true);
        wavePanel.SetActive(true);
        wavePanelImage.sprite = wave1Sprite;

        yield return new WaitForSeconds(popupDuration);
        arenaPopup.SetActive(false);

        yield return StartCoroutine(RunWave(1, wave1Enemies, wave1Sprite));
        yield return new WaitForSeconds(timeBetweenWaves);
        yield return StartCoroutine(RunWave(2, wave2Enemies, wave2Sprite));
        yield return new WaitForSeconds(timeBetweenWaves);
        yield return StartCoroutine(RunWave(3, wave3Enemies, wave3Sprite));

        wavePanel.SetActive(false);
        Debug.Log("All waves complete!");

        if (teleportObject != null)
            teleportObject.SetActive(true);
    }

    IEnumerator RunWave(int waveNumber, GameObject enemyGroup, Sprite waveSprite)
    {
        wavePanelImage.sprite = waveSprite;
        enemyGroup.SetActive(true);

        yield return new WaitUntil(() => {
            foreach (Transform child in enemyGroup.transform)
            {
                if (child.gameObject.activeSelf) return false;
            }
            return true;
        });
    }
}