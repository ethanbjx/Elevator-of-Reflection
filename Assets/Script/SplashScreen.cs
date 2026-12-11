using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject headphone;

    void Start() 
    {
        fadeOut.SetActive(false);
        headphone.SetActive(true);
        StartCoroutine(SplashSequence());
    }

    IEnumerator SplashSequence()
    {
        yield return new WaitForSeconds(3);
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(2);
        headphone.SetActive(false);
        SceneManager.LoadScene(1);
    }
}
