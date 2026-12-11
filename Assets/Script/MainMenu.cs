using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;

    [SerializeField] AudioSource buttonClick;
    
    [SerializeField] int sceneToLoad;
    [SerializeField] int saveTransferValue;

    void Start()
    {
        fadeIn.SetActive(true);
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

    IEnumerator LoadMenuScene()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(sceneToLoad);
    }

}
