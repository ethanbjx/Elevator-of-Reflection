
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorSevenEvents : MonoBehaviour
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
    [SerializeField] GameObject black;

    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource grateSoundClose;
    [SerializeField] AudioSource grateSoundOpen;
    [SerializeField] AudioSource tunder;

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
        ChangeText("Floor 7");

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
        ChangeText("(The door opens, it’s dark. Brandon is back in the living room. Brandon looks at the time, 4:36 am.)");
        eventPos = 4;
        yield break;
    }

    IEnumerator Event4()
    {
        ChangeText("(He was out drinking again, his breath smells like alcohol and his clothes soaked.)");
        eventPos = 5;
        yield break;
    }

    IEnumerator Event5()
    {
        ChangeText("(Brandon hiccups.)");
        eventPos = 6;
        yield break;
    }

    IEnumerator Event6()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("..!");
        eventPos = 7;
        yield break;
    }

    IEnumerator Event7()
    {
        ChangeExpression(johnnyNuetral);
        NoName();
        ChangeText("(Behind the couch, Johnny, his beady eyes staring at Brandon.)");
        eventPos = 8;
        yield break;
    }

    IEnumerator Event8()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What are you doing there?");
        eventPos = 9;
        yield break;
    }

    IEnumerator Event9()
    {
        ChangeExpression(johnnyCrying);
        ChangeName("Johnny");
        ChangeText("I was hungry…");
        eventPos = 10;
        yield break;
    }

    IEnumerator Event10()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon stares at the crackers in his hand.)");
        eventPos = 11;
        yield break;
    }

    IEnumerator Event11()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("You couldn’t wake mom?");
        eventPos = 12;
        yield break; 
    }

    IEnumerator Event12()
    {
        ChangeExpression(johnnyCrying);
        ChangeName("Johnny");
        ChangeText("She went to sleep just now, she was waiting for you.");
        eventPos = 13;
        yield break;
    }

    IEnumerator Event13()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I see.");
        eventPos = 14;
        yield break; 
    }

    IEnumerator Event14()
    {
        NoCharacters();
        NoName();
        ChangeText("(Lightning flashes from the window, followed by a loud bang of thunder.)");
        tunder.Play();
        eventPos = 15;
        yield break;
    }

    IEnumerator Event15()
    {
        ChangeExpression(johnnyDistorted);
        ChangeText("(Brandon jumps a little, Johnny was still staring at him, watching his every move.)");
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        ChangeName("Johnny");
        ChangeTextRed("Did that scare you?");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("No. Did it scare you?");
        eventPos = 18;
        yield break;
    }

    IEnumerator Event18()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Not really, am I supposed to be scared?");
        eventPos = 19;
        yield break; 
    }

    IEnumerator Event19()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I’m… not sure.");
        eventPos = 20;
        yield break;
    }

    IEnumerator Event20()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon watches Johnny as he stares out the window, the rhythm of the rain drumming against the window fills the silence.)");
        eventPos = 21;
        yield break;
    }

    IEnumerator Event21()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("What are you scared of?");
        eventPos = 22;
        yield break;
    }

    IEnumerator Event22()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Uh… mommy said I can’t say.");
        eventPos = 23;
        yield break;
    }
 
    IEnumerator Event23()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText(" I won’t tell her.");
        eventPos = 24;
        yield break;
    }

    IEnumerator Event24()
    {
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Promise?");
        eventPos = 25;
        yield break;
    }

    IEnumerator Event25()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon’s cheat tightens, he already knew the answer.)");
        eventPos = 26;
        yield break;
    }

    IEnumerator Event26()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText(" Yeah, I promise.");
        eventPos = 27;
        yield break;
    }

    IEnumerator Event27()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("I’m scared of you, daddy.");
        eventPos = 28;
        yield break;
    }


    IEnumerator Event28()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Don’t tell mommy.");
        enableNext = false;
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        enableNext = false;
        ChangeOptionA("\"I won’t\"");
        ChangeOptionB("\"Go to bed.\"");
        yield break;
    }

    IEnumerator Event29()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I won’t");
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Thanks Daddy.");
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        NoCharacters();
        NoName();
        ChangeText("(Outside, the rain slows, tap dancing on the window.)");
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Why do you hurt us?");
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Tommy says you don’t care about us. Mommy says to stay away.");
        eventPos = 35;
        yield break;
    }

    IEnumerator Event35()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Emma won’t come out of her room, Tommy says not to.");
        eventPos = 36;
        yield break;
    }

    IEnumerator Event36()
    {
        ChangeExpression(johnnyFaceless);
        ChangeName("Johnny");
        ChangeTextRed("I’m tired of crying");
        eventPos = 37;
        yield break;
    }

    IEnumerator Event37()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon opens his mouth to speak, he couldn’t find the words. The alcohol was kicking in, the drowsiness took over.)");
        eventPos = 38;
        yield break;
    }


    IEnumerator Event38()
    {
        ChangeText("(Johnny was still talking, Brandon couldn’t hear him, he tried to stay awake but he lost consciousness.)");
        eventPos = 39;
        yield break;
    }

