
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorEightEvents : MonoBehaviour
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
    [SerializeField] GameObject eyeOpen1;
    [SerializeField] GameObject eyeOpen2;
    [SerializeField] GameObject eyeOpen3;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;

    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource ding;
    [SerializeField] AudioSource grateSoundClose;
    [SerializeField] AudioSource grateSoundOpen;

    [SerializeField] int eventPos = 0;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 4);
        PlayerPrefs.Save();
        Nothing();
        grate.SetActive(true);
        elevator.SetActive(true);
        bedRoom.SetActive(true);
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
        ChangeText("Floor 8");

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
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
       ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What is it now?");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("Tired?");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
   {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Lisa?");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("Hey.");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("You have no idea how happy I am to see you.");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("hm?");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        NoCharacters();
        NoName();
        ChangeText("(Lisa is looking at Brandon’s arm.)");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        ChangeExpression(lisaWorried);
        ChangeName("Lisa");
        ChangeText("Tommy was relentless, you have his scars on your arms.");
        eventPos = 12;
        yield break; 
    }

    IEnumerator Event12()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("He was. They all were.");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
         ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("Mhmm.");
        eventPos = 14;
        yield break; 
    }

    IEnumerator Event14()
    {
      ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("They weren’t themselves, and I keep having these dreams? Visions?");
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        ChangeExpression(lisaDistored);
        ChangeName("Lisa");
        ChangeTextRED("Have you got the message?");
        enableNext = false;
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        enableNext = false;
        ChangeOptionA("\"Huh?\"");
        ChangeOptionB("\"Message..?\"");
        eventPos = 0;
        yield break;

    }

//Here on out its option A
    IEnumerator Event16()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What are you talking about?");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeExpression(lisaNuetral);
        ChangeName("Lisa");
        ChangeText("The visions, the dreams. Our children have been trying to tell you things. Things you would’ve never noticed yourself.");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed(" You... put me through all this suffering.");
        eventPos = 19;
        yield break; 
    }

    IEnumerator Event19()
    {
        ChangeExpression(lisaNuetral);
        ChangeName("Lisa");
        ChangeText("...");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("Did you guys plan this? To hurt me?");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        ChangeExpression(lisaNuetral);
        ChangeName("Lisa");
        ChangeText("...");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("How could you?!");
        eventPos = 23;
        yield break;
    }
 
    IEnumerator Event23()
    {
        ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("I see… some things really never change.");
        eventPos = 24;
        yield break;
    }
//Fade Lisa Out b4 next scene (show lisa disappeared)

    IEnumerator Event24()
    {
        eyeClose.SetActive(true);
        yield ruturn Wait(1);
        ChangeExpression(lisaSmile);
        eyeClose.SetActive(false);
        eyeOpen.SetActive(true);
        yield ruturn Wait(1);
        eyeOpen.SetActive(false);
        ChangeExpression(lisaDistorted);
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Lisa!!! Come back!");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        NoCharacters();
        NoName();
        ChangeText("(The elevator dings behind him. It’s waiting.)");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("…how many more.");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        NoCharacters();
        NoName();
        ChangeText("(The elevator dings behind him. It’s waiting.)");
        eventPos = 40;
        yield break;
    }

//Here on out its Option B sequence
    IEnumerator Event29()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...I see.");
        eventPos = 30
        yield break;
    }

    IEnumerator Event30()
    {
         ChangeExpression(lisaNuetral);
        ChangeName("Lisa");
        ChangeText("The visions, the dreams. Our children have been trying to tell you things. Things you would’ve never noticed yourself.");
eventPos = 31
  yield break;
    }

    IEnumerator Event31()
    {
          ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("That was… terrifying. They were acting like.. monsters.");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
      ChangeExpression(lisaNuetral);
        ChangeName("Lisa");
        ChangeText("Scary isn’t it. Living in constant fear, unsure what may happen next.");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Yes. I see now.");
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
       ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("…Good. Thank you.");
        eventPos = 35;
        yield break;
    }

//Lisa Fades away here.

    IEnumerator Event35()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Lisa?");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
       {
       NoCharacters();
        ChangeName("");
           ChangeText("The elevator dings behind Brandon. It’s waiting.");
        eventPos = 37;
        yield break;
    }

    IEnumerator Event37()
    {
      ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Let’s get this over with.");
        eventPos = 38;
        yield break;
    }


    IEnumerator Event38()
    {
       NoCharacters();
        ChangeName("");
           ChangeText("Brandon moves to the elevator. (Crank the elevator.");
        eventPos = 39;
        yield break;
    }


    IEnumerator Event36()
    {
        elevator.SetActive(true);
        NoCharacters();
        fadeIn.SetActive(true);
        fadeOut.SetActive(false);
        NoName();
        ChangeText("(As Brandon enters the elevator,  he hears Emma's voice echoing.)");
        eventPos = 37;
        yield break;
    }

    IEnumerator Event37()
    {
        ChangeName("Emma");
        ChangeText("Check on Johnny..");
        grateClose2.SetActive(true);
        grateSoundClose.Play();

        yield return Wait(5);

        fadeIn.SetActive(false);
        eventPos = 38;
        yield break;
    }

    IEnumerator Event38()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever.)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();

        yield return Wait(11);

        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 39;
        yield break;
    }

    IEnumerator Event39()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 40;
        yield break;
    }

    IEnumerator Event40()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);

        yield return Wait(3);

        SceneManager.LoadScene(6);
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
        ChangeText("Do you have a pea for a brain? Even Johnny could solve this!");
        MinusKarma();
        eventPos = 8;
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
        ChangeText("This is simple math.");
        AddKarma();
        eventPos = 21;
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
            StartCoroutine(Event40());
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
        lisaNuetral.SetActive(false);
        lisaShocked.SetActive(false);
        lisaSmile.SetActive(false);
        lisaFaceless.SetActive(false);
        lisaWorried.SetActive(false);
        lisaDistorted.SetActive(false);
        brandon.SetActive(false);
        emmaShocked.SetActive(false);
        emmaCrying.SetActive(false);
        emmaSmile.SetActive(false);
        emmaFaceless.SetActive(false);
        emmaWorried.SetActive(false);
        emmaDistorted.SetActive(false);
        emmaMouthless.SetActive(false);
        emmaNuetral.SetActive(false);
        emmaDistortedJump.SetActive(false);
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
        eyeOpen1.SetActive(false);
        eyeOpen2.SetActive(false);
        eyeOpen3.SetActive(false);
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
