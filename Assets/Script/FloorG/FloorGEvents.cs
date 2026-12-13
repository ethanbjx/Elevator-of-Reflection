using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorGEvents : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject hotelLobby;
    [SerializeField] GameObject hotelLobbyClose;
    [SerializeField] GameObject lisaLetter;
    [SerializeField] GameObject deathCert;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject brandon;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject lever;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject black;
    [SerializeField] GameObject eyeOpen;
    [SerializeField] GameObject eyeClose;

    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource grateSoundClose;
    [SerializeField] AudioSource flatLine;
    [SerializeField] AudioSource mainMenu;

    [SerializeField] int eventPos = 0;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 1);
        PlayerPrefs.SetInt("Karma", 0);
        PlayerPrefs.Save();
        Nothing();
        black.SetActive(true);
        StartCoroutine(EventStarter());
    }


    void Update()
    {
        textLength = TextCreator.charCount;
        if (((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
        (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) &&
        enableNext)
        {
            arrow.SetActive(false);
            nextText();
        }
    }

    IEnumerator EventStarter()
    {
        flatLine.Play();
        yield return Wait(5);
        mainMenu.Play();
        deathCert.SetActive(true);
        yield return Wait(5);
        fadeOut.SetActive(true);
        yield return Wait(2);
        deathCert.SetActive(false);
        arrow.SetActive(true);
        eventPos = 1;
        yield break;
    }

    IEnumerator Event1()
    {
        black.SetActive(false);
        fadeOut.SetActive(false);
        hotelLobby.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eventPos = 2;
        yield break;
    }

    IEnumerator Event2()
    {
        ChangeText("(Brandon wakes up in an unfamiliar place which looks like an hotel lobby.)");
        eventPos = 3;
        yield break;
    }

    IEnumerator Event3()
    {
        hotelLobby.SetActive(false);
        hotelLobbyClose.SetActive(true);
        ChangeText("(Brandon walks into the hotel lobby. Seeing a letter on the desk he decides to open the letter.)");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        NoText();
        lisaLetter.SetActive(true);
        yield return Wait(3);
        arrow.SetActive(true);
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        lisaLetter.SetActive(false);
        ChangeText("(Brandon finnishes reading the letter and look around for an elevator. He spots an elevater and decides to enter the elevator.)");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        hotelLobbyClose.SetActive(false);
        hotelLobby.SetActive(true);
        elevator.SetActive(true);
        ChangeName("Elevator");
        ChangeText("Welcome to the Elevator of Reflections. Please crank the lever 11 times to go up one floor.");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        NoName();
        NoText();
        grateClose.SetActive(true);
        grateSoundClose.Play();
        yield return Wait(5);
        ChangeText("(Brandon closes the elevator door and cranks the lever 11 times)");
        popUpBox.SetActive(true);
        leverCrank.Play();
        lever.SetActive(true);
        yield return Wait(11);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);
        yield return Wait(3);
        SceneManager.LoadScene(3);
        yield break;
    }

    public void nextText()
    {
        if (TextCreator.isTyping)
        {
            textBox.GetComponent<TextCreator>().StopTyping();
            return;
        }

        if (eventPos == 1)
        {
            StartCoroutine(Event1());
        }
        else if (eventPos == 2)
        {
            StartCoroutine(Event2());
        }
        else if (eventPos == 3)
        {
            StartCoroutine(Event3());
        }
        else if (eventPos == 4)
        {
            StartCoroutine(Event4());
        }
        else if (eventPos == 5)
        {
            StartCoroutine(Event5());
        }
        else if (eventPos == 6)
        {
            StartCoroutine(Event6());
        }
        else if (eventPos == 7)
        {
            StartCoroutine(Event7());
        }
        else if (eventPos == 8)
        {
            StartCoroutine(Event8());
        }
        else if (eventPos == 9)
        {
            StartCoroutine(Event9());
        }
    }

    void ChangeName(string newName)
    {
        mainTextObject.SetActive(true);
        TMPro.TMP_Text nameText = charName.GetComponent<TMPro.TMP_Text>();
        nameText.text = newName;
        charBubble.SetActive(true);
        charName.SetActive(true);
    }


    void ChangeText(string newText)
    {
        mainTextObject.SetActive(true);
        textBubble.SetActive(true);
        textBoxRed.SetActive(false);
        textBox.SetActive(true);
        textToSpeak = newText;
        TMPro.TMP_Text dialogueText = textBox.GetComponent<TMPro.TMP_Text>();
        dialogueText.text = textToSpeak;
        dialogueText.ForceMeshUpdate();
        currentTextLength = dialogueText.textInfo.characterCount;
        textBox.GetComponent<TextCreator>().Play();
        arrow.SetActive(true);
    }

    void ChangeTextRed(string newTextRed)
    {
        mainTextObject.SetActive(true);
        textBubble.SetActive(true);
        textBoxRed.SetActive(true);
        textBox.SetActive(false);
        textToSpeak = newTextRed;
        TMPro.TMP_Text dialogueText = textBoxRed.GetComponent<TMPro.TMP_Text>();
        dialogueText.text = textToSpeak;
        dialogueText.ForceMeshUpdate();
        currentTextLength = dialogueText.textInfo.characterCount;
        textBoxRed.GetComponent<TextCreator>().Play();
        arrow.SetActive(true);
    }

    void ChangeExpression(GameObject expression)
    {
        NoCharacters();
        expression.SetActive(true);
    }

    void NoCharacters()
    {
        brandon.SetActive(false);
    }

    void NoText()
    {
        mainTextObject.SetActive(false);
        textBox.SetActive(false);
        textBoxRed.SetActive(false);
        arrow.SetActive(false);
        charName.SetActive(false);
        textBubble.SetActive(false);
        charBubble.SetActive(false);
    }

    void Nothing()
    {
        textBox.SetActive(false);
        textBoxRed.SetActive(false);
        textBubble.SetActive(false);
        hotelLobby.SetActive(false);
        hotelLobbyClose.SetActive(false);
        lisaLetter.SetActive(false);
        deathCert.SetActive(false);
        arrow.SetActive(false);
        charName.SetActive(false);
        charBubble.SetActive(false);
        fadeOut.SetActive(false);
        fadeIn.SetActive(false);
        brandon.SetActive(false);
        mainTextObject.SetActive(false);
        elevator.SetActive(false);
        grateClose.SetActive(false);
        grate.SetActive(false);
        grateOpen.SetActive(false);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        floorNum.SetActive(false);
        floorText.SetActive(false);
        black.SetActive(false);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(false);
    }

    void NoName()
    {
        charBubble.SetActive(false);
        charName.SetActive(false);
    }

    IEnumerator Wait(float time)
    {
        enableNext = false;
        yield return new WaitForSeconds(time);
        enableNext = true;
    }

}