//Dream sequence

    IEnumerator Event39()
    {
        black.SetActive(true);
        NoName();
        ChangeText("(Brandon is standing alone again, in the dark space. Johnny is crying somewhere in the distance.)");
        eventPos = 40;
        yield break;
    }

    IEnumerator Event40()
    {
        NoCharacters();
        ChangeText("(Brandon tries to follow the sound, he can’t find him.)");
        eventPos = 41;
        yield break;
    }

    IEnumerator Event41()
    {
        ChangeText("(He can’t find his son.)");
        eventPos = 61;
        yield break;
    }

//Option B from here on out.

    IEnumerator Event42()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("It’s late, you should go to sleep.");
        eventPos = 43;
        yield break;
    }

    IEnumerator Event43()
    {
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Ok.");
        eventPos = 44;
        yield break;
    }

    IEnumerator Event44()
    {
        NoCharacters();
        NoName();
        ChangeText("(Johnny gets up and brushes the cracker crumbs off himself. He waddles over to his room, then stops before the door.)");
        eventPos = 45;
        yield break;
    }

    IEnumerator Event45()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Dad, I’m scared.");
        eventPos = 46;
        yield break;
    }
    IEnumerator Event46()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Of what?");
        eventPos = 47;
        yield break;
    }
    IEnumerator Event47()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("What if you hit me tomorrow?");
        eventPos = 48;
        yield break;
    }
    IEnumerator Event48()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("...");
        eventPos = 49;
        yield break;
    }

    IEnumerator Event49()
    {
        NoCharacters();
        NoName();
        ChangeText("(Outside, thunder rumbles and shakes the house.)");
        tunder.Play();
        eventPos = 50;
        yield break;
    }

    IEnumerator Event50()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("Sometimes you are nice and sometimes you are like a monster, but I cannot tell.");
        eventPos = 52;
        yield break;
    }

    IEnumerator Event52()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("I..");
        eventPos = 53;
        yield break;
    }

    IEnumerator Event53()
    {
        ChangeExpression(johnnyNuetral);
        ChangeName("Johnny");
        ChangeText("You aren’t scary now, but what if I wake up and I see the scary you?");
        eventPos = 54;
        yield break;
    }

    IEnumerator Event54()
    {
        ChangeExpression(brandon);
        ChangeName("Brandon");
        ChangeText("Johnny..");
        eventPos = 55;
        yield break;
    }

    IEnumerator Event55()
    {
        ChangeExpression(johnnySmile);
        ChangeName("Johnny");
        ChangeText("Sorry, I’ll go to bed now.");
        eventPos = 56;
        yield break;
}

    IEnumerator Event56()
    {
        NoCharacters();
        NoName();
        ChangeText("(Brandon tries to walk forward, he can’t. He watches Johnny close the door.)");
        eventPos = 57;
        yield break;
    }

    IEnumerator Event57()
    {
        ChangeText("(Outside, the rain gets heavier. So does Brandon’s chest. He still doesn’t understand why.)");
        eventPos = 58;
        yield break;
    }

    IEnumerator Event58()
    {
        ChangeText("(The alcohol kicks in, he loses consciousness on the spot.)");
        eventPos = 59;
        yield break;
    }

