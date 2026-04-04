using UnityEngine;
using TMPro;

public class GreeterNPC : MonoBehaviour
{
    public float interactionRadius = 4f;
    private Transform player;
    private bool hasGreeted = false;
    private bool bubbleShowing = false;

    [Header("World Bubble")]
    public GameObject worldBubble;
    public TextMeshProUGUI worldBubbleText;
    
    [Header("HUD Manager")]
    public HUDManager HUDManager;
    
    [Header("Screen Prompt")]
    public string screenPrompt;

    public string message = "Hey, how's it going?";

    void Start()
    {
        Debug.Log("Start GreeterNPC on: ", this);
        
        GameObject playerObj = GameObject.FindWithTag("Player");
        Debug.Log(playerObj.name);
        if (playerObj != null)
            player = playerObj.transform;
        
        worldBubble.SetActive(false);
    }

    void Update()
    {
        if (!player || hasGreeted) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= interactionRadius)
        {
            if (!bubbleShowing)
            {
                HUDManager.ShowPrompt(this, screenPrompt);
            }

            if (Input.GetKeyDown(KeyCode.E) && !bubbleShowing)
            {
                bubbleShowing = true;
                HUDManager.HidePrompt(this);
                
                worldBubbleText.text = message;
                worldBubble.SetActive(true);
                
            }
        }
        else
        {
            HUDManager.HidePrompt(this);
            if (bubbleShowing)
            {
                worldBubble.SetActive(false);
                bubbleShowing = false;
                hasGreeted = true;
            }
        }
    }
}