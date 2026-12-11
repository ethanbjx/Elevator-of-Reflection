using System.Collections;
using UnityEngine;

public class TextCreator : MonoBehaviour
{
    public static bool isTyping;
    public static int charCount;

    [SerializeField] AudioSource typingSound;
    
    [SerializeField] float delay = 0.03f;

    TMPro.TMP_Text viewText;
    Coroutine rollTextCoroutine;

    void Awake()
    {
        viewText = GetComponent<TMPro.TMP_Text>();
    }

    void OnDisable()
    {
        rollTextCoroutine = null;
        isTyping = false;
        StopTypingSound();
    }

    public void Play()
    {
        if (rollTextCoroutine != null) StopCoroutine(rollTextCoroutine);
        StopTypingSound();
        viewText.ForceMeshUpdate();
        viewText.maxVisibleCharacters = 0;
        charCount = 0;
        isTyping = true;
        rollTextCoroutine = StartCoroutine(RollText());
    }

    IEnumerator RollText()
    {
        int total = viewText.textInfo.characterCount;
        for (int i = 1; i <= total; i++)
        {
            viewText.maxVisibleCharacters = i;
            charCount = i;
            if (typingSound != null && typingSound.clip != null &&
                !char.IsWhiteSpace(viewText.textInfo.characterInfo[i - 1].character))
            {
                typingSound.PlayOneShot(typingSound.clip);
            }
            yield return new WaitForSecondsRealtime(delay);
        }
        StopTypingSound();
        isTyping = false;
        rollTextCoroutine = null;
    }

    public void StopTyping()
    {
        if (rollTextCoroutine != null) StopCoroutine(rollTextCoroutine);
        rollTextCoroutine = null;
        StopTypingSound();
        viewText.ForceMeshUpdate();
        charCount = viewText.textInfo.characterCount;
        viewText.maxVisibleCharacters = charCount;
        isTyping = false;
    }

    void StopTypingSound()
    {
        if (typingSound != null) typingSound.Stop();
    }
}