//dream sequence

    IEnumerator Event59()
    {
        eyeClose.SetActive(true);
        yield return Wait(1);
        black.SetActive(true);
        eyeClose.SetActive(false);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        NoCharacters();
        NoName();
        ChangeText("(Brandon is standing alone again, in the dark space. Johnny is crying somewhere in the distance. Brandon doesn’t move.)");
        eventPos = 60;
        yield break;
    }

    IEnumerator Event60()
    {
        ChangeText("(He didn’t try to find him.)");
        eventPos = 61;
        yield break;
    }

//back to elevator, ending scene for both options

    IEnumerator Event61()
    {
        eyeClose.SetActive(true);
        yield return Wait(1);
        black.SetActive(false);
        eyeClose.SetActive(false);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        elevator.SetActive(true);
        NoCharacters();
        NoName();
        ChangeText("(Brandon opens his eyes again. He’s in the elevator again. He’s tired.)");
        eventPos = 62;
        yield break;
    }

    IEnumerator Event62()
    {
        grateClose.SetActive(true);
        grateSoundClose.Play();
        yield return Wait(5);
        fadeIn.SetActive(false);
        arrow.SetActive(true);
        eventPos = 63;
        yield break;
    }

    IEnumerator Event63()
    {
        ChangeText("(Brandon crank the elevator rapidly using lever.)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();

        yield return Wait(11);

        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 64;
        yield break;
    }

    IEnumerator Event64()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 65;
        yield break;
    }

    IEnumerator Event65()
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
        AddKarma();
        eventPos = 29;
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
        MinusKarma();
        eventPos = 42;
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
        else if (eventPos == 46)
        {
            StartCoroutine(Event46());
        }
        else if (eventPos == 47)
        {
            StartCoroutine(Event47());
        }
        else if (eventPos == 48)
        {
            StartCoroutine(Event48());
        }
        else if (eventPos == 49)
        {
            StartCoroutine(Event49());
        }
        else if (eventPos == 50)
        {
            StartCoroutine(Event50());
        }
        else if (eventPos == 51)
        {

        }
        else if (eventPos == 52)
        {
            StartCoroutine(Event52());
        }
        else if (eventPos == 53)
        {
            StartCoroutine(Event53());
        }
        else if (eventPos == 54)
        {
            StartCoroutine(Event54());
        }
        else if (eventPos == 55)
        {
            StartCoroutine(Event55());
        }
        else if (eventPos == 56)
        {
            StartCoroutine(Event56());
        }
        else if (eventPos == 57)
        {
            StartCoroutine(Event57());
        }
        else if (eventPos == 58)
        {
            StartCoroutine(Event58());
        }
        else if (eventPos == 59)
        {
            StartCoroutine(Event59());
        }
        else if (eventPos == 60)
        {
            StartCoroutine(Event60());
        }
        else if (eventPos == 61)
        {
            StartCoroutine(Event61());
        }
        else if (eventPos == 62)
        {
            StartCoroutine(Event62());
        }
        else if (eventPos == 63)
        {
            StartCoroutine(Event63());
        }
        else if (eventPos == 64)
        {
            StartCoroutine(Event64());
        }
        else if (eventPos == 65)
        {
            StartCoroutine(Event65());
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
        johnnyCrying.SetActive(false);
        johnnySmile.SetActive(false);
        johnnyFaceless.SetActive(false);
        johnnyDistorted.SetActive(false);
        johnnyNuetral.SetActive(false);
        johnnyMouthless.SetActive(false);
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