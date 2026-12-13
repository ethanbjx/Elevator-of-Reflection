using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorFiveEvents : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject livingRoom;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject lever;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] GameObject bedRoom;
    [SerializeField] GameObject diary;
    [SerializeField] GameObject diaryRip;
    [SerializeField] GameObject diaryArrow;
    [SerializeField] GameObject diary1;
    [SerializeField] GameObject diary2;
    [SerializeField] GameObject diary3;
    [SerializeField] GameObject diary4;
    [SerializeField] GameObject diary5;
    [SerializeField] GameObject diary6;
    [SerializeField] GameObject eyeClose;
    [SerializeField] GameObject eyeOpen;
    [SerializeField] GameObject emmaDistorted;
    [SerializeField] GameObject brandon;

    [SerializeField] AudioSource leverCrank;

    [SerializeField] AudioSource grateSoundClose;
    [SerializeField] AudioSource grateSoundOpen;

    [SerializeField] int eventPos = 0;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 6);
        PlayerPrefs.Save();
        Nothing();
        grate.SetActive(true);
        elevator.SetActive(true);
        livingRoom.SetActive(true);
        fadeIn.SetActive(true);

        StartCoroutine(EventStarter());
    }

    void Update()
    {
        textLength = TextCreator.charCount;

        if (((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) &&
            enableNext)
        {
            diaryArrow.SetActive(false);
            arrow.SetActive(false);
            nextText();
        }
    }

    IEnumerator EventStarter()
    {
        floorNum.SetActive(true);
        yield return Wait(2);
        fadeIn.SetActive(false);
        eventPos = 1;
        yield break;
    }

    IEnumerator Event1()
    {
        floorText.SetActive(true);
        ChangeName("Elevator");
        ChangeText("Floor 5");

        yield return Wait(2);

        fadeIn.SetActive(false);
        eventPos = 2;
        yield break;
    }

    IEnumerator Event2()
    {
        NoText();
        floorNum.SetActive(false);
        floorText.SetActive(false);
        grateOpen.SetActive(true);
        grate.SetActive(false);
        grateSoundOpen.Play();

        yield return Wait(5);

        grateOpen.SetActive(false);
        eventPos = 3;
        yield break;
    }

    IEnumerator Event3()
    {
        elevator.SetActive(false);
        NoCharacters();
        NoName();
        ChangeText("(Brandon is tired. His every movement feels too heavy. This time the door opens to Emma’s bedroom again. It is neat and tidy. There's a book on the table.)");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        livingRoom.SetActive(false);
        bedRoom.SetActive(true);
        ChangeText("(Brandon sits down hesitating, then he picks up the book.)");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        NoText();
        diary.SetActive(true);
        diary1.SetActive(true);
        diaryArrow.SetActive(true);
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        diary1.SetActive(false);
        diary2.SetActive(true);
        diaryArrow.SetActive(true);
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        diary2.SetActive(false);
        diary3.SetActive(true);
        diaryArrow.SetActive(true);
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        diary3.SetActive(false);
        diary4.SetActive(true);
        diaryArrow.SetActive(true);
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        diary4.SetActive(false);
        diary5.SetActive(true);
        diaryArrow.SetActive(true);
        eventPos = 11;
        yield break;
    }


    IEnumerator Event11()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Brandon feels his headache getting worse.");
        yield return Wait(3);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        enableNext = false;
        ChangeOptionA("(\"...\")");
        ChangeOptionB("\"Tear It\"");
        eventPos = 0;
        yield break;
    }

    IEnumerator Event12()
    {
        diary.SetActive(false);
        diary5.SetActive(false);
        diaryArrow.SetActive(false);
        ChangeExpression(emmaDistorted);
        ChangeName("Emma");
        ChangeTextRed("You are not the Brandon I know of!");
        yield return Wait(4);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 15;
        yield break;
    }

    IEnumerator Event13()
    {
        diary.SetActive(false);
        diary5.SetActive(false);
        diaryArrow.SetActive(false);
        diaryRip.SetActive(true);
        eventPos = 14;
        yield break;
    }

    IEnumerator Event14()
    {
        diaryRip.SetActive(false);
        ChangeExpression(emmaDistorted);
        ChangeName("Emma");
        ChangeTextRed("I knew you would do that!");
        yield return Wait(4);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        eyeClose.SetActive(false);
        NoCharacters();
        NoName();
        ChangeText("(Brandon quickly returns to the elevator.)");
        elevator.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        ChangeText("Brandon quickly close the grate.");
        grateClose.SetActive(true);
        grateSoundClose.Play();

        yield return Wait(5);

        fadeIn.SetActive(false);
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever.)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();

        yield return Wait(11);

        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);

        yield return Wait(3);

        SceneManager.LoadScene(8);
        yield break;
    }

    public void OptionASelected()
    {
        NoOption();
        redFadeIn.SetActive(false);
        StartCoroutine(EventA());
    }

    IEnumerator EventA()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
        AddKarma();
        eventPos = 12;
        enableNext = true;
        yield break;
    }

    public void OptionBSelected()
    {
        NoOption();
        redFadeIn.SetActive(false);
        NoCharacters();
        StartCoroutine(EventB());
    }

    IEnumerator EventB()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon tears the diary.)");
        MinusKarma();
        eventPos = 13;
        enableNext = true;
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
        else if (eventPos == 10)
        {
        }
        else if (eventPos == 11)
        {
            StartCoroutine(Event11());
        }
        else if (eventPos == 12)
        {
            StartCoroutine(Event12());
        }
        else if (eventPos == 13)
        {
            StartCoroutine(Event13());
        }
        else if (eventPos == 14)
        {
            StartCoroutine(Event14());
        }
        else if (eventPos == 15)
        {
            StartCoroutine(Event15());
        }
        else if (eventPos == 16)
        {
            StartCoroutine(Event16());
        }
        else if (eventPos == 17)
        {
            StartCoroutine(Event17());
        }
        else if (eventPos == 18)
        {
            StartCoroutine(Event18());
        }
        else if (eventPos == 19)
        {
            StartCoroutine(Event19());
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

    void ChangeOptionA(string newOptionA)
    {
        TMPro.TMP_Text optAText = optionAText.GetComponent<TMPro.TMP_Text>();
        optAText.text = newOptionA;
        optionA.SetActive(true);
        optionAText.SetActive(true);
    }

    void ChangeOptionB(string newOptionB)
    {
        TMPro.TMP_Text optBText = optionBText.GetComponent<TMPro.TMP_Text>();
        optBText.text = newOptionB;
        optionB.SetActive(true);
        optionBText.SetActive(true);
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
        emmaDistorted.SetActive(false);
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

    void NoOption()
    {
        optionA.SetActive(false);
        optionAText.SetActive(false);
        optionB.SetActive(false);
        optionBText.SetActive(false);
    }

    void NoName()
    {
        charBubble.SetActive(false);
        charName.SetActive(false);
    }

    void Nothing()
    {
        textBox.SetActive(false);
        textBoxRed.SetActive(false);
        textBubble.SetActive(false);
        arrow.SetActive(false);
        charName.SetActive(false);
        charBubble.SetActive(false);
        fadeOut.SetActive(false);
        fadeIn.SetActive(false);
        optionA.SetActive(false);
        optionAText.SetActive(false);
        optionB.SetActive(false);
        optionBText.SetActive(false);
        mainTextObject.SetActive(false);
        elevator.SetActive(false);
        livingRoom.SetActive(false);
        grateClose.SetActive(false);
        grate.SetActive(false);
        grateOpen.SetActive(false);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        floorNum.SetActive(false);
        floorText.SetActive(false);
        redFadeIn.SetActive(false);
        bedRoom.SetActive(false);
        diary.SetActive(false);
        diaryRip.SetActive(false);
        diaryArrow.SetActive(false);
        diary1.SetActive(false);
        diary2.SetActive(false);
        diary3.SetActive(false);
        diary4.SetActive(false);
        diary5.SetActive(false);
        diary6.SetActive(false);
        eyeClose.SetActive(false);
        eyeOpen.SetActive(false);
        emmaDistorted.SetActive(false);
    }

    IEnumerator Wait(float time)
    {
        enableNext = false;
        yield return new WaitForSeconds(time);
        enableNext = true;
    }

    public void AddKarma()
    {
        int currentKarma = PlayerPrefs.GetInt("Karma", 0);
        currentKarma += 1;
        PlayerPrefs.SetInt("Karma", currentKarma);
        PlayerPrefs.Save();
    }

    public void MinusKarma()
    {
        int currentKarma = PlayerPrefs.GetInt("Karma", 0);
        currentKarma -= 1;
        PlayerPrefs.SetInt("Karma", currentKarma);
        PlayerPrefs.Save();
    }
} 