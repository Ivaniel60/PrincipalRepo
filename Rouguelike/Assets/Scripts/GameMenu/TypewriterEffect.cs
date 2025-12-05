using UnityEngine;
using TMPro;
using System.Collections;

public class TypewriterEffect : MonoBehaviour
{
    public float typingSpeed = 0.03f;       
    public AudioSource audioSource;         
    public AudioClip letterSound;           

    private TextMeshProUGUI textUI;
    private Coroutine typingCoroutine;

    public bool IsTyping { get; private set; }   // Estado del efecto


    void Awake()
    {
        textUI = GetComponent<TextMeshProUGUI>();
    }

    // Llamado desde DialogueManager
    public void ShowText(string message)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(message));
    }

    // Efecto de escritura + sonido + control IsTyping
    private IEnumerator TypeText(string message)
    {
        IsTyping = true;        // 🔥 Marca como "escribiendo"
        textUI.text = "";

        foreach (char c in message)
        {
            textUI.text += c;

            // 🔊 Sonido por letra (si no es espacio)
            if (c != ' ' && audioSource != null && letterSound != null)
                audioSource.PlayOneShot(letterSound, 0.7f);

            yield return new WaitForSeconds(typingSpeed);
        }

        IsTyping = false;       // 🔥 Línea terminada
    }

    // Método para completar instantáneamente la línea
    public void CompleteInstant(string message)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        textUI.text = message;
        IsTyping = false;
    }
}
