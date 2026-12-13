/* using System.Collections;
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
    [SerializeField] GameObject brandonImpulsive;
    [SerializeField] GameObject brandonAngry;
    [SerializeField] GameObject brandonViolent;
    [SerializeField] GameObject brandonPassiveAggressive;
    [SerializeField] GameObject brandonUnpredictable;
    [SerializeField] GameObject johnnyShy;
    [SerializeField] GameObject johnnyWithdrawn;
    [SerializeField] GameObject johnnyFearful;
    [SerializeField] GameObject johnnySad;
    [SerializeField] GameObject johnnyPanicked;
    [SerializeField] GameObject tommySelfless;
    [SerializeField] GameObject tommyPity;
    [SerializeField] GameObject tommyAngered;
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
        ChangeText("Floor 9");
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
        ChangeExpression(johnnyPanicked);
        ChangeName("Johnny");
        ChangeText("Dad!");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s eyes lock onto his three children. They stood together, waiting for him. Tommy was in front of the other two, protecting them like always, protecting them from him.)");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("You look tired.");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("What are you doing back so early?");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        ChangeExpression(brandon);
        ChangeName("Brandom");
        ChangeText("Early?");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        ChangeExpression(tommyNuetral);
        ChangeName("Tommy");
        ChangeText("Don’t you have work?");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon remembers. This was the day before. Before he was stuck in this hell of an elevator. He had returned home from a sharp pain in his shoulder and abdomen. He grumbled on and on about needing to rest. Brandon remembers that day. Before this, he went home and Lisa wasn’t there. Only them. ");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeTextRed("Yea but…");
        eventPos = 11;
        yield break;
    }

        IEnumerator Event11()
    {
        eventPos = 0;
        NoCharacters();
        NoName();
        ChangeText("(Brandon suddenly feels frustrated, a wave of impatience washes over him. He is suddenly aware of the stuffy, hot suit he is wearing.)");
        yield return Wait(5);
        enableNext = false; 
        redFadeIn.SetActive(true);
        ChangeOptionA("\"“Something came up”\"");
        ChangeOptionB("\"“Don’t worry about it”\"");
        yield break;
    }

# Option A Sequence from here on out.

    public void OptionASelected()
    {
        NoOption();
        redFadeIn.SetActive(false);
        lisaShocked.SetActive(false);
        StartCoroutine(EventA());
    }

    IEnumerator Event12()
    {
        ChangeExpression(tommySmile);
        ChangeName("Tommy");
        ChangeText("Really?");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        ChangeExpression(Brandom);
        ChangeName("Brandom");
        ChangeText("Yea, but it’s probably nothing.");
        eventPos = 14;
        yield break;
    }

    IEnumerator Event14()
    {
        ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeText("Did you get fired again?");
        eventPos = 15;
        yield break;
    }

   IEnumerator Event15()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon feels the heat creep up his neck. Anger fills his body. Tommy flinches under his gaze.");
        eventPos = 16;
        yield break;

    }

    IEnumerator Event16()
    {
          ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Do not talk to me that way.");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon’s vision gets blurred. He doesn’t know when the belt got into his hand. His mind doesn’t remember doing it, but his body does. ");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
       NoCharacters();
        ChangeName("");
        ChangeText("Tommy was on the floor. Brandon’s arm is tired. The Sun had set. Emma and Johnny were hiding. Tommy told them to.");
        eventPos = 19;
        yield break; 
    }

    IEnumerator Event19()
    {
       ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeText("…I’m sorry…");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
          NoCharacters();
        ChangeName("");
        ChangeText("Brandon yells, in a voice all too familiar. Lisa returns home. The next moments become a blur.");
eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
         NoCharacters();
        ChangeName("");
        ChangeText("Soon Brandon is standing alone when the elevator dings.");
        eventPos = 22;
        yield break;
    }

#Option B from here on out.

    IEnumerator Event22()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("It’s nothing");
         eventPos = 23;
        yield break;
    }
 
    IEnumerator Event23()
    {
        ChangeExpression(tommy);
        ChangeName("Tommy");
        ChangeText("Really? Did you get fired again?");
        eventPos = 24;
        yield break;
    }

#Fade Lisa Out b4 next scene (show lisa disappeared)

    IEnumerator Event24()
    {
       ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Excuse me?");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
         NoCharacters();
        ChangeName("");
        ChangeText("Brandon feels the heat creep up his neck. Anger fills his body. Tommy flinches under his gaze.");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
       {
       ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What are you trying to say?");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
       NoCharacters();
        ChangeName("");
        ChangeText("Brandon’s vision gets blurred. He doesn’t know when the belt got into his hand. His mind doesn’t remember doing it, but his body does.");
        eventPos = 28;
        yield break;
    }

    IEnumerator Event28()
    {
          NoCharacters();
        ChangeName("");
        ChangeText("Brandon tried his best, to stop his swings, he used all his strength, but his body refused to obey.");
eventPos = 29
        yield break;
    }

    IEnumerator Event29()
    {
           NoCharacters();
        ChangeName("");
        ChangeText("Tommy was on the floor. Brandon’s arm is tired. The Sun had set. Emma and Johnny were hiding. Tommy told them to.");
       eventPos = 30
        yield break;
    }

    IEnumerator Event30()
    {
         ChangeExpression(tommyAbused);
        ChangeName("Tommy");
        ChangeText("…I’m sorry…");
eventPos = 31
  yield break;
    }

    IEnumerator Event31()
    {
          ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Wait no, it’s not-");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("Brandon is cut off by himself. Brandon yells, in a voice all too familiar. Lisa returns home.");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
       NoCharacters();
        ChangeName("");
        ChangeText("The next moments become a blur. Soon Brandon is standing alone when the elevator dings.");
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
       ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
        eventPos = 35;
        yield break;
    }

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
        ChangeName("Elevator");
           ChangeText("Crank to the next floor");
        eventPos = 37;
        yield break;
    }

*/