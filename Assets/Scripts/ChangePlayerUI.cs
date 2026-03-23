using System;
using UnityEngine;

public class ChangePlayerUI : MonoBehaviour
{
    [SerializeField] private GameObject changeMenu;
    private Animator _animator;
    private static readonly int RedChosen = Animator.StringToHash("redChosen");
    private bool redChosen = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ClickRed()
    {
        redChosen = true;
        _animator.SetBool(RedChosen, redChosen);
        Debug.Log(redChosen);
    }

    public void ClickGray()
    {
        redChosen = false;
        _animator.SetBool(RedChosen, redChosen);
        Debug.Log(redChosen);
    }

    public void ChoosePlayer()
    {
        changeMenu.SetActive(false);
        Time.timeScale = 1f;
    }
}
