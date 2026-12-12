using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject good;
    [SerializeField] GameObject bad;
    [SerializeField] GameObject noClick;

    [SerializeField] AudioSource buttonClick;

    [SerializeField] int sceneToLoad;
    [SerializeField] int saveTransferValue;
    [SerializeField] int Bad;
    [SerializeField] int Beat;

    void Start()
    {
        fadeIn.SetActive(true);
        good.SetActive(false);
        bad.SetActive(false);
        Bad = PlayerPrefs.GetInt("Bad");
        if (Bad == 1)
        {
            bad.SetActive(true);
        }
        else
        {
            good.SetActive(true);
        }
    }

    public void StartGame()
    {
        buttonClick.Play();
        fadeOut.SetActive(true);
        StartCoroutine(LoadGame());
    }

    public void LoadMenu()
    {
        saveTransferValue = PlayerPrefs.GetInt("LoadState");
        if(saveTransferValue > 0)
        {
            sceneToLoad = saveTransferValue + 1;
            buttonClick.Play();
            fadeOut.SetActive(true);
            StartCoroutine(LoadMenuScene());
        }
    }

    public void Credits()
    {
        Beat = PlayerPrefs.GetInt("Beaten");
        if(Beat == 1)
        {
            buttonClick.Play();
            fadeOut.SetActive(true);
            StartCoroutine(LoadCredits());
        }
    }

    public void QuitGame()
    {
        buttonClick.Play();
        Application.Quit();
    }

    void Update()
    {
        
    }

    IEnumerator LoadGame()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(2);
    }

    IEnumerator LoadCredits()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(14);
    }

    IEnumerator LoadMenuScene()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(sceneToLoad);
    }

    IEnumerator Wait(float time)
    {
        noClick.SetActive(true);
        yield return new WaitForSeconds(time);
        noClick.SetActive(false);
    }

}
