using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorTwoEvents : MonoBehaviour
{
    public int karma;
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject tommyNormal;
    [SerializeField] GameObject tommyAbused;
    [SerializeField] GameObject tommyDistorted;
    [SerializeField] GameObject tommyMouthless;
    [SerializeField] GameObject brandon;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject livingRoom;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject leverCrankOne;
    [SerializeField] GameObject leverCrankTwo;
    [SerializeField] GameObject leverCrankThree;
    [SerializeField] GameObject leverCrankFour;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource suitcaseSlam;
    [SerializeField] AudioSource glassBreak;
    [SerializeField] AudioSource ding;
    [SerializeField] AudioSource grateSound;
    [SerializeField] AudioSource chug;
    [SerializeField] AudioSource TommyScream;
    [SerializeField] int eventPos = 0;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 2);
        optionA.SetActive(false);
        optionB.SetActive(false);
        charName.SetActive(false);
        mainTextObject.SetActive(false);
        textBox.SetActive(false);
        floorNum.SetActive(false);
        floorText.SetActive(false);
        popUpBox.SetActive(false);
        grateClose.SetActive(false);
        grate.SetActive(true);
        elevator.SetActive(true);
        livingRoom.SetActive(true);
        fadeIn.SetActive(true);
        karma = 0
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
        eventPos = 1;
        yield break;
    }

    IEnumerator Event1()
    {
        floorText.SetActive(true);
        ChangeName("Elevator");
        ChangeText("Floor 2");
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
        grateSound.Play();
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
        ChangeText(" What are you doing up. Don’t you have school tomorrow.");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(tommyNormal);
        ChangeName("Tommy");
        ChangeText(" No I don’t. Sit with me?");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon’s headache worsens.)");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("....");
        enableNext = false;
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        eventPos = 7;
        ChangeOptionA("\"Excuse yourself, tell him to talk tomorrow“\"");
        ChangeOptionB("\"Take a painkiller later\"");
        yield break; 
    }

    IEnumerator Event7()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Not now. I’m tired.");
        eventPos = 8;
        yield break;
    }
    
    IEnumerator Event8()
    {
        ChangeExpression(tommyNormal);
        ChangeName("Tommy");
        ChangeText("Dad. We need to talk..");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon ignores his son.");
        eventPos = 10;
        yield break;
    }
    
    IEnumerator Event10()
    {
        ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeTextRed("Fine. Mom was right, I shouldn’t have tried.");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon stops walking to his room. )");
        eventPos = 12;
        yield break;
    }

    IEnumerator Event12()
    {
        ChangeExpression(tommyAbused);
        ChangeName("Tommy");
        ChangeTextRed("You always do this, belittling us, you don’t see us as family. You don’t see us as something, someone worth protecting. ");
        eventPos = 13;
        yield break;
    }      

        IEnumerator Event13()
    {
        ChangeExpression(brandonAngry);
        ChangeName("Brandon");
        ChangeTextRed("How dare you. ");
        eventPos = 14;
        yield break;
    }

      IEnumerator Event14()
    {
        ChangeExpression(tommyScream);
        ChangeName("Tommy");
        ChangeTextRed("What have we ever done to deserve this?");
        eventPos = 15;
        yield break;
    }

      IEnumerator Event15()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon’s headache worsens with his anger. He unclips his belt, snapping it in his hand)");
        eventPos = 16;
        yield break;
    }

            IEnumerator Event16()
    {
        ChangeExpression(brandonAngry);
        ChangeName("Brandon");
        ChangeTextRed("You do not talk to your father that way. ");
        eventPos = 17;
        yield break;
    }

      IEnumerator Event17()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(He raises his hand to strike, he couldn’t. He was frozen right in front of Tommy. Staring at a his stone cold face.)");
        eventPos = 18;
        yield break;
    }

     IEnumerator Event18()
    {
        ChangeExpression(tommyDistorted);
        ChangeName("Tommy");
        ChangeTextRed("Can't you imagine feeling helpless?");
        eventPos = 19;
        yield break;
    }

          IEnumerator Event19()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Tommy takes the belt and strikes Brandon continuously. Tommy's face slowly distorts with each strike. )");
        eventPos = 20;
        yield break;
    }

           IEnumerator Event20()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("( The pain kept growing, it burned and it hurt. Brandon blacks out.)");
        eventPos = 21;
        yield break;
    }
    
    IEnumerator Event21()
    {
        NoText();
        lisaSmile.SetActive(true);
        lisaDistorted.SetActive(true);
        yield return Wait(5);
        lisaSmile.SetActive(false);
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        //change to pic
        ChangeText("(Multiple of Tommy's distorted faces appear slowly. The text "WHY?" (in sinister fonts) flash constantly. The sound of Tommy sobbing can be heard constantly. )");
        yield return Wait(5);
        NoText();
        ChangeExpression(tommyMouthless);
        yield return Wait(5);
        fadeOut.SetActive(true);
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        elevator.SetActive(true);
        NoCharacters();
        fadeIn.SetActive(true);
        fadeOut.SetActive(false);
        ChangeName("");
        ChangeText("(Brandon jolts awake in the elevator again. He stares at the same living room. No one in sight.)");
        eventPos = 24;
        yield break;
    }

    IEnumerator Event24()
    {
        ChangeText("(Brandon quickly closes the elevator door.)");
        grateClose.SetActive(true);
        grateSound.Play();
        yield return Wait(5);
        fadeIn.SetActive(false);
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever)");
        popUpBox.SetActive(true);
        leverCrankOne.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        leverCrankOne.SetActive(false);
        leverCrankTwo.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        leverCrankTwo.SetActive(false);
        leverCrankThree.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
        leverCrankThree.SetActive(false);
        leverCrankFour.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        leverCrankFour.SetActive(false);
        popUpBox.SetActive(false);
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);
        yield return Wait(3);
        SceneManager.LoadScene(4);
        yield break;
    }

    public void OptionASelected()
    {
        NoOption();
        redFadeIn.SetActive(false);
        lisaShocked.SetActive(false);
        StartCoroutine(EventA());
    }

    IEnumerator EventA()
    {
        enableNext = true;
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Not now. I’m tired.");
        karma += 1;
        eventPos = 8;
        yield break;
    }
    
    public void OptionBSelected()
    {
        NoOption();
        redFadeIn.SetActive(false);
        lisaShocked.SetActive(false);
        StartCoroutine(EventB());
    }

    IEnumerator EventB()
    {
        enableNext = true;
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon sits down with his son. )");
        chug.Play();
        karma -= 1;
        eventPos = 24;
        yield break;
    }

         IEnumerator Event1()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("What do you want.");
        eventPos = 2;
        yield break;
    }
    
         IEnumerator Event2()
    {
        ChangeExpression(tommyNormal);
        ChangeName("Tommy");
        ChangeTextRed("What did Emma do to you.");
        eventPos = 3;
        yield break;
    }

         IEnumerator Event3()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("What?");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeTextRed(" Today, your day off, and you didn’t show up.");
        eventPos = 5;
        yield break;
    }

        IEnumerator Event5()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon starts feeling angry.");
        eventPos = 6;
        yield break;
    }

      IEnumerator Event6()
    {
        ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeTextRed("Emma showed up to my graduation, legs covered in fresh bruises. You did it, this morning, didn’t you.");
        eventPos = 7;
        yield break;
    }

       IEnumerator Event7()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("You have no right to question my disciplinary methods.");
        eventPos = 8;
        yield break;
    }

      IEnumerator Event8()
    {
        ChangeExpression(tommyScream);
        ChangeName("Tommy");
        ChangeTextRed("What did she do? In fact. What did any of us do to you?!");
        eventPos = 9;
        yield break;
    }

       IEnumerator Event9()
    {
        ChangeExpression(brandonAngry);
        ChangeName("Brandon");
        ChangeTextRed("Don’t you dare raise your voice at me.");
        eventPos = 10;
        yield break;
    }

       IEnumerator Event10()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon stands up. So does Tommy.");
        eventPos = 11;
        yield break;
    }

      IEnumerator Event11()
    {
        ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeTextRed(" Fine: Forget it.");
        eventPos = 12;
        yield break;
    }

           IEnumerator Event12()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Tommy walks away, Brandon tries but he cannot follow.");
        eventPos = 13;
        yield break;
    }

       IEnumerator Event13()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("Hey!");
        eventPos = 14;
        yield break;
    }

       IEnumerator Event10()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon (player) goes to bed");
        eventPos = 11;
        yield break;
    }    

     IEnumerator Event11()
    {
        //change to pic
        ChangeText("(Multiple of Tommy's distorted faces appear slowly. The text "WHY?" (in sinister fonts) flash constantly. The sound of Tommy sobbing can be heard constantly. )");
        yield return Wait(5);
        NoText();
        ChangeExpression(tommyMouthless);
        yield return Wait(5);
        fadeOut.SetActive(true);
        eventPos = 12;
        yield break;
    }

    IEnumerator Event12()
    {
        elevator.SetActive(true);
        NoCharacters();
        fadeIn.SetActive(true);
        fadeOut.SetActive(false);
        ChangeName("");
        ChangeText("(Brandon jolts awake in the elevator again. He stares at the same living room. No one in sight.)");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        ChangeText("(Brandon quickly closes the elevator door.)");
        grateClose.SetActive(true);
        grateSound.Play();
        yield return Wait(5);
        fadeIn.SetActive(false);
        eventPos = 14;
        yield break;
    }

    IEnumerator Event15()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever)");
        popUpBox.SetActive(true);
        leverCrankOne.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        leverCrankOne.SetActive(false);
        leverCrankTwo.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        leverCrankTwo.SetActive(false);
        leverCrankThree.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        leverCrankThree.SetActive(false);
        leverCrankFour.SetActive(true);
        leverCrank.Play();
        yield return Wait(2);
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        leverCrankFour.SetActive(false);
        popUpBox.SetActive(false);
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);
        yield return Wait(3);
        SceneManager.LoadScene(4);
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
        lisaNuetral.SetActive(false);
        lisaShocked.SetActive(false);
        lisaSmile.SetActive(false);
        lisaFaceless.SetActive(false);
        lisaWorried.SetActive(false);
        lisaDistorted.SetActive(false);
        brandon.SetActive(false);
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

    IEnumerator Wait(float time)
    {
        enableNext = false;
        yield return new WaitForSeconds(time);
        enableNext = true;
    }

}