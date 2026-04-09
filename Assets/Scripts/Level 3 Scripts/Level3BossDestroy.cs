using System;
using UnityEngine;

public class Level3BossDestroy : MonoBehaviour
{

    [SerializeField] private GameObject portal;
    [SerializeField] private Loot shard;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        portal.SetActive(true);
        Instantiate(shard, transform.position, transform.rotation);
    }
}
