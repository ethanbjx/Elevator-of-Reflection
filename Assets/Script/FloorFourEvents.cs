
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorFourEvents : MonoBehaviour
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
    [SerializeField] GameObject floorNum;;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] GameObject bedRoom;
    [SerializeField] GameObject eyeOpen;
    [SerializeField] GameObject eyeClose;
    [SerializeField] GameObject eyeOpen1;
    [SerializeField] GameObject eyeOpen2;
    [SerializeField] GameObject eyeOpen3;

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
        ChangeText("Floor 3");
        ding.Play();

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
      NoCharacters();
        ChangeName("");
        ChangeText("Brandon opens the doors to Tommy and Johnny’s shared bedroom. No one was in sight. Only Tommy’s voice, ghostly and eerie, came through.");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(tommyDistorted);
        ChangeName("Tommy");
        ChangeText("Have you seen them?");
        eventPos = 5;
        yield break;
    }

#SHOW lights flickering off here (screen turn black)

    IEnumerator Event5()
    {
     NoCharacters();
        ChangeName("Tommy");
        ChangeText("The pain you caused? Do you see them?");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Something was glowing red behind Brandon, by the bed. Tommy sits there, scars glowing red.");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
    NoCharacters();
        ChangeName("");
        ChangeText("The fresh ones are still bleeding while the old ones never faded.");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
       NoCharacters();
        ChangeName("");
        ChangeText("Brandon remembers, this was the night Tommy tried to confront Brandon’s behaviour.");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("The night Brandon had beaten him till he lost consciousness.");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event10()
   {
        ChangeExpression(tommyAbused);
        ChangeName("Tommy");
        ChangeText("Have you felt it? I hope you have. Ten times more than we do.");
        eventPos = 11;
        yield break;
    }

#The family portrait on Tommy’s bed glows red as well. Their forced smiles and beady eyes stare at Brandon. (idk if there is art work for this, Btw its connected to Event 11 I think)

    IEnumerator Event11()
    {
        ChangeExpression(tommyAbused);
        ChangeName("Tommy");
        ChangeText("How could you do that to those you “loved”.");
        eventPos = 12;
        yield break; 
    }

    IEnumerator Event12()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon’s ears begin to ring and he doubles over in pain and exhaustion.");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        NoText();
        eyeClose.SetActive(false);
        ChangeExpression(tommyDistorted);
        eyeOpen.SetActive(true);
        ChangeExpression(tommySmile;);
        eyeOpen.SetActive(false);
        ChangeExpression(tommyDistored;);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(tommyFaceless);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eventPos = 14;
        yield break; 
    }

    IEnumerator Event14()
    {
       NoCharacters();
        ChangeName("");
        ChangeText("The slash of the belt on his face, the glass shards from the glass bottles slicing deep into his skin while his lips felt dry as cold air rushed out of his lungs.");
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
         ChangeExpression(tommyFaceless);
        ChangeName("");
        ChangeText("Tommy is standing over a hunched Brandon. Faceless.");
        eventPOS = 16
        yield break;
    }

    IEnumerator Event16()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(There was a belt in his hand.)");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("It really does, doesn’t it? The pain, every day. Oh how it hurts!");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon feels fear in his chest again, this time it was heavier, like stones piling up more and more. He let out a cry of pain - Tommy hit him again.");
        eventPos = 19;
        yield break; 
    }

    IEnumerator Event19()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("Endure it. Endure it like we all did.");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Sounds of whipping)");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        ChangeExpression(tommyNeutral);
        ChangeName("Tommy");
        ChangeText("This was our everyday life.");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
       ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
 enableNext = false;
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        enableNext = false;
        ChangeOptionA("\Endure it\"");
        ChangeOptionB("\BEG him to stop\"");
        yield break;
    }

#from here on out its option A
 
    IEnumerator Event23()
    {
      NoCharacters();
        ChangeName("Brandon");
        ChangeText("...");
        eventPos = 24;
        yield break;
    }

    IEnumerator Event24()
    {
        ChangeExpression(tommyNeutral);
        ChangeName("Tommy");
        ChangeText("...why so silent.");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
         NoCharacters();
        ChangeName("");
        ChangeText("The hits slow down, the stings from each hit lingers, etching deep into his skin.");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
       {
       ChangeExpression(tommyWorried);
        ChangeName("Tommy");
        ChangeText("Why aren’t you saying anything?");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
      ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText(" Is this.. What I have put you through?");
        eventPos = 28;
        yield break;
    }


    IEnumerator Event28()
    {
       ChangeExpression(tommyNeutral);
        ChangeName("Tommy");
        ChangeText("...");
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("It hurts.");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
         ChangeExpression(tommyNeutral);
        ChangeName("Tommy");
        ChangeText("Growing a conscience? Too late, father. ");
        eventPos = 31;
        yield break;
    }

#zoom in on family portrait in Event 31
    IEnumerator Event31()
    {
           NoCharacters();
        ChangeName("");
        ChangeText("Tommy leaves, door slamming. Brandon stares at the family portrait, his throat tightens and stomach drops.");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
       ChangeBackdrop(livingRoom);
        elevator.SetActive(true);
        NoCharacters();
        eyeClose.SetActive(false);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        ChangeName("");
        ChangeText("He is back in the elevator. He’s scared, scared to crank the lever. He does it anyway.");
        eventPos = 33;
        yield break;
    }

#from here on out its Option B path

    IEnumerator Event33()
    {
      ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Tommy stop, STOP!");
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        ChangeExpression(tommyNeutral);
        ChangeName("Tommy");
        ChangeText("Stop?");
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
    {
         NoCharacters();
        ChangeName("");
        ChangeText("Tommy’s arm pauses midair.");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
       {
       ChangeExpression(tommyShocked);
        ChangeName("Tommy");
        ChangeText("Did you stop when we asked? When we begged?!");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event37()
    {
      ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I didn’t know!");
        eventPos = 38;
        yield break;
    }


    IEnumerator Event38()
    {
       ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("You didn’t know? Ha.");
        eventPos = 39;
        yield break;
    }

    IEnumerator Event39()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("Of course you didn’t; you never treated us as human beings anyways.");
        eventPos = 40;
        yield break;
    }

    IEnumerator Event40()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I do! You are my family, I could never-");
        eventPos = 41;
        yield break;
    }

    IEnumerator Event41()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("Family? How Hilarious.")
        eventPos = 42;
        yield break;
    }

    IEnumerator Event42()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I-");
        eventPos = 43;
        yield break;
    }

    IEnumerator Event43()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("Enough. I’m tired.")
        eventPos = 44;
        yield break;
    }

    IEnumerator Event44()
    {
       ChangeBackdrop(livingRoom);
        elevator.SetActive(true);
        NoCharacters();
        eyeClose.SetActive(false);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        ChangeName("");
        ChangeText("Tommy leaves, door slamming. Brandon is left kneeling in the room. He felt helpless, he didn't want to return to the elevator.");
        eventPos = 45;
        yield break;
    }

    IEnumerator Event45()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Why? Why should I crank it? To endure more pain?! ");
        eventPos = 46;
        yield break;
    }

    IEnumerator Event46()
    {
        NoCharacters();
        ChangeName("Elevator");
        ChangeText("...");
        eventPos = 47;
        yield break;
    }

    IEnumerator Event47()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Fine. Let’s get this over with.");
        eventPos = 48;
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