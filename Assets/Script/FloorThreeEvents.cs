
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorThreeEvents : MonoBehaviour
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
    [SerializeField] GameObject elevator2;
    [SerializeField] GameObject livingRoom;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject grateClose2;
    [SerializeField] GameObject grate2;
    [SerializeField] GameObject grateOpen2;
    [SerializeField] GameObject lever;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject popUpBox2;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;
    [SerializeField] GameObject quizA;
    [SerializeField] GameObject quizAYes;
    [SerializeField] GameObject quizANo;
    [SerializeField] GameObject quizAText;
    [SerializeField] GameObject quizB;
    [SerializeField] GameObject quizBYes;
    [SerializeField] GameObject quizBNo;
    [SerializeField] GameObject quizBText;
    [SerializeField] GameObject quizC;
    [SerializeField] GameObject quizCYes;
    [SerializeField] GameObject quizCNo;
    [SerializeField] GameObject quizCText;
    [SerializeField] GameObject quizD;
    [SerializeField] GameObject quizDYes;
    [SerializeField] GameObject quizDNo;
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
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorNum2;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] GameObject timer;
    [SerializeField] GameObject bedRoom;
    [SerializeField] GameObject eyeOpen;
    [SerializeField] GameObject eyeClose;
    [SerializeField] GameObject eyeOpen1;
    [SerializeField] GameObject eyeOpen2;
    [SerializeField] GameObject eyeOpen3;
    [SerializeField] GameObject noClick;
    [SerializeField] GameObject badEnd;
    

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
        ChangeText("Dad, could you help me out? I’m a little confused.. It’s math.");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Let me see.");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        NoCharacters();
        NoText();
        NextQuestion();
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeExpression(emmaShocked);
        ChangeName("Emma");
        ChangeText("Thanks but, I don’t really understand…");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        eventPos = 0;
        NoCharacters();
        NoName();
        ChangeText("(Brandon suddenly feels frustrated, a wave of impatience washes over him. He is suddenly aware of the stuffy, hot suit he is wearing.)");
        yield return Wait(5);
        enableNext = false; 
        redFadeIn.SetActive(true);
        ChangeOptionA("\"Educate her\"");
        ChangeOptionB("\"Explain Again\"");
        yield break;
    }

    IEnumerator Event8()
    {
        ChangeExpression(emmaShocked);
        ChangeName("Emma");
        ChangeText("I’m sorry, but I really can’t get it.");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Then you should have paid attention in class.");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        ChangeExpression(emmaWorried);
        ChangeName("Emma");
        ChangeText("But..");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon starts feeling anger and frustration. He slaps her across the face.)");
        eventPos = 12;
        yield break;
    }

    IEnumerator Event12()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("Can’t you see I’m tired! Stop wasting my time!");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        ChangeExpression(emmaCrying);
        ChangeName("Emma");
        ChangeText("I’m sorry..");
        eventPos = 14;
        yield break;
    }

    IEnumerator Event14()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon is about to head to his room. Emma suddenly speaks again.)");
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        ChangeExpression(emmaFaceless);
        ChangeName("Emma");
        ChangeTextRed("You really are pathetic aren’t you.");
        glassBreakSound.Play();
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon suddenly feels pain on his right cheek. His eyes blur and theres heavy feeling in his chest. The feeling of fear clouds his brain.)");
        yield return Wait(5);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        eyeClose.SetActive(false);
        ChangeExpression(emmaFaceless);
        eyeOpen.SetActive(true);

        yield return Wait(1);

        eyeOpen.SetActive(false);
        ChangeText("(Brandon is confused, he has never felt like this before. He is left staring at a faceless Emma.)");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Whatever you’re doing, Stop!");
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        NoCharacters();
        elevator.SetActive(true);
        NoName();
        ChangeText("(The pain stops. Brandon returns to the elevator.)");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        ChangeExpression(emmaDistortedJump);
        grateClose.SetActive(true);
        grateSound.Play();

        yield return Wait(5);

        NoName();
        ChangeText("(When Brandon closes the doors Emma is standing outside. He can see her through the grid.)");
        eventPos = 39;
        yield break;
    }


    IEnumerator Event21()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon continues to explain each question one by one to Emma.)");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        ChangeExpression(emmaSmile);
        ChangeName("Emma");
        ChangeText("Is that it?");
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Yes.");
        eventPos = 24;
        yield break;
    }

    IEnumerator Event24()
    {
        ChangeExpression(emmaSmile);

        yield return Wait(3);

        NoName();
        ChangeText("(Emma doesn’t write in her book, she just stands up and smiles at Brandon. )");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        ChangeName("Emma");
        ChangeText("Thanks dad. That wasn’t so hard was it?");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What?");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon suddenly feels pain on his right cheek. His eyes blur and theres heavy feeling in his chest.)");
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
        ChangeText("(The feeling of fear clouds his brain. Brandon is confused, he has never felt like this before.)");
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        ChangeExpression(emmaFaceless);
        NoName();
        ChangeText("(Brandon is left staring at a faceless Emma.)");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        ChangeName("Emma");
        ChangeText("You feel that? That is how you would’ve reacted.");
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        ChangeExpression(emmaFaceless);
        NoName();
        ChangeText("Brandon is left staring at a faceless Emma.");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText(". .");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        ChangeExpression(emmaFaceless);
        ChangeName("Emma");
        ChangeText("Thats how it feels. Father.");
        eyeClose.SetActive(true);

        yield return Wait(1);

        eyeClose.SetActive(false);
        ChangeExpression(emmaDistorted);
        eyeOpen.SetActive(true);

        yield return Wait(1);

        eyeOpen.SetActive(false);
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        ChangeExpression(emmaFaceless);
        NoName();
        ChangeText("Brandon is left staring at a faceless Emma.");
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon is left standing alone, not knowing when Emma dissapeared.)");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
    {
        elevator2.SetActive(true);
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
        grateSound.Play();

        yield return Wait(5);

        fadeIn.SetActive(false);
        eventPos = 38;
        yield break;
    }

    IEnumerator Event38()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever.)");
        popUpBox2.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();

        yield return Wait(11);

        lever.SetActive(false);
        popUpBox2.SetActive(false);
        eventPos = 39;
        yield break;
    }

    IEnumerator Event39()
    {
        NoText();
        floorNum2.SetActive(true);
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

    public void QuizASelected()
    {
        noClick.SetActive(true);
        StopTimer();
        if (questionNum == 1)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(QuizYesA());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(QuizYesA());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(QuizYesA());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(QuizNoA());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(QuizNoA());
        }
    }

    public void QuizBSelected()
    {
        noClick.SetActive(true);
        StopTimer();
        if (questionNum == 1)
        {
            StartCoroutine(QuizYesB());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(QuizYesB());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(QuizNoB());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(QuizYesB());
        }
    }

    public void QuizCSelected()
    {
        noClick.SetActive(true);
        StopTimer();
        if (questionNum == 1)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(QuizYesC());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(QuizNoC());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(QuizYesC());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(QuizYesC());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(QuizNoC());
        }
    }

    public void QuizDSelected()
    {
        noClick.SetActive(true);
        StopTimer();
        if (questionNum == 1)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(QuizYesD());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(QuizYesD());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(QuizNoD());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(QuizNoD());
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
        elevator2.SetActive(false);
        livingRoom.SetActive(false);
        grateClose.SetActive(false);
        grate.SetActive(false);
        grateOpen.SetActive(false);
        grateClose2.SetActive(false);
        grate2.SetActive(false);
        grateOpen2.SetActive(false);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        popUpBox2.SetActive(false);
        optionA.SetActive(false);
        optionAText.SetActive(false);
        optionB.SetActive(false);
        optionBText.SetActive(false);
        quizA.SetActive(false);
        quizAYes.SetActive(false);
        quizANo.SetActive(false);
        quizAText.SetActive(false);
        quizB.SetActive(false);
        quizBYes.SetActive(false);
        quizBNo.SetActive(false);
        quizBText.SetActive(false);
        quizC.SetActive(false);
        quizCYes.SetActive(false);
        quizCNo.SetActive(false);
        quizCText.SetActive(false);
        quizD.SetActive(false);
        quizDYes.SetActive(false);
        quizDNo.SetActive(false);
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
        floorNum.SetActive(false);
        floorNum2.SetActive(false);
        floorText.SetActive(false);
        redFadeIn.SetActive(false);
        timer.SetActive(false);
        bedRoom.SetActive(false);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(false);
        eyeOpen1.SetActive(false);
        eyeOpen2.SetActive(false);
        eyeOpen3.SetActive(false);
        noClick.SetActive(false);
        badEnd.SetActive(false);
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
        EventSystem.current.SetSelectedGameObject(null); 
        timer.SetActive(false);
        NoQuiz();
        enableNext = false;
        noClick.SetActive(false);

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
            StopTimer(); 
            timer.SetActive(false);
            StartCoroutine(CheckAnswer());
        }
    }

    IEnumerator QuizYesA()
    {
        quizA.SetActive(false);
        quizAYes.SetActive(true);
        yield return Wait(2);
        quizA.SetActive(true);
        quizAYes.SetActive(false);
        NextQuestion();
        quizCorrect.Play();
        questionCorrect++;
    }

    IEnumerator QuizYesB()
    {
        quizB.SetActive(false);
        quizBYes.SetActive(true);
        yield return Wait(2);
        quizB.SetActive(true);
        quizBYes.SetActive(false);
        NextQuestion();
        quizCorrect.Play();
        questionCorrect++;
    }

    IEnumerator QuizYesC()
    {
        quizC.SetActive(false);
        quizCYes.SetActive(true);
        yield return Wait(2);
        quizC.SetActive(true);
        quizCYes.SetActive(false);
        NextQuestion();
        quizCorrect.Play();
        questionCorrect++;
    }

    IEnumerator QuizYesD()
    {
        quizD.SetActive(false);
        quizDYes.SetActive(true);
        yield return Wait(2);
        quizD.SetActive(true);
        quizDYes.SetActive(false);
        NextQuestion();
        quizCorrect.Play();
        questionCorrect++;
    }

    IEnumerator QuizNoA()
    {
        quizA.SetActive(false);
        quizANo.SetActive(true);
        yield return Wait(2);
        quizA.SetActive(true);
        quizANo.SetActive(false);
        NextQuestion();
        quizWrong.Play();
    }
    
    IEnumerator QuizNoB()
    {
        quizB.SetActive(false);
        quizBNo.SetActive(true);
        yield return Wait(2);
        quizB.SetActive(true);
        quizBNo.SetActive(false);
        NextQuestion();
        quizWrong.Play();
    }

    IEnumerator QuizNoC()
    {
        quizC.SetActive(false);
        quizCNo.SetActive(true);
        yield return Wait(2);
        quizC.SetActive(true);
        quizCNo.SetActive(false);
        NextQuestion();
        quizWrong.Play();
    }

    IEnumerator QuizNoD()
    {
        quizD.SetActive(false);
        quizDNo.SetActive(true);
        yield return Wait(2);
        quizD.SetActive(true);
        quizDNo.SetActive(false);
        NextQuestion();
        quizWrong.Play();
    }

    IEnumerator CheckAnswer()
    {
        if (questionCorrect < 7)
        {
            Nothing();
            ChangeExpression(emmaDistortedJump);
            ChangeName("Emma");
            ChangeTextRed("You Fall!");
            yield return Wait(3);
            fadeOut.SetActive(true);
            yield return Wait(2);
            fadeOut.SetActive(false);
            badEnd.SetActive(true);
            yield return Wait(3);
            fadeOut.SetActive(true);
            yield return Wait(2);
            SceneManager.LoadScene(1);
        }
        else
        {
            NoQuiz();
            timer.SetActive(false);
            ChangeExpression(emmaDistortedJump);
            ChangeName("Emma");
            ChangeTextRed("You Pass!");
            enableNext = true;
            eventPos = 6;
        }
    }
}