using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class instantiatorScript : MonoBehaviour
{
    // get what verse to use from selectVerseScript
    public GameObject selectedVerseObject;


    public Button buttonPrefab;
    public Transform containerTransform;
    public GameObject learnVersesManager;
    public TMP_Text mainVerseAndBlanksText;

    public int[] sortedIndexOrders;
    public string[] modifiableMainVerse;

    public GameObject learnCompletionManager;
    public class verseAndBank
    {
        public String[] verseAndBlanks;
        public String[] wordBank;
        public int[] indexOrders;
        public verseAndBank(String[] verseAndBlanks, String[] wordBank, int[] indexOrders)
        {
            this.verseAndBlanks = verseAndBlanks;
            // eg ["a", "b", "_", "a", "_", "c"]
            this.wordBank = wordBank;
            // eg ["b", "c"]
            this.indexOrders = indexOrders;
            // eg [4, 2]
            // gives spot for verseAndBlanks
            // might want to use sortedIndexOrders instead for most cases
        }
    }
    public void CreateButton(int wordBankIndex, int savedIndex)
    {
        
        Button newButton = Instantiate(buttonPrefab, containerTransform);
        GameObject newObject = newButton.gameObject;
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        buttonText.text = learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.wordBank[wordBankIndex];

        newButton.onClick.AddListener(() => OnButtonClick(wordBankIndex, savedIndex, newObject));
    }

    public void setupWordBankButtons()
    {
        // clear old buttons in word bank container
        foreach (Transform child in containerTransform)
        {
            Destroy(child.gameObject);
        }
        // for each in wordBank
        for (int e = 0; e < learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.wordBank.Length; e++)
        {
            CreateButton(e, learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.indexOrders[e]);
        }
        sortedIndexOrders = learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.indexOrders;
        Array.Sort(sortedIndexOrders);
        //Debug.Log($"Sorted Index Orders: [{string.Join(", ", sortedIndexOrders)}]");
    }
    public void setupMainVerseText()
    {
        modifiableMainVerse = learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.verseAndBlanks;
        string textToUse = $"[{string.Join(", ", learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.verseAndBlanks)}]";
        mainVerseAndBlanksText.text = textToUse;
    }
    public int nextIndexForSortedIndexArray = 0;
    public void setUpLearnVerses(int numberOfBlanks)
    {
        
        // find a way to assign these values from other input
        // int numberOfBlanks = 3;
        //string book = selectedVerseObject.GetComponent<selectVerseScript>().selectedBook;
        //int chapter = selectedVerseObject.GetComponent<selectVerseScript>().selectedChapter;
        if (selectedVerseObject.GetComponent<selectVerseScript>().selectedChapter == 0)
        {
            Debug.LogError("Selected chapter is 0. Please select a chapter first.");
            return;
        }
        if (selectedVerseObject.GetComponent<selectVerseScript>().selectedVerse == 0)
        {
            Debug.LogError("Selected verse is 0. Please select a verse first.");
            return;
        }
        int verseNum = selectedVerseObject.GetComponent<selectVerseScript>().selectedVerse;
        string verse = selectedVerseObject.GetComponent<selectVerseScript>().selectedChapterData.verses[verseNum - 1].text;
        learnVersesManager.GetComponent<LearnVersesManagerScript>().runVersesLearner(numberOfBlanks, verse);
        setupWordBankButtons();
        setupMainVerseText();
        nextIndexForSortedIndexArray = 0;
    }
    // update sentence and word bank

    // remember     public int[] sortedIndexOrders; and string[] modifiableMainVerse
    
    //public int nextIndexToForBlank = 0;
    public void OnButtonClick(int wordBankIndex, int savedIndex, GameObject buttonClicked)
    {
        // check for correct answer
        if (savedIndex == sortedIndexOrders[nextIndexForSortedIndexArray])
        {
            //Debug.Log("Correct");
            modifiableMainVerse[savedIndex] = learnVersesManager.GetComponent<LearnVersesManagerScript>().publicUseVerseAndBank.wordBank[wordBankIndex];
            mainVerseAndBlanksText.text = $"[{string.Join(", ", modifiableMainVerse)}]";
            nextIndexForSortedIndexArray++;
            Destroy(buttonClicked);
            //
        }
        // else if answertext = button text
        /* sortedIndexOrders[nextIndexForSortedIndexArray] = the anwers index in the wordbank array
         * we want wordBank[indexOrders[nextIndexForSortedIndexArray]]
         * learnVersesManager.GetComponent<LearnVersesManagerScript>().splitVerseToUse
          */
        else if (learnVersesManager.GetComponent<LearnVersesManagerScript>().splitVerseToUse[sortedIndexOrders[nextIndexForSortedIndexArray]] == buttonClicked.GetComponentInChildren<TMP_Text>().text)
        {
            //Debug.Log("Correct - same word, different position");
            modifiableMainVerse[sortedIndexOrders[nextIndexForSortedIndexArray]] = learnVersesManager.GetComponent<LearnVersesManagerScript>().splitVerseToUse[sortedIndexOrders[nextIndexForSortedIndexArray]];
            mainVerseAndBlanksText.text = $"[{string.Join(", ", modifiableMainVerse)}]";
            nextIndexForSortedIndexArray++;
            Destroy(buttonClicked);
        }
        else
        {
            //Debug.Log("Incorrect");
        }


        // check if all blanks are filled
        if (nextIndexForSortedIndexArray >= sortedIndexOrders.Length)
        {
            Debug.Log("All blanks filled!");
            // run function on learnCompletionManager to go to next verse in playlist
            learnCompletionManager.GetComponent<learnCompletionManagerScript>().onAllBlanksFilled();
        }
    }
}
