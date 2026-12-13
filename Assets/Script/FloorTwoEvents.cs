using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorTwoEvents : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject tommyShocked;
    [SerializeField] GameObject tommyCrying;
    [SerializeField] GameObject tommySmile;
    [SerializeField] GameObject tommyFaceless;
    [SerializeField] GameObject tommyWorried;
    [SerializeField] GameObject tommyDistorted;
    [SerializeField] GameObject tommyDistorted2;
    [SerializeField] GameObject tommyDistorted3;
    [SerializeField] GameObject tommyNuetral;
    [SerializeField] GameObject tommyMouthless;
    [SerializeField] GameObject tommyAbused;
    [SerializeField] GameObject brandon;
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
    [SerializeField] GameObject eyeOpen;
    [SerializeField] GameObject eyeClose;
    [SerializeField] GameObject eyeOpen1;
    [SerializeField] GameObject eyeOpen2;
    [SerializeField] GameObject eyeOpen3;
    [SerializeField] GameObject why;
    [SerializeField] GameObject why2;
    [SerializeField] GameObject why3;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;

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
        PlayerPrefs.SetInt("LoadState", 3);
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
        ChangeText("Floor 2");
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
        ChangeText("Its midnight. Tommy is seated on the couch. Brandon suddenly feels woozy, he was out drinking with some colleagues.");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What are you doing up. Don’t you have school tomorrow.");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("No I don’t. Sit with me?");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon’s headache worsens.)");
        enableNext = false;
        yield return Wait(2);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        ChangeOptionA("\"Excuse yourself, tell him to talk tomorrow.\"");
        ChangeOptionB("\"Take a painkiller later.\"");
        eventPos = 0;
        yield break;
    }
    
    IEnumerator Event7()
    {
        ChangeExpression(tommyWorried);
        ChangeName("Tommy");
        ChangeText("Dad. We need to talk..");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon ignores his son.)");
        eventPos = 9;
        yield break;
    }
    
    IEnumerator Event9()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Fine. Mom was right, I shouldn’t have tried.");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon stops walking to his room.)");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("You always do this, belittling us, you don’t see us as family. You don’t see us as something, someone worth protecting. ");
        eventPos = 12;
        yield break;
    }      

    IEnumerator Event12()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("How dare you.");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        ChangeExpression(tommyAbused);
        ChangeName("Tommy");
        ChangeTextRed("What have we ever done to deserve this?");
        eventPos = 14;
        yield break;
    }

    IEnumerator Event14()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s headache worsens with his anger. He unclips his belt, snapping it in his hand)");
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("You do not talk to your father that way.");
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        NoCharacters();
        NoName();
        ChangeText("(He raises his hand to strike, he couldn’t. He was frozen right in front of Tommy. Staring at a his stone cold face.)");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeExpression(tommyDistorted);
        ChangeName("Tommy");
        ChangeTextRed("Can't you imagine feeling helpless?");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        NoCharacters();
        NoName();
        ChangeText("(Tommy takes the belt and strikes Brandon continuously. Tommy's face slowly distorts with each strike.)");
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        ChangeText("(The pain kept growing, it burned and it hurt. Brandon blacks out.)");
        eyeClose.SetActive(true);
        yield return Wait(1);
        eventPos = 34;
        yield break;
    }

    IEnumerator Event20()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What do you want.");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("What did Emma do to you.");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What?");
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Today, your day off, and you didn’t show up.");
        eventPos = 24;
        yield break;
    }

    IEnumerator Event24()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon starts feeling angry.)");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        ChangeExpression(tommyWorried);
        ChangeName("Tommy");
        ChangeText("Emma showed up to my graduation, legs covered in fresh bruises. You did it, this morning, didn’t you.");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("You have no right to question my disciplinary methods.");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        ChangeExpression(tommyShocked);
        ChangeName("Tommy");
        ChangeText("What did she do? In fact. What did any of us do to you?!");
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Don’t you dare raise your voice at me.");
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon stands up. So does Tommy.)");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Fine: Forget it.");
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        NoCharacters();
        NoName();
        ChangeText("(Tommy walks away, Brandon tries but he cannot follow.)");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Hey!");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        livingRoom.SetActive(false);
        bedRoom.SetActive(true);
        NoCharacters();
        NoName();
        ChangeText("(Brandon walks back to his room and goes to bed.)");
        eyeClose.SetActive(true);
        yield return Wait(1);
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        NoText();
        eyeClose.SetActive(false);
        ChangeExpression(tommySmile);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        NoCharacters();
        tommyDistorted2.SetActive(true);
        why.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        tommyDistorted.SetActive(true);
        why2.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        tommyDistorted3.SetActive(true);
        why3.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(true);
        yield return Wait(1);
        NoCharacters();
        NoText();
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
    {
        eyeClose.SetActive(false);
        ChangeExpression(tommyDistorted2);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        elevator.SetActive(true);
        NoCharacters();
        fadeIn.SetActive(true);
        fadeOut.SetActive(false);
        NoName();
        ChangeText("(Brandon wakes up in the elevator.)");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
    {
        NoName();
        ChangeText("Tommy stares at him from the living room as the doors close.");
        grateClose.SetActive(true);
        grateSoundClose.Play();
        yield return Wait(5);
        eventPos = 37;
        yield break;
    }

    IEnumerator Event37()
    {
        ChangeText("(Brandon crank the elevator rapidly using the lever.)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();
        yield return Wait(11);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 38;
        yield break;
    }

    IEnumerator Event38()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 39;
        yield break;
    }

    IEnumerator Event39()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);

        yield return Wait(3);

        SceneManager.LoadScene(5);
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
        ChangeText("Not now. I’m tired.");
        MinusKarma();
        eventPos = 7;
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
        ChangeText("(Brandon sits down with his son.)");
        AddKarma();
        eventPos = 20;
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
            StartCoroutine(Event10());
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
        else if (eventPos == 20)
        {
            StartCoroutine(Event20());
        }
        else if (eventPos == 21)
        {
            StartCoroutine(Event21());
        }
        else if (eventPos == 22)
        {
            StartCoroutine(Event22());
        }
        else if (eventPos == 23)
        {
            StartCoroutine(Event23());
        }
        else if (eventPos == 24)
        {
            StartCoroutine(Event24());
        }
        else if (eventPos == 25)
        {
            StartCoroutine(Event25());
        }
        else if (eventPos == 26)
        {
            StartCoroutine(Event26());
        }
        else if (eventPos == 27)
        {
            StartCoroutine(Event27());
        }
        else if (eventPos == 28)
        {
            StartCoroutine(Event28());
        }
        else if (eventPos == 29)
        {
            StartCoroutine(Event29());
        }
        else if (eventPos == 30)
        {
            StartCoroutine(Event30());
        }
        else if (eventPos == 31)
        {
            StartCoroutine(Event31());
        }
        else if (eventPos == 32)
        {
            StartCoroutine(Event32());
        }
        else if (eventPos == 33)
        {
            StartCoroutine(Event33());
        }
        else if (eventPos == 34)
        {
            StartCoroutine(Event34());
        }
        else if (eventPos == 35)
        {
            StartCoroutine(Event35());
        }
        else if (eventPos == 36)
        {
            StartCoroutine(Event36());
        }
        else if (eventPos == 37)
        {
            StartCoroutine(Event37());
        }
        else if (eventPos == 38)
        {
            StartCoroutine(Event38());
        }
        else if (eventPos == 39)
        {
            StartCoroutine(Event39());
        }
        else if (eventPos == 40)
        {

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
        tommyShocked.SetActive(false);
        tommyCrying.SetActive(false);
        tommySmile.SetActive(false);
        tommyFaceless.SetActive(false);
        tommyWorried.SetActive(false);
        tommyDistorted.SetActive(false);
        tommyDistorted2.SetActive(false);
        tommyDistorted3.SetActive(false);
        tommyNuetral.SetActive(false);
        tommyMouthless.SetActive(false);
        tommyAbused.SetActive(false);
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
        why.SetActive(false);
        why2.SetActive(false);
        why3.SetActive(false);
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
        tommyShocked.SetActive(false);
        tommyCrying.SetActive(false);
        tommySmile.SetActive(false);
        tommyFaceless.SetActive(false);
        tommyWorried.SetActive(false);
        tommyDistorted.SetActive(false);
        tommyDistorted2.SetActive(false);
        tommyDistorted3.SetActive(false);
        tommyNuetral.SetActive(false);
        tommyMouthless.SetActive(false);
        tommyAbused.SetActive(false);
        brandon.SetActive(false);
        mainTextObject.SetActive(false);
        elevator.SetActive(false);
        livingRoom.SetActive(false);
        grateClose.SetActive(false);
        grate.SetActive(false);
        grateOpen.SetActive(false);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        optionA.SetActive(false);
        optionAText.SetActive(false);
        optionB.SetActive(false);
        optionBText.SetActive(false);
        floorNum.SetActive(false);
        floorText.SetActive(false);
        redFadeIn.SetActive(false);
        bedRoom.SetActive(false);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(false);
        eyeOpen1.SetActive(false);
        eyeOpen2.SetActive(false);
        eyeOpen3.SetActive(false);
        why.SetActive(false);
        why2.SetActive(false);
        why3.SetActive(false);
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