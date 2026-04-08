using System;
using UnityEngine;

public class Level3BossDestroy : MonoBehaviour
{

    [SerializeField] private GameObject portal;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        portal.SetActive(true);
    }
}
