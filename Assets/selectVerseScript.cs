using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static BibleManager;

public class selectVerseScript : MonoBehaviour
{
    public BibleManager bibleManager;
    public Button chapterButtonPrefab;
    public Button versesButtonPrefab;
    public Transform chaptersContainerTransform;
    public Transform versesContainerTransform;
    // use this
        public string selectedBook;
        public int selectedChapter;
        public int selectedVerse;
    public BibleManager.BookData selectedBookData;
    // use this
    public BibleManager.ChapterData selectedChapterData;
    [SerializeField] TMP_Dropdown bookSelectorDropdown;
    public GameObject pickVerseManager;
    public instantiatorScript instantiatorScriptObject;

    public GameObject playlistManagerObject;

    // use this
        
    public int numberOfBlanks = 3; // find a way to change later
    public void Start()
    {
        bookSelectorDropdown.onValueChanged.AddListener(onbookSelectorDropdownChanged);
    }
    public void onbookSelectorDropdownChanged(int index)
    {
        string bookName = bookSelectorDropdown.options[index].text;
        createChaptersSelector(bookName);
    }
    public void createChaptersSelector(string bookName) {
        selectedBook = bookName;
        switch (bookName)
        {
            case "1 Samuel":
                selectedBook = "1Samuel";
                break;
            case "2 Samuel":
                selectedBook = "2Samuel";
                break;
            case "1 Kings":
                selectedBook = "1Kings";
                break;
            case "2 Kings":
                selectedBook = "2Kings";
                break;
            case "1 Chronicles":
                selectedBook = "1Chronicles";
                break;          
            case "2 Chronicles":
                selectedBook = "2Chronicles";
                break;
            case "1 Corinthians":
                selectedBook = "1Corinthians";
                break;
            case "2 Corinthians":
                selectedBook = "2Corinthians";
                break;
            case "1 Thessalonians":
                selectedBook = "1Thessalonians";
                break;
            case "2 Thessalonians":
                selectedBook = "2Thessalonians";
                break;
            case "1 Timothy":
                selectedBook = "1Timothy";
                break;
            case "2 Timothy":
                selectedBook = "2Timothy";
                break;
            case "1 Peter":
                selectedBook = "1Peter";
                break;
            case "2 Peter":
                selectedBook = "2Peter";
                break;
            case "1 John":
                selectedBook = "1John";
                break;
            case "2 John":
                selectedBook = "2John";
                break;
            case "3 John":
                selectedBook = "3John";
                break;
            case "Song of Solomon":
                selectedBook = "SongOfSolomon";
                break;
        }
        // load book file
        TextAsset jsonFile = Resources.Load<TextAsset>($"Bible/{selectedBook}");
        // get book data
        BibleManager.BookData bookData = JsonUtility.FromJson<BibleManager.BookData>(jsonFile.text);
        selectedBookData = bookData;
        // clear chapters container
        foreach (Transform child in chaptersContainerTransform)
        {
            Destroy(child.gameObject);
        }
        for (int i = 1; i < (bookData.chapters.Count + 1); i++)
        {
            // instantiate chapter button
            // i is what chapter
            CreateButtonForChapters(bookData, selectedBook, i);
        }
    }
    public void CreateButtonForChapters(BibleManager.BookData bookData, string bookName, int chapterNumber)
    {

        Button newButton = Instantiate(chapterButtonPrefab, chaptersContainerTransform);
        GameObject newObject = newButton.gameObject;
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        buttonText.text = chapterNumber.ToString();

        newButton.onClick.AddListener(() => OnButtonClickForChapters(chapterNumber, newObject, bookName));
    }
    // is newObject needed in onclick?
    public void OnButtonClickForChapters(int chapterNumber, GameObject newObject, string bookName)
    {
        selectedChapter = chapterNumber;
        Debug.Log(bookName + " Chapter " + chapterNumber + " button clicked!");

        pickVerseManager.GetComponent<pickVerseManagerScript>().onChapterButtonClicked();
        // clear verses container
        foreach (Transform child in versesContainerTransform)
        {
            Destroy(child.gameObject);
        }
        // do whole process for verses
        createVerseSelector(chapterNumber);
    }
    public void createVerseSelector(int chapterNumber)
    {

        // get chapter data
        BibleManager.ChapterData chapterData = selectedBookData.chapters[chapterNumber - 1];
        selectedChapterData = chapterData;
        for (int i = 1; i < (chapterData.verses.Count + 1); i++)
        {
            // instantiate verse button
            CreateButtonForVerses(i);
        }
    }
    // is newObject needed in onclick?
    public void CreateButtonForVerses(int verseNumber)
    {
        //  use selectedBookData, selectedBook, selectedChapterData, selectedChapter without passing them in
        Button newButton = Instantiate(versesButtonPrefab, versesContainerTransform);
        GameObject newObject = newButton.gameObject;
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        buttonText.text = verseNumber.ToString();

        newButton.onClick.AddListener(() => OnButtonClickForVerses(verseNumber, newObject));
    }
    public void OnButtonClickForVerses(int verseNumber, GameObject newObject)
    {
        selectedVerse = verseNumber;
        Debug.Log("Verse " + verseNumber + " button clicked!");

        pickVerseManager.GetComponent<pickVerseManagerScript>().onVerseButtonClicked();
        instantiatorScriptObject.setUpLearnVerses(numberOfBlanks);
        playlistManagerObject.GetComponent<playlistManagerScript>().saveThisVerseToPlaylistButton.SetActive(true);
    }

}
