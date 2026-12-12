using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Credits : MonoBehaviour
{
    [SerializeField] AudioSource MainMenu;

    [SerializeField] GameObject fadeIn;

    [SerializeField] int Beat;
    
    Coroutine creditsRoutine;

    void Start()
    {
        fadeIn.SetActive(false);
        creditsRoutine = StartCoroutine(CreditsBack());
    }

    void Update()
    {
        Beat = PlayerPrefs.GetInt("Beaten");
        if (Beat == 1)
        {
            if ((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
                (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
            {
                SkipCredits();
            }
        }
    }

    IEnumerator CreditsBack()
    {
        MainMenu.Play();
        yield return new WaitForSeconds(128);
        StartCoroutine(FinishCredits());
    }

    void SkipCredits()
    {
        if (creditsRoutine != null) StopCoroutine(creditsRoutine);
        StartCoroutine(FinishCredits());
    }

    IEnumerator FinishCredits()
    {
        fadeIn.SetActive(true);
        yield return new WaitForSeconds(2);
        PlayerPrefs.SetInt("Beaten", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }
}