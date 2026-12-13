using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorNineEvents : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject lisaShocked;
    [SerializeField] GameObject lisaSmile;
    [SerializeField] GameObject lisaFaceless;
    [SerializeField] GameObject lisaWorried;
    [SerializeField] GameObject lisaDistorted;
    [SerializeField] GameObject lisaNuetral;
    [SerializeField] GameObject emmaShocked;
    [SerializeField] GameObject emmaCrying;
    [SerializeField] GameObject emmaSmile;
    [SerializeField] GameObject emmaFaceless;
    [SerializeField] GameObject emmaWorried;
    [SerializeField] GameObject emmaDistorted;
    [SerializeField] GameObject emmaDistortedJump;
    [SerializeField] GameObject emmaNuetral;
    [SerializeField] GameObject emmaMouthless;
    [SerializeField] GameObject johnnyCrying;
    [SerializeField] GameObject johnnySmile;
    [SerializeField] GameObject johnnyFaceless;
    [SerializeField] GameObject johnnyDistorted;
    [SerializeField] GameObject johnnyNuetral;
    [SerializeField] GameObject johnnyMouthless;
    [SerializeField] GameObject tommyShocked;
    [SerializeField] GameObject tommyCrying;
    [SerializeField] GameObject tommySmile;
    [SerializeField] GameObject tommyFaceless;
    [SerializeField] GameObject tommyWorried;
    [SerializeField] GameObject tommyDistorted;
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
        PlayerPrefs.SetInt("LoadState", 10);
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
        ChangeText("Floor 9");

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
//The elevator door opens. Back in the living room. The smell of alcohol wavers about, mixed in with a new scent. Familiar, yet Brandon can’t put his finger on it. 
    IEnumerator Event3()
    {
        NoCharacters();
        NoName();
        ChangeText("(The elevator door opens. Back in the living room. The smell of alcohol wavers about, mixed in with a new scent. Familiar, yet Brandon can’t put his finger)");
        eventPos = 4;
        yield break;
    }
    
    IEnumerator Event4()
    {
        elevator.SetActive(false);
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Dad!");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s eyes lock onto his three children. They stood together, waiting for him. Tommy was in front of the other two, protecting them like always, protecting them from him.)");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("You look tired.");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("What are you doing back so early?");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Early?");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Don’t you have work?");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon remembers. This was the day before. Before he was stuck in this hell of an elevator. He had returned home from a sharp pain in his shoulder and abdomen.)");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        ChangeText("(He grumbled on and on about needing to rest. Brandon remembers that day. Before this, he went home and Lisa wasn’t there. Only them.)");
        eventPos = 12;
        yield break;
    }

    IEnumerator Event12()
    {
        eventPos = 0;
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("Yea but…");
        yield return Wait(2);
        enableNext = false;
        redFadeIn.SetActive(true);
        ChangeOptionA("\"Something came up\"");
        ChangeOptionB("\"Don’t worry about it\"");
        yield break;
    }

    // Option A Sequence from here on out.

    IEnumerator Event14()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("Really?");
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Yea, but it’s probably nothing.");
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Did you get fired again?");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon feels the heat creep up his neck. Anger fills his body. Tommy flinches under his gaze.)");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("Do not talk to me that way.");
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s vision gets blurred. He doesn’t know when the belt got into his hand. His mind doesn’t remember doing it, but his body does.)");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        ChangeText("(Tommy was on the floor. Brandon’s arm is tired. The Sun had set. Emma and Johnny were hiding. Tommy told them to.)");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        ChangeExpression(tommyCrying);
        ChangeName("Tommy");
        ChangeText("…I’m sorry…");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon yells, in a voice all too familiar. Lisa returns home. The next moments become a blur.)");
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        ChangeText("(Soon Brandon is standing alone when the elevator dings.)");
        eventPos = 40;
        yield break;
    }

    // Option B from here on out.

    IEnumerator Event24()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("It’s nothing");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Really? Did you get fired again?");
        eventPos = 26;
        yield break;
    }

    // Fade Lisa Out before next scene.

    IEnumerator Event26()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Excuse me?");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon feels the heat creep up his neck. Anger fills his body. Tommy flinches under his gaze.)");
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("What are you trying to say?");
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s vision gets blurred. He doesn’t know when the belt got into his hand. His mind doesn’t remember doing it, but his body does.)");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        ChangeText("(Brandon tried his best, to stop his swings, he used all his strength, but his body refused to obey.)");
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        ChangeText("(Tommy was on the floor. Brandon’s arm is tired. The Sun had set. Emma and Johnny were hiding. Tommy told them to.)");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeExpression(tommyCrying);
        ChangeName("Tommy");
        ChangeText("…I’m sorry…");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Wait no, it’s not-");
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon is cut off by himself. Brandon yells, in a voice all too familiar. Lisa returns home.)");
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
    {
        ChangeText("(The next moments become a blur. Soon Brandon is standing alone when the elevator dings.)");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
        eventPos = 37;
        yield break;
    }

    IEnumerator Event37()
    {
        elevator.SetActive(true);
        NoCharacters();
        NoName();
        ChangeText("(Brandon enters the elevator)");
        eventPos = 38;
        yield break;
    }

    IEnumerator Event38()
    {
        NoName();
        ChangeText("(Brandon closes the elevator grate.)");
        grateClose.SetActive(true);
        grateSoundClose.Play();

        yield return Wait(5);

        fadeIn.SetActive(false);
        eventPos = 39;
        yield break;
    }

    IEnumerator Event39()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever.)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();

        yield return Wait(11);

        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 40;
        yield break;
    }

    IEnumerator Event40()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 41;
        yield break;
    }

    IEnumerator Event41()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);

        yield return Wait(3);

        SceneManager.LoadScene(12);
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
        ChangeText("Something came up");
        MinusKarma();
        eventPos = 14;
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
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Don’t worry about it");
        AddKarma();
        eventPos = 24;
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
            StartCoroutine(Event29());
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
            StartCoroutine(Event40());
        }
        else if (eventPos == 41)
        {
            StartCoroutine(Event41());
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
        lisaShocked.SetActive(false);
        lisaSmile.SetActive(false);
        lisaFaceless.SetActive(false);
        lisaWorried.SetActive(false);
        lisaDistorted.SetActive(false);
        lisaNuetral.SetActive(false);
        emmaShocked.SetActive(false);
        emmaCrying.SetActive(false);
        emmaSmile.SetActive(false);
        emmaFaceless.SetActive(false);
        emmaWorried.SetActive(false);
        emmaDistorted.SetActive(false);
        emmaDistortedJump.SetActive(false);
        emmaNuetral.SetActive(false);
        emmaMouthless.SetActive(false);
        johnnyCrying.SetActive(false);
        johnnySmile.SetActive(false);
        johnnyFaceless.SetActive(false);
        johnnyDistorted.SetActive(false);
        johnnyNuetral.SetActive(false);
        johnnyMouthless.SetActive(false);
        tommyShocked.SetActive(false);
        tommyCrying.SetActive(false);
        tommySmile.SetActive(false);
        tommyFaceless.SetActive(false);
        tommyWorried.SetActive(false);
        tommyDistorted.SetActive(false);
        tommyNuetral.SetActive(false);
        tommyMouthless.SetActive(false);
        tommyAbused.SetActive(false);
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
        lisaShocked.SetActive(false);
        lisaSmile.SetActive(false);
        lisaFaceless.SetActive(false);
        lisaWorried.SetActive(false);
        lisaDistorted.SetActive(false);
        lisaNuetral.SetActive(false);
        emmaShocked.SetActive(false);
        emmaCrying.SetActive(false);
        emmaSmile.SetActive(false);
        emmaFaceless.SetActive(false);
        emmaWorried.SetActive(false);
        emmaDistorted.SetActive(false);
        emmaDistortedJump.SetActive(false);
        emmaNuetral.SetActive(false);
        emmaMouthless.SetActive(false);
        johnnyCrying.SetActive(false);
        johnnySmile.SetActive(false);
        johnnyFaceless.SetActive(false);
        johnnyDistorted.SetActive(false);
        johnnyNuetral.SetActive(false);
        johnnyMouthless.SetActive(false);
        tommyShocked.SetActive(false);
        tommyCrying.SetActive(false);
        tommySmile.SetActive(false);
        tommyFaceless.SetActive(false);
        tommyWorried.SetActive(false);
        tommyDistorted.SetActive(false);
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
