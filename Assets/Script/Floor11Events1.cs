using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Floor11Events1 : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] GameObject textBoxRed;
    [SerializeField] GameObject textBubble;
    [SerializeField] GameObject arrow;
    [SerializeField] GameObject charName;
    [SerializeField] GameObject charBubble;
    [SerializeField] GameObject fadeOut;
    [SerializeField] GameObject fadeIn;
    [SerializeField] GameObject elevator;
    [SerializeField] GameObject grate;
    [SerializeField] GameObject grateOpen;
    [SerializeField] GameObject floorNum;
    [SerializeField] GameObject floorText;
    [SerializeField] GameObject redFadeIn;
    [SerializeField] GameObject black;
    [SerializeField] GameObject badEnd;
    [SerializeField] GameObject badAni;
    [SerializeField] GameObject mainTextObject;

    [SerializeField] AudioSource grateSoundOpen;

    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] bool enableNext = true;

    void Start()
    {
        Nothing();
        grate.SetActive(true);
        elevator.SetActive(true);
        black.SetActive(true);
        fadeIn.SetActive(true);
        StartCoroutine(Bad());
    }


    IEnumerator Bad()
    {
        floorNum.SetActive(true);
        yield return Wait(2);
        fadeIn.SetActive(false);
        floorText.SetActive(true);
        ChangeName("Elevator");
        ChangeTextRed("Floor 11");
        yield return Wait(3);
        floorNum.SetActive(false);
        floorText.SetActive(false);
        ChangeName("Elevator");
        ChangeTextRed("This is when you will face the consequences.");
        yield return Wait(8);
        ChangeName("Elevator");
        ChangeTextRed("I hoped you have learnt from this journy.");
        yield return Wait(8);
        ChangeName("Elevator");
        ChangeTextRed("This is the Elevator of Reflections.");
        yield return Wait(8);
        NoText();
        grateOpen.SetActive(true);
        grate.SetActive(false);
        grateSoundOpen.Play();
        yield return Wait(5);
        grateOpen.SetActive(false);
        elevator.SetActive(false);
        badAni.SetActive(true);
        yield return Wait(62);
        fadeOut.SetActive(true);
        yield return Wait(6);
        fadeOut.SetActive(false);
        badEnd.SetActive(true);
        yield return Wait(2);
        fadeOut.SetActive(true);
        yield return Wait(6);
        SceneManager.LoadScene(15);
        yield break;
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

    void ChangeName(string newName)
    {
        mainTextObject.SetActive(true);
        TMPro.TMP_Text nameText = charName.GetComponent<TMPro.TMP_Text>();
        nameText.text = newName;
        charBubble.SetActive(true);
        charName.SetActive(true);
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
        elevator.SetActive(false);
        grate.SetActive(false);
        grateOpen.SetActive(false);
        floorNum.SetActive(false);
        floorText.SetActive(false);
        redFadeIn.SetActive(false);
        black.SetActive(false);
        badEnd.SetActive(false);
        badAni.SetActive(false);
    }

    IEnumerator Wait(float time)
    {
        enableNext = false;
        yield return new WaitForSeconds(time);
        enableNext = true;
    }

}
