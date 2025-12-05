using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public TypewriterEffect typewriter;
    public GameObject dialogueItem;

    private string[] dialogueLines;
    private int currentIndex = 0;
    private bool dialogueActive = false;

    void Update()
    {
        if (!dialogueActive) return;

        if (Input.GetMouseButtonDown(0) && !typewriter.IsTyping)
        {
            
            NextLine();
        }
    }

    // 🔥 Método correcto para iniciar cualquier diálogo
    public void StartDialogue(string[] newLines)
    {
        dialogueLines = newLines;
        currentIndex = 0;
        dialogueActive = true;

        dialogueItem.SetActive(true);
        typewriter.ShowText(dialogueLines[currentIndex]);
    }

    void NextLine()
    {
        currentIndex++;

        if (currentIndex < dialogueLines.Length)
        {
            typewriter.ShowText(dialogueLines[currentIndex]);
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
{
    dialogueActive = false;
    dialogueItem.SetActive(false);

    if (onDialogueEnd != null)
        onDialogueEnd.Invoke();
}

    public System.Action onDialogueEnd;
}
