using UnityEngine;
using TMPro;

public class GreeterNPC : MonoBehaviour
{
    public float interactionRadius = 4f;
    private Transform player;
    private bool hasGreeted = false;
    private bool bubbleShowing = false;

    [Header("Screen Prompt")]
    public GameObject screenPrompt;
    public TextMeshProUGUI screenPromptText;

    [Header("World Bubble")]
    public GameObject worldBubble;
    public TextMeshProUGUI worldBubbleText;

    public string message = "Hey, how's it going?";

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        screenPrompt.SetActive(false);
        worldBubble.SetActive(false);

        if (screenPromptText != null)
            screenPromptText.text = "Press E to greet";
    }

    void Update()
    {
        if (player == null || hasGreeted) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= interactionRadius)
        {
            if (!bubbleShowing)
				{
					screenPromptText.text = "Press E to greet"; // set it here every frame
					screenPrompt.SetActive(true);
				}

            if (Input.GetKeyDown(KeyCode.E) && !bubbleShowing)
            {
                bubbleShowing = true;
                screenPrompt.SetActive(false);
                worldBubble.SetActive(true);
                worldBubbleText.text = message;
            }
        }
        else
        {
            screenPrompt.SetActive(false);
            if (bubbleShowing)
            {
                worldBubble.SetActive(false);
                bubbleShowing = false;
                hasGreeted = true;
            }
        }
    }
}