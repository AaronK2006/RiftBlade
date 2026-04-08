using Level_3_Scripts;
using UnityEngine;

public class Level3CharacterBossConnect : MonoBehaviour
{
    [SerializeField] private OldManInteraction oldMan;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddKill()
    {
        oldMan.killCount++;
    }
}
