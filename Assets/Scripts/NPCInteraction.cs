using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    public float interactionRadius = 2f;
    private Transform player;
    private bool hasTriggered = false;

    string[] dialogue = {
        "...You look just like him.",
        "Your father passed through here years ago. Said he was chasing something ancient. Something broken.",
        "Time itself is fracturing. The Yarg stir in the rifts. The forest loops. The city is frozen.",
        "He left you something. A path. Follow the rifts and seal them before the Yarg merge them.",
        "Go. Before the next loop begins."
    };

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (hasTriggered || player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= interactionRadius)
        {
            hasTriggered = true;
            DialogueManager.Instance.StartDialogue(dialogue);
        }
    }
}