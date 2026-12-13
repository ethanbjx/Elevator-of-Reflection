using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorSixEvents : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject johnnyCrying;
    [SerializeField] GameObject johnnySmile;
    [SerializeField] GameObject johnnyFaceless;
    [SerializeField] GameObject johnnyDistorted;
    [SerializeField] GameObject johnnyNuetral;
    [SerializeField] GameObject johnnyMouthless;
    [SerializeField] GameObject johnnyDistortedJump;
    [SerializeField] GameObject brandon;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject elevator2;
    [SerializeField] GameObject livingRoom;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grateClose2;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject lever;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject popUpBox2;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;
    [SerializeField] GameObject blockOptionStar;
    [SerializeField] GameObject blockOptionCircle;
    [SerializeField] GameObject blockOptionSquare;
    [SerializeField] GameObject blockOptionHeart;
    [SerializeField] GameObject blockOptionTriangle;
    [SerializeField] GameObject blockOptionRectangle;
    [SerializeField] GameObject blockOptionSemiCircle;
    [SerializeField] GameObject blockStarYes;
    [SerializeField] GameObject blockStarNo;
    [SerializeField] GameObject blockCircleYes;
    [SerializeField] GameObject blockCircleNo;
    [SerializeField] GameObject blockSquareYes;
    [SerializeField] GameObject blockSquareNo;
    [SerializeField] GameObject blockHeartYes;
    [SerializeField] GameObject blockHeartNo;
    [SerializeField] GameObject blockTriangleYes;
    [SerializeField] GameObject blockTriangleNo;
    [SerializeField] GameObject blockRectangleYes;
    [SerializeField] GameObject blockRectangleNo;
    [SerializeField] GameObject blockSemiCircleYes;
    [SerializeField] GameObject blockSemiCircleNo;
    [SerializeField] GameObject blockHole1;
    [SerializeField] GameObject blockHole2;
    [SerializeField] GameObject blockHole3;
    [SerializeField] GameObject blockHole4;
    [SerializeField] GameObject blockQuestion1;
    [SerializeField] GameObject blockQuestion2;
    [SerializeField] GameObject blockQuestion3;
    [SerializeField] GameObject blockQuestion4;
    [SerializeField] GameObject blockQuestion5;
    [SerializeField] GameObject blockQuestion6;
    [SerializeField] GameObject blockQuestion7;
    [SerializeField] GameObject blockQuestion8;
    [SerializeField] GameObject blockQuestion9;
    [SerializeField] GameObject blockQuestion10;
    [SerializeField] GameObject blockQuestion11;
    [SerializeField] GameObject floorNum;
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
    [SerializeField] GameObject crayonDrawing;
    [SerializeField] GameObject crayonDrawingBroken;
    [SerializeField] GameObject badEnd;
    [SerializeField] GameObject hiddenAchievement;

    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource suitcaseSlam;
    [SerializeField] AudioSource glassBreakSound;
    [SerializeField] AudioSource ding;
    [SerializeField] AudioSource grateSoundClose;
    [SerializeField] AudioSource grateSoundOpen;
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
    [SerializeField] int squareCount = 0;
    [SerializeField] bool enableNext = true;
    [SerializeField] bool option = false;

    private Coroutine countdownRoutine;
    private TMPro.TMP_Text timerText;

    void Awake()
    {
        timerText = timer.GetComponent<TMPro.TMP_Text>();
    }

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 7);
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
        ChangeText("Floor 6");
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
        arrow.SetActive(true);
        grateOpen.SetActive(false);
        eventPos = 3;
        yield break;
    }

    IEnumerator Event3()
    {
        elevator.SetActive(false);
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("…you’re home!");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What are you doing.");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Mom got me these blocks, do you wanna play?");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("No Johnny, I’m tired.");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Five minutes. Please?");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon stares at the blocks all over the floor, and at his son. There were some crayons nearby, a drawing hidden under a pile of knocked over playing blocks.)");
        eventPos = 9;
        yield break;
    }
    
    IEnumerator Event9()
    {
        NoText();
        popUpBox.SetActive(true);
        crayonDrawing.SetActive(true);
        yield return Wait(3);
        NoName();
        ChangeText("(It was a picture of the family. They were all stickmen, standing on top of a grass meadow. The tiny sun in the corner was the only thing smiling.)");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        ChangeText("(Brandon was holding a belt. He was smiling. The rest of his family, they weren’t.)");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        eventPos = 0;
        popUpBox.SetActive(false);
        crayonDrawing.SetActive(false);
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Can you play with me?");
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        enableNext = false;
        ChangeOptionA("\"Where is your mom?\"");
        ChangeOptionB("\"Ask your sister.\"");
        yield break;
    }

    IEnumerator Event12()
    {

        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Outside, with Tommy.");
        eventPos = 13;
        yield break; 
    }

    IEnumerator Event13()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Then play by yourself.");
        eventPos = 14;
        yield break;
    }

    IEnumerator Event14()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon begins to walk away, Johnny sniffles. He was holding onto Brandon’s ankle.)");
        eventPos = 15;
        yield break; 
    }

    IEnumerator Event15()
    {
        ChangeExpression(johnnyDistorted);
        ChangeName("Johnny");
        ChangeTextRed("Please? Just a while..");
        eventPos = 16;
        yield break;
    }
    
    IEnumerator Event16()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I said I’m tired, Johnny. Get off.");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("But no one plays with me. Can you-");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Oh my god Johnny! Your father is tired! Can’t you be a better considerate bot and let me rest!");
        eventPos = 19;
        yield break;
    }

    IEnumerator Event19()
    {
        ChangeExpression(johnnyCrying);
        ChangeName("Johnny");
        ChangeText("But..");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Stop. Do not cry.");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s chest feels heavy. Fear once again settles in his chest. The thump of heartbeat is loud in his ears.)");
        eventPos = 22;
        yield break; 
    }

    IEnumerator Event22()
    {
        ChangeExpression(johnnyCrying);
        NoName();
        ChangeText("(Johnny cries harder.)");
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("FINE. Let’s play.");
        eventPos = 0;
        yield return Wait(2);
        NextBlock();
        yield break;
    }

    IEnumerator Event24()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon kicks down the tower of blocks, one of them hits Johnny. The sound of his crying gets louder and louder, Brandon gets a terrifyingly painful headache.)");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("STOP! STOP!!");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon blacks out from the pain.)");
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        NoText();
        eyeClose.SetActive(false);
        ChangeExpression(johnnyCrying);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(johnnySmile);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(johnnyDistorted);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        NoName();
        ChangeText("(Johnny is crying, suddenly stopping and stares at Brandon. Johnny smiles — his smile slowly turning into an uncanny grin.)");
        yield return Wait(10);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
        eyeClose.SetActive(false);
        popUpBox2.SetActive(true);
        NoText();
        NoCharacters();
        crayonDrawingBroken.SetActive(true);
        elevator2.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(4);
        eyeOpen.SetActive(false);
        NoCharacters();
        NoName();
        ChangeText("(Brandon blacks out, and wakes up in the elevator. His head hurts, the crayon drawing is in his hand.)");
        eventPos = 43;
        yield break;
    }   

    IEnumerator Event29()
    {
        popUpBox.SetActive(false);
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Ask your sister.");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Emma’s doing homework. Mom and Tommy went out to get vegetables.");
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Then play by yourself!");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("But..");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon feels fear settling in again. Theres a sting in his eye. Johnny starts to cry.)");
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Oh for the love of..!");
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
    {
        ChangeExpression(johnnyCrying);
        NoName();
        ChangeText("(Johnny cries and sniffles, tears flowing endlessly. Brandon stares at the crying toddler, his heart feels heavier and heavier.)");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Fine!");
        eventPos = 37;
        yield break;
    }

    IEnumerator Event37()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon sits down reluctantly, Johnny stops mid wail and stares at his father. The feeling in Brandon’s chest stops, he is left staring at Johnny.)");
        eventPos = 38;
        yield break;
    }

    IEnumerator Event38()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Well? Are we going to play or not?");
        eventPos = 39;
        yield break;
    }

    IEnumerator Event39()
    {
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Ok.");
        NextBlock();
        eventPos = 0;
        yield break;
    }

    IEnumerator Event40()
    {
        ChangeExpression(johnnySmile);
        NoName();
        ChangeText("(Johnny happily picks up a block. Brandon was about to do the same when Johnny suddenly threw the brick at him.)");
        eventPos = 41;
        yield break;
    }

    IEnumerator Event41()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("!!!");
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 42;
        yield break;
    }

    IEnumerator Event42()
    {
        eyeClose.SetActive(false);
        NoText();
        popUpBox2.SetActive(true);
        crayonDrawing.SetActive(true);
        elevator2.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(4);
        eyeOpen.SetActive(false);
        NoCharacters();
        NoName();
        ChangeText("(Brandon blacks out, and wakes up in the elevator. His head hurts, the crayon drawing is in his hand.)");
        eventPos = 43;
        yield break;
    }


    IEnumerator Event43()
    {
        popUpBox2.SetActive(false);
        crayonDrawing.SetActive(false);
        crayonDrawingBroken.SetActive(false);
        grateClose2.SetActive(true);
        grateSoundClose.Play();
        yield return Wait(5);
        ChangeText("(Brandon crank the elevator rapidly using the lever.)");
        popUpBox2.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();
        yield return Wait(11);
        lever.SetActive(false);
        popUpBox2.SetActive(false);
        eventPos = 44;
        yield break;
    }

    IEnumerator Event44()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 45;
        yield break;
    }

    IEnumerator Event45()
    {
        floorText.SetActive(false);
        fadeOut.SetActive(true);

        yield return Wait(3);

        SceneManager.LoadScene(9);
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
        ChangeText("Where’s mom?");
        MinusKarma();
        eventPos = 12;
        option = true;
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
        ChangeText("Ask Emma, I’m too tired to play.");
        AddKarma();
        eventPos = 29;
        option = false;
        enableNext = true;
        yield break;
    }

    public void StarSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(StarYes());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(StarNo());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(StarNo());
        }
    }

    public void CircleSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(CircleYes());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(CircleNo());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(CircleYes());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(CircleNo());
        }
    }

    public void SquareSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(SquareYes());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(SquareYes());
        }
    }

    public void HeartSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(HeartYes());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(HeartNo());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(HeartNo());
        }
    }

    public void TriangleSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(TriangleYes());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(TriangleNo());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(TriangleNo());
        }
    }

    public void RectangleSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(RectangleYes());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(RectangleYes());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(RectangleNo());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(RectangleNo());
        }
    }

    public void SemiCircleSelected()
    {
        noClick.SetActive(true);
        StopTimer();

        if (questionNum == 1)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 2)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 3)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 4)
        {
            StartCoroutine(SemiCircleYes());
        }
        else if (questionNum == 5)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 6)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 7)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 8)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 9)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 10)
        {
            StartCoroutine(SemiCircleNo());
        }
        else if (questionNum == 11)
        {
            StartCoroutine(SemiCircleNo());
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
        else if (eventPos == 41)
        {
            StartCoroutine(Event41());
        }
        else if (eventPos == 42)
        {
            StartCoroutine(Event42());
        }
        else if (eventPos == 43)
        {
            StartCoroutine(Event43());
        }
        else if (eventPos == 44)
        {
            StartCoroutine(Event44());
        }
        else if (eventPos == 45)
        {
            StartCoroutine(Event45());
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
        johnnyCrying.SetActive(false);
        johnnySmile.SetActive(false);
        johnnyFaceless.SetActive(false);
        johnnyDistorted.SetActive(false);
        johnnyNuetral.SetActive(false);
        johnnyMouthless.SetActive(false);
        johnnyDistortedJump.SetActive(false);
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

    void NoName()
    {
        charBubble.SetActive(false);
        charName.SetActive(false);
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
        blockStarYes.SetActive(false);
        blockStarNo.SetActive(false);
        blockCircleYes.SetActive(false);
        blockCircleNo.SetActive(false);
        blockSquareYes.SetActive(false);
        blockSquareNo.SetActive(false);
        blockHeartYes.SetActive(false);
        blockHeartNo.SetActive(false);
        blockTriangleYes.SetActive(false);
        blockTriangleNo.SetActive(false);
        blockRectangleYes.SetActive(false);
        blockRectangleNo.SetActive(false);
        blockSemiCircleYes.SetActive(false);
        blockSemiCircleNo.SetActive(false);
        blockOptionStar.SetActive(false);
        blockOptionCircle.SetActive(false);
        blockOptionSquare.SetActive(false);
        blockOptionHeart.SetActive(false);
        blockOptionTriangle.SetActive(false);
        blockOptionRectangle.SetActive(false);
        blockOptionSemiCircle.SetActive(false);
        blockHole1.SetActive(false);
        blockHole2.SetActive(false);
        blockHole3.SetActive(false);
        blockHole4.SetActive(false);
        blockQuestion1.SetActive(false);
        blockQuestion2.SetActive(false);
        blockQuestion3.SetActive(false);
        blockQuestion4.SetActive(false);
        blockQuestion5.SetActive(false);
        blockQuestion6.SetActive(false);
        blockQuestion7.SetActive(false);
        blockQuestion8.SetActive(false);
        blockQuestion9.SetActive(false);
        blockQuestion10.SetActive(false);
        blockQuestion11.SetActive(false);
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
        johnnyCrying.SetActive(false);
        johnnySmile.SetActive(false);
        johnnyFaceless.SetActive(false);
        johnnyDistorted.SetActive(false);
        johnnyNuetral.SetActive(false);
        johnnyMouthless.SetActive(false);
        johnnyDistortedJump.SetActive(false);
        brandon.SetActive(false);
        mainTextObject.SetActive(false);
        elevator.SetActive(false);
        elevator2.SetActive(false);
        livingRoom.SetActive(false);
        grateClose.SetActive(false);
        grateClose2.SetActive(false);
        grate.SetActive(false);
        grateOpen.SetActive(false);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        popUpBox2.SetActive(false);
        optionA.SetActive(false);
        optionAText.SetActive(false);
        optionB.SetActive(false);
        optionBText.SetActive(false);
        blockOptionStar.SetActive(false);
        blockOptionCircle.SetActive(false);
        blockOptionSquare.SetActive(false);
        blockOptionHeart.SetActive(false);
        blockOptionTriangle.SetActive(false);
        blockOptionRectangle.SetActive(false);
        blockOptionSemiCircle.SetActive(false);
        blockStarYes.SetActive(false);
        blockStarNo.SetActive(false);
        blockCircleYes.SetActive(false);
        blockCircleNo.SetActive(false);
        blockSquareYes.SetActive(false);
        blockSquareNo.SetActive(false);
        blockHeartYes.SetActive(false);
        blockHeartNo.SetActive(false);
        blockTriangleYes.SetActive(false);
        blockTriangleNo.SetActive(false);
        blockRectangleYes.SetActive(false);
        blockRectangleNo.SetActive(false);
        blockSemiCircleYes.SetActive(false);
        blockSemiCircleNo.SetActive(false);
        blockHole1.SetActive(false);
        blockHole2.SetActive(false);
        blockHole3.SetActive(false);
        blockHole4.SetActive(false);
        blockQuestion1.SetActive(false);
        blockQuestion2.SetActive(false);
        blockQuestion3.SetActive(false);
        blockQuestion4.SetActive(false);
        blockQuestion5.SetActive(false);
        blockQuestion6.SetActive(false);
        blockQuestion7.SetActive(false);
        blockQuestion8.SetActive(false);
        blockQuestion9.SetActive(false);
        blockQuestion10.SetActive(false);
        blockQuestion11.SetActive(false);
        floorNum.SetActive(false);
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
        crayonDrawing.SetActive(false);
        crayonDrawingBroken.SetActive(false);
        badEnd.SetActive(false);
        hiddenAchievement.SetActive(false);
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
            int seconds = secondsRemaining;
            timerText.text = $"{seconds:00}";
            yield return new WaitForSeconds(1f);
            secondsRemaining--;
        }

        timerText.text = "00";
        countdownRoutine = null;
        NextBlock();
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

    void ShowBlock()
    {
        blockStarYes.SetActive(false);
        blockStarNo.SetActive(false);
        blockCircleYes.SetActive(false);
        blockCircleNo.SetActive(false);
        blockSquareYes.SetActive(false);
        blockSquareNo.SetActive(false);
        blockHeartYes.SetActive(false);
        blockHeartNo.SetActive(false);
        blockTriangleYes.SetActive(false);
        blockTriangleNo.SetActive(false);
        blockRectangleYes.SetActive(false);
        blockRectangleNo.SetActive(false);
        blockSemiCircleYes.SetActive(false);
        blockSemiCircleNo.SetActive(false);
        blockOptionStar.SetActive(true);
        blockOptionCircle.SetActive(true);
        blockOptionSquare.SetActive(true);
        blockOptionHeart.SetActive(true);
        blockOptionTriangle.SetActive(true);
        blockOptionRectangle.SetActive(true);
        blockOptionSemiCircle.SetActive(true);
    }

    void NoBlock()
    {
        blockOptionStar.SetActive(false);
        blockOptionCircle.SetActive(false);
        blockOptionSquare.SetActive(false);
        blockOptionHeart.SetActive(false);
        blockOptionTriangle.SetActive(false);
        blockOptionRectangle.SetActive(false);
        blockOptionSemiCircle.SetActive(false);
    }

    void NextBlock()
    {
        NoText();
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
                blockHole1.SetActive(true);
                SetTimer(12);
                blockQuestion1.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 2)
            {
                blockHole1.SetActive(true);
                SetTimer(11);
                blockQuestion2.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 3)
            {
                blockHole1.SetActive(true);
                SetTimer(10);
                blockQuestion3.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 4)
            {
                blockHole2.SetActive(true);
                SetTimer(9);
                blockQuestion4.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 5)
            {
                blockHole2.SetActive(true);
                SetTimer(8);
                blockQuestion5.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 6)
            {
                blockHole2.SetActive(true);
                SetTimer(7);
                blockQuestion6.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 7)
            {
                blockHole3.SetActive(true);
                SetTimer(6);
                blockQuestion7.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 8)
            {
                blockHole3.SetActive(true);
                SetTimer(5);
                blockQuestion8.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 9)
            {
                blockHole3.SetActive(true);
                redFadeIn.SetActive(true);
                SetTimer(4);
                blockQuestion9.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 10)
            {
                blockHole4.SetActive(true);
                SetTimer(3);
                blockQuestion10.SetActive(true);
                ShowBlock();
            }
            else if (questionNum == 11)
            {
                blockHole4.SetActive(true);
                SetTimer(2);
                blockQuestion11.SetActive(true);
                ShowBlock();
            }
        }
        else
        {
            StopTimer();
            redFadeIn.SetActive(false);; 
            timer.SetActive(false);
            StartCoroutine(CheckAnswer());
        }
    }

    IEnumerator StarYes()
    {
        blockOptionStar.SetActive(false);
        blockStarYes.SetActive(true);
        yield return Wait(2);
        blockOptionStar.SetActive(true);
        blockStarYes.SetActive(false);
        questionCorrect++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator StarNo()
    {
        blockOptionStar.SetActive(false);
        blockStarNo.SetActive(true);
        yield return Wait(2);
        blockOptionStar.SetActive(true);
        blockStarNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator CircleYes()
    {
        blockOptionCircle.SetActive(false);
        blockCircleYes.SetActive(true);
        yield return Wait(2);
        blockOptionCircle.SetActive(true);
        blockCircleYes.SetActive(false);
        questionCorrect++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator CircleNo()
    {
        blockOptionCircle.SetActive(false);
        blockCircleNo.SetActive(true);
        yield return Wait(2);
        blockOptionCircle.SetActive(true);
        blockCircleNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator SquareYes()
    {
        blockOptionSquare.SetActive(false);
        blockSquareYes.SetActive(true);
        yield return Wait(2);
        blockOptionSquare.SetActive(true);
        blockSquareYes.SetActive(false);
        questionCorrect++;
        squareCount++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator SquareNo()
    {
        blockOptionSquare.SetActive(false);
        blockSquareNo.SetActive(true);
        yield return Wait(2);
        blockOptionSquare.SetActive(true);
        blockSquareNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator HeartYes()
    {
        blockOptionHeart.SetActive(false);
        blockHeartYes.SetActive(true);
        yield return Wait(2);
        blockOptionHeart.SetActive(true);
        blockHeartYes.SetActive(false);
        questionCorrect++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator HeartNo()
    {
        blockOptionHeart.SetActive(false);
        blockHeartNo.SetActive(true);
        yield return Wait(2);
        blockOptionHeart.SetActive(true);
        blockHeartNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator TriangleYes()
    {
        blockOptionTriangle.SetActive(false);
        blockTriangleYes.SetActive(true);
        yield return Wait(2);
        blockOptionTriangle.SetActive(true);
        blockTriangleYes.SetActive(false);
        questionCorrect++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator TriangleNo()
    {
        blockOptionTriangle.SetActive(false);
        blockTriangleNo.SetActive(true);
        yield return Wait(2);
        blockOptionTriangle.SetActive(true);
        blockTriangleNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator RectangleYes()
    {
        blockOptionRectangle.SetActive(false);
        blockRectangleYes.SetActive(true);
        yield return Wait(2);
        blockOptionRectangle.SetActive(true);
        blockRectangleYes.SetActive(false);
        questionCorrect++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator RectangleNo()
    {
        blockOptionRectangle.SetActive(false);
        blockRectangleNo.SetActive(true);
        yield return Wait(2);
        blockOptionRectangle.SetActive(true);
        blockRectangleNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator SemiCircleYes()
    {
        blockOptionSemiCircle.SetActive(false);
        blockSemiCircleYes.SetActive(true);
        yield return Wait(2);
        blockOptionSemiCircle.SetActive(true);
        blockSemiCircleYes.SetActive(false);
        questionCorrect++;
        NextBlock();
        quizCorrect.Play();
    }

    IEnumerator SemiCircleNo()
    {
        blockOptionSemiCircle.SetActive(false);
        blockSemiCircleNo.SetActive(true);
        yield return Wait(2);
        blockOptionSemiCircle.SetActive(true);
        blockSemiCircleNo.SetActive(false);
        NextBlock();
        quizWrong.Play();
    }

    IEnumerator CheckAnswer()
    {
        if (questionCorrect < 9)
        {
            Nothing();
            ChangeExpression(johnnyDistortedJump);
            ChangeName("Johnny");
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
            ChangeExpression(johnnyDistortedJump);
            ChangeName("Johnny");
            ChangeTextRed("You Pass!");
            if (squareCount == 11)
            {
                hiddenAchievement.SetActive(true);
            }
            if (option)
            {
                enableNext = true;
                eventPos = 24;
            }
            else
            {
                enableNext = true;
                eventPos = 40;
            }
        }
    }
} 