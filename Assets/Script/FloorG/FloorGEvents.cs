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
    [SerializeField] GameObject lisaLetter;
    [SerializeField] GameObject deathCert;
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
    [SerializeField] GameObject emmaNuetral;
    [SerializeField] GameObject brandon;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject livingRoom;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject lever;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;
    [SerializeField] GameObject quizA;
    [SerializeField] GameObject quizAText;
    [SerializeField] GameObject quizB;
    [SerializeField] GameObject quizBText;
    [SerializeField] GameObject quizC;
    [SerializeField] GameObject quizCText;
    [SerializeField] GameObject quizD;
    [SerializeField] GameObject quizDText;
    [SerializeField] GameObject quizQuestion1;
    [SerializeField] GameObject quizQuestion2;
    [SerializeField] GameObject quizQuestion3;
    [SerializeField] GameObject quizQuestion4;
    [SerializeField] GameObject quizQuestion5;
    [SerializeField] GameObject quizQuestion6;
    [SerializeField] GameObject quizQuestion7;
    [SerializeField] GameObject quizQuestion8;
    [SerializeField] GameObject quizQuestion9;
    [SerializeField] GameObject quizQuestion10;
    [SerializeField] GameObject quizQuestion11;
    [SerializeField] GameObject quizBox;
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] GameObject glassBreakWall;
    [SerializeField] GameObject timer;

    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource suitcaseSlam;
    [SerializeField] AudioSource glassBreakSound;
    [SerializeField] AudioSource ding;
    [SerializeField] AudioSource grateSound;
    [SerializeField] AudioSource chug;
    [SerializeField] AudioSource lisaScream;
    [SerializeField] AudioSource quizCorrect;
    [SerializeField] AudioSource quizWrong;

    [SerializeField] int questionNum = 0;
    [SerializeField] int questionCorrect = 0;
    [SerializeField] int eventPos = 0;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;
    
    private Coroutine countdownRoutine;
    private TMPro.TMP_Text timerText;

    void Awake()
    {
        timerText = timer.GetComponent<TMPro.TMP_Text>();
    }

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 1);
        PlayerPrefs.Save();
        Nothing();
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
        grateSound.Play();
        yield return Wait(5);
        grateOpen.SetActive(false);
        eventPos = 3;
        yield break;
    }

    IEnumerator Event3()
    {
        elevator.SetActive(false);
        ChangeExpression(emmaSmile);
        ChangeName("Emma");
        ChangeText("Daddy, can you help me with my homework? I don't know how to do it.");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Work?");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon remembers his miserable boss, the minimum wage job he still struggled to maintain. The long hours, the humid environment. The nosy employees with terrible attitudes.)");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeText("(Brandon slams his briefcase down, onto a pile of shattered glass bottles.)");
        suitcaseSlam.Play();
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Work?!");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        ChangeExpression(lisaShocked);
        ChangeName("Lisa");
        ChangeText("Dear calm down…");
        eventPos = 9;
        yield break; 
    }

    IEnumerator Event9()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("It was terrible. It was hell!");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon's face is flushed)");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {

        ChangeExpression(lisaNuetral);
        ChangeName("Lisa");
        ChangeText("Brandon the kids are asleep…");
        eventPos = 12;
        yield break; 
    }

    IEnumerator Event12()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("They pay us buttons and nickels for our sweat and tears. Barely enough to pay rent! And the landlord only knows how to increase it!");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        ChangeExpression(lisaWorried);
        ChangeName("Lisa");
        ChangeText("Put the bottle down, please.");
        eventPos = 14;
        yield break; 
    }

    IEnumerator Event14()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Don’t tell me what to do!");
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon throws the bottle that he didnt know he was holding across the room and into a nearby wall)");
        glassBreakSound.Play();
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        ChangeExpression(lisaShocked);
        ChangeName("Lisa");
        ChangeText("!!!");
        enableNext = false;
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        eventPos = 17;
        ChangeOptionA("\"Tell Lisa off.\"");
        ChangeOptionB("\"Remind her.\"");
        yield break; 
    }

    IEnumerator Event18()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(He points to the broken pieces of glass)");
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("…Alright, rest well.");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Suddenly the anger dissipates, Brandon is left standing there, watching as Lisa sweeps up the broken glass. His chest feels heavy.)");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Inconsiderate.");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon walks to his room and falls asleep. His eyes close.");
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        //change this to pic
        ChangeText("(Brandon sees flashes of the spirits and apparitions of his three children. They look injured, with all the scars still visible. Johnny is the most affected. Their faces are slightly distorted.)");
        yield return Wait(5);
        fadeOut.SetActive(true);
        eventPos = 31;
        yield break;
    }

    IEnumerator Event24()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon grabs another glass from the fridge and chugs it down.)");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("This will teach you.");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        ChangeExpression(lisaShocked);
        ChangeName("Lisa");
        ChangeText("Wait.. No!");
        lisaScream.Play();
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon smashes the empty glass on Lisa's head.)");
        glassBreakSound.Play();
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
        NoText();
        lisaSmile.SetActive(true);
        lisaDistorted.SetActive(true);
        yield return Wait(5);
        lisaSmile.SetActive(false);
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon faints.)");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        //change to pic
        ChangeText("(Brandon sees flashes of the spirits and apparitions of Lisa. Faceless. He screams for her but nothing comes out, her face becomes distorted. )");
        yield return Wait(5);
        NoText();
        ChangeExpression(lisaFaceless);
        yield return Wait(5);
        fadeOut.SetActive(true);
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        elevator.SetActive(true);
        NoCharacters();
        fadeIn.SetActive(true);
        fadeOut.SetActive(false);
        ChangeName("");
        ChangeText("(Brandon jolts awake in the elevator again. He stares at the same living room. No one in sight.)");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeText("(Brandon quickly closes the elevator door.)");
        grateClose.SetActive(true);
        grateSound.Play();
        yield return Wait(5);
        fadeIn.SetActive(false);
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever.)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();
        yield return Wait(11);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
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
        ChangeText("You need to clean that up.");
        AddKarma();
        eventPos = 18;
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
        ChangeText("(Lisa is cleaning up the glass shards by hand.)");
        chug.Play();
        MinusKarma();
        eventPos = 24;
        yield break;
    }

    public void QuizASelected()
    {
        if (questionNum == 1) 
        {
            QuizNo();
        }
        else if(questionNum == 2)
        {
            QuizYes();
        }
        else if(questionNum == 3)
        {
            QuizNo();
        }
        else if(questionNum == 4)
        {
            QuizYes();
        }
        else if(questionNum == 5)
        {
            QuizNo();
        }
        else if(questionNum == 6)
        {
            QuizNo();
        }
        else if(questionNum == 7)
        {
            QuizNo();
        }
        else if(questionNum == 8)
        {
            QuizYes();
        }
        else if(questionNum == 9)
        {
            QuizNo();
        }
        else if(questionNum == 10)
        {
            QuizNo();
        }
        else if(questionNum == 11)
        {
            QuizYes();
        }
    }

    public void QuizBSelected()
    {
        if (questionNum == 1) 
        {
            QuizYes();
        }
        else if(questionNum == 2)
        {
            QuizNo();
        }
        else if(questionNum == 3)
        {
            QuizNo();
        }
        else if(questionNum == 4)
        {
            QuizNo();
        }
        else if(questionNum == 5)
        {
            QuizNo();
        }
        else if(questionNum == 6)
        {
            QuizNo();
        }
        else if(questionNum == 7)
        {
            QuizYes();
        }
        else if(questionNum == 8)
        {
            QuizNo();
        }
        else if(questionNum == 9)
        {
            QuizYes();
        }
        else if(questionNum == 10)
        {
            QuizYes();
        }
        else if(questionNum == 11)
        {
            QuizNo();
        }
    }

    public void QuizCSelected()
    {
        if (questionNum == 1) 
        {
            QuizNo();
        }
        else if(questionNum == 2)
        {
            QuizNo();
        }
        else if(questionNum == 3)
        {
            QuizNo();
        }
        else if(questionNum == 4)
        {
            QuizNo();
        }
        else if(questionNum == 5)
        {
            QuizNo();
        }
        else if(questionNum == 6)
        {
            QuizYes();
        }
        else if(questionNum == 7)
        {
            QuizNo();
        }
        else if(questionNum == 8)
        {
            QuizNo();
        }
        else if(questionNum == 9)
        {
            QuizNo();
        }
        else if(questionNum == 10)
        {
            QuizNo();
        }
        else if(questionNum == 11)
        {
            QuizNo();
        }
    }

    public void QuizDSelected()
    {
        if (questionNum == 1) 
        {
            QuizNo();
        }
        else if(questionNum == 2)
        {
            QuizNo();
        }
        else if(questionNum == 3)
        {
            QuizYes();
        }
        else if(questionNum == 4)
        {
            QuizNo();
        }
        else if(questionNum == 5)
        {
            QuizYes();
        }
        else if(questionNum == 6)
        {
            QuizNo();
        }
        else if(questionNum == 7)
        {
            QuizNo();
        }
        else if(questionNum == 8)
        {
            QuizNo();
        }
        else if(questionNum == 9)
        {
            QuizNo();
        }
        else if(questionNum == 10)
        {
            QuizNo();
        }
        else if(questionNum == 11)
        {
            QuizNo();
        }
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

        }
        else if (eventPos == 37)
        {

        }
        else if (eventPos == 38)
        {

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

    void ChangeQuizA(string newQuizA)
    {
        TMPro.TMP_Text qzAText = quizAText.GetComponent<TMPro.TMP_Text>();
        qzAText.text = newQuizA;
        quizA.SetActive(true);
        quizAText.SetActive(true);
    }

    void ChangeQuizB(string newQuizB)
    {
        TMPro.TMP_Text qzBText = quizBText.GetComponent<TMPro.TMP_Text>();
        qzBText.text = newQuizB;
        quizB.SetActive(true);
        quizBText.SetActive(true);
    }

    void ChangeQuizC(string newQuizC)
    {
        TMPro.TMP_Text qzCText = quizCText.GetComponent<TMPro.TMP_Text>();
        qzCText.text = newQuizC;
        quizC.SetActive(true);
        quizCText.SetActive(true);
    }

    void ChangeQuizD(string newQuizD)
    {
        TMPro.TMP_Text qzDText = quizDText.GetComponent<TMPro.TMP_Text>();
        qzDText.text = newQuizD;
        quizD.SetActive(true);
        quizDText.SetActive(true);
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

    void NoQuiz()
    {
        quizA.SetActive(false);
        quizAText.SetActive(false);
        quizB.SetActive(false);
        quizBText.SetActive(false);
        quizC.SetActive(false);
        quizCText.SetActive(false);
        quizD.SetActive(false);
        quizDText.SetActive(false);
        quizQuestion1.SetActive(false);
        quizQuestion2.SetActive(false);
        quizQuestion3.SetActive(false);
        quizQuestion4.SetActive(false);
        quizQuestion5.SetActive(false);
        quizQuestion6.SetActive(false);
        quizQuestion7.SetActive(false);
        quizQuestion8.SetActive(false);
        quizQuestion9.SetActive(false);
        quizQuestion10.SetActive(false);
        quizQuestion11.SetActive(false);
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
        emmaNuetral.SetActive(false);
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
        glassBreakWall.SetActive(false);
        timer.SetActive(false);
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

    IEnumerator Countdown(int totalSeconds)
    {
        timer.SetActive(true);
        int secondsRemaining = totalSeconds;

        while (secondsRemaining > 0)
        {
            int minutes = secondsRemaining / 60;
            int seconds = secondsRemaining % 60;
         timerText.text = $"{minutes:00}:{seconds:00}";
            yield return new WaitForSeconds(1f);
            secondsRemaining--;
        }
        timerText.text = "00:00";
        countdownRoutine = null;
        NextQuestion();
    }

    void SetTimer(int totalSeconds)
    {
        StopTimer();
        countdownRoutine = StartCoroutine(Countdown(totalSeconds));
    }

        void StopTimer()
    {
        if (countdownRoutine != null)
        {
            StopCoroutine(countdownRoutine);
            countdownRoutine = null;
        }
    }

    void NextQuestion()
    {
        timer.SetActive(false);
        NoQuiz();
        enableNext = false;
        quizBox.SetActive(true);

        if (questionNum < 11)
        {
           questionNum++;
           
            if (questionNum == 1)
            {
                SetTimer(120);
                quizQuestion1.SetActive(true);
                ChangeQuizA("1");
                ChangeQuizB("2"); //correct
                ChangeQuizC("3");
                ChangeQuizD("4");
            }
            else if (questionNum == 2)
            {
                SetTimer(100);
                quizQuestion2.SetActive(true);
                ChangeQuizA("84"); //correct
                ChangeQuizB("85");
                ChangeQuizC("86");
                ChangeQuizD("87");
            }
            else if (questionNum == 3)
            {
                SetTimer(90);
                quizQuestion3.SetActive(true);
                ChangeQuizA("7.0");
                ChangeQuizB("7.5");
                ChangeQuizC("8.0");
                ChangeQuizD("8.5"); //correct
            }
            else if (questionNum == 4)
            {
                SetTimer(80);
                quizQuestion4.SetActive(true);
                ChangeQuizA("Scalene Triangle"); //correct
                ChangeQuizB("Right Angle Triangle");
                ChangeQuizC("Isosceles Triangle");
                ChangeQuizD("Equalateral Triangle");
            }
            else if (questionNum == 5)
            {
                SetTimer(70);
                quizQuestion5.SetActive(true);
                ChangeQuizA("6");
                ChangeQuizB("8");
                ChangeQuizC("7");
                ChangeQuizD("5"); //correct
            }
            else if (questionNum == 6)
            {
                SetTimer(60);
                quizQuestion6.SetActive(true);
                ChangeQuizA("5");
                ChangeQuizB("7");
                ChangeQuizC("8"); //correct
                ChangeQuizD("6");
            }
            else if (questionNum == 7)
            {
                SetTimer(50);
                quizQuestion7.SetActive(true);
                ChangeQuizA("151");
                ChangeQuizB("147"); //correct
                ChangeQuizC("153");
                ChangeQuizD("149");
            }
            else if (questionNum == 8)
            {
                SetTimer(40);
                quizQuestion8.SetActive(true);
                ChangeQuizA("3(x-6)(x-7)(x+3)"); //correct
                ChangeQuizB("2(x-7)(x-3)(x+3)");
                ChangeQuizC("(x-6)(x-9)(x+7)");
                ChangeQuizD("9(x-3)(x-2)(x+7)");
            }
            else if (questionNum == 9)
            {
                SetTimer(30);
                quizQuestion9.SetActive(true);
                ChangeQuizA("a11");
                ChangeQuizB("a13");
                ChangeQuizC("a12"); //correct
                ChangeQuizD("a14");
            }
            else if (questionNum == 10)
            {
                SetTimer(20);
                quizQuestion10.SetActive(true);
                ChangeQuizA("1");
                ChangeQuizB("2");
                ChangeQuizC("3"); //correct
                ChangeQuizD("4");
            }
            else if (questionNum == 11)
            {
                SetTimer(10);
                quizQuestion11.SetActive(true);
                ChangeQuizA("-3");
                ChangeQuizB("-4"); //correct
                ChangeQuizC("-2");
                ChangeQuizD("-1");
            }
        }
        else
        {
            quizBox.SetActive(false);
            StartCoroutine(CheckAnswer());
        }
    }

    void QuizYes()
    {
        NextQuestion();
        quizCorrect.Play();
        questionCorrect++;
    }
    
    void QuizNo()
    {
        NextQuestion();
        quizWrong.Play();
    }

    IEnumerator CheckAnswer()
    {
        if (questionCorrect < 7)
        {
            Nothing();
            ChangeExpression(emmaDistorted);
            yield return Wait(3);
            fadeOut.SetActive(true);
            yield return Wait(2);
            SceneManager.LoadScene(1);
        }
    }
}
