using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FloorOneEvents : MonoBehaviour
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
    [SerializeField] GameObject emmaFacelessEl;
    [SerializeField] GameObject emmaWorried;
    [SerializeField] GameObject emmaDistorted;
    [SerializeField] GameObject johnnyDistorted;
    [SerializeField] GameObject tommyDistorted;
    [SerializeField] GameObject emmaNuetral;
    [SerializeField] GameObject brandon;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject livingRoom;
    [SerializeField] GameObject bedRoom;
    [SerializeField] GameObject grateClose;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject lever;
    [SerializeField] GameObject popUpBox;
    [SerializeField] GameObject optionA;
    [SerializeField] GameObject optionAText;
    [SerializeField] GameObject optionB;
    [SerializeField] GameObject optionBText;
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] GameObject glassBreakWall;
    [SerializeField] GameObject eyeOpen;
    [SerializeField] GameObject eyeClose;
    [SerializeField] GameObject eyeOpen1;
    [SerializeField] GameObject eyeOpen2;
    [SerializeField] GameObject eyeOpen3;
    [SerializeField] GameObject lisaGlass;

    [SerializeField] AudioSource leverCrank;
    [SerializeField] AudioSource suitcaseSlam;
    [SerializeField] AudioSource glassBreakSound;
    [SerializeField] AudioSource ding;
    [SerializeField] AudioSource grateSound;
    [SerializeField] AudioSource chug;
    [SerializeField] AudioSource lisaScream;

    [SerializeField] int eventPos = 0;
    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;

    void Start()
    {
        PlayerPrefs.SetInt("LoadState", 3);
        PlayerPrefs.SetInt("Karma", 0);
        PlayerPrefs.Save();
        Nothing();
        grate.SetActive(true);
        elevator.SetActive(true);
        ChangeBackdrop(livingRoom);
        fadeIn.SetActive(true);
        enableNext = true;
        karma = 0;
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
        ChangeText("Floor 1");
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
        ChangeExpression(lisaSmile);
        ChangeName("Lisa");
        ChangeText("Welcome home dear, how was work?");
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
        NoText();
        NoCharacters();
        livingRoom.SetActive(false);
        glassBreakWall.SetActive(true);
        yield return Wait(2);
        glassBreakSound.Play();
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 16;
        yield break;
    }

    IEnumerator Event16()
    {
        eyeClose.SetActive(false);
        glassBreakWall.SetActive(false);
        livingRoom.SetActive(true);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon throws the bottle that he didnt know he was holding across the room and into a nearby wall)");
        eventPos = 17;
        yield break;
    }

    IEnumerator Event17()
    {
        ChangeExpression(lisaShocked);
        ChangeName("Lisa");
        ChangeText("!!!");
        enableNext = false;
        yield return Wait(1);
        redFadeIn.SetActive(true);
        yield return Wait(1);
        enableNext = false;
        ChangeOptionA("\"Tell Lisa off.\"");
        ChangeOptionB("\"Remind her.\"");
        yield break; 
    }

    IEnumerator Event18()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon points to the broken pieces of glass)");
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
        ChangeBackdrop(bedRoom);
        ChangeText("(Brandon walks to his room and falls asleep. His eyes close.)");
        yield return Wait(3);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 23;
        yield break;
    }

    IEnumerator Event23()
    {
        NoText();
        eyeClose.SetActive(false);
        ChangeExpression(emmaDistorted);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        yield return Wait(1);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(johnnyDistorted);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        yield return Wait(1);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(tommyDistorted);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        yield return Wait(1);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 30;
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
        NoText();
        livingRoom.SetActive(false);
        lisaGlass.SetActive(true);
        yield return Wait(2);
        glassBreakSound.Play();
        livingRoom.SetActive(true);
        lisaGlass.SetActive(false);
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon smashes the empty glass on Lisa's head.)");
        eventPos = 28;
        yield break;
    }


    IEnumerator Event28()
    {
        NoCharacters();
        ChangeName("");
        ChangeText("(Brandon faints.)");
        yield return Wait(3);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 29;
        yield break;
    }

    IEnumerator Event29()
    {
        NoText();
        eyeClose.SetActive(false);
        ChangeExpression(lisaSmile);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        yield return Wait(1);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(lisaFaceless);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        yield return Wait(1);
        eyeClose.SetActive(true);
        yield return Wait(1);
        eyeClose.SetActive(false);
        ChangeExpression(lisaDistorted);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        yield return Wait(1);
        eyeClose.SetActive(true);
        yield return Wait(1);
        arrow.SetActive(true);
        eventPos = 30;
        yield break;
    }

    IEnumerator Event30()
    {
        ChangeBackdrop(livingRoom);
        elevator.SetActive(true);
        NoCharacters();
        eyeClose.SetActive(false);
        eyeOpen.SetActive(true);
        yield return Wait(1);
        eyeOpen.SetActive(false);
        ChangeName("");
        ChangeText("(Brandon jolts awake in the elevator again. He stares at the same living room. No one in sight.)");
        eventPos = 31;
        yield break;
    }

    IEnumerator Event31()
    {
        ChangeText("(Brandon quickly closes the elevator door.)");
        grateClose.SetActive(true);
        grateSound.Play();
        yield return Wait(5);
        fadeIn.SetActive(false);
        eventPos = 32;
        yield break;
    }

    IEnumerator Event32()
    {
        ChangeText("(Brandon cranks the elevator rapidly using lever)");
        popUpBox.SetActive(true);
        lever.SetActive(true);
        leverCrank.Play();
        yield return Wait(11);
        lever.SetActive(false);
        popUpBox.SetActive(false);
        eventPos = 33;
        yield break;
    }

    IEnumerator Event33()
    {
        NoText();
        floorNum.SetActive(true);
        floorText.SetActive(true);
        eventPos = 34;
        yield break;
    }

    IEnumerator Event34()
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

    void ChangeBackdrop(GameObject newBackdrop)
    {
        livingRoom.SetActive(false);
        bedRoom.SetActive(false);
        newBackdrop.SetActive(true);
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
        emmaFacelessEl.SetActive(false);
        johnnyDistorted.SetActive(false);
        tommyDistorted.SetActive(false);
        emmaNuetral.SetActive(false);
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
        emmaFacelessEl.SetActive(false);
        emmaDistorted.SetActive(false);
        emmaNuetral.SetActive(false);
        johnnyDistorted.SetActive(false);
        tommyDistorted.SetActive(false);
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
