using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class pickVerseManagerScript : MonoBehaviour
{
    public GameObject bookDropDown;
    public GameObject chapterScrollView;
    public GameObject verseScrollView;
    public GameObject chapterVerseTextObject;
    public GameObject selectVerseObject;
    private TMP_Text chapterVerseText = null;
    public void Awake()
    {
        // hide chapter scroll view
        chapterScrollView.SetActive(false);
        // hide verse scroll view
        verseScrollView.SetActive(false);

        chapterVerseText = chapterVerseTextObject.GetComponent<TMP_Text>();

    }

    public void onBookDropDownChanged()
    {
        // show chapter scroll view
        chapterScrollView.SetActive(true);
    }
    public void onChapterButtonClicked()
    {
        int chapter = selectVerseObject.GetComponent<selectVerseScript>().selectedChapter;
        int verse = selectVerseObject.GetComponent<selectVerseScript>().selectedVerse;
        chapterVerseText.GetComponent<TMP_Text>().text = chapter.ToString() + ":" + verse.ToString();
        // show chapter scroll view
        chapterScrollView.SetActive(false);
        // show verse scroll view
        verseScrollView.SetActive(true);
    }
    public void onVerseButtonClicked()
    {
        int chapter = selectVerseObject.GetComponent<selectVerseScript>().selectedChapter;
        int verse = selectVerseObject.GetComponent<selectVerseScript>().selectedVerse;
        chapterVerseText.GetComponent<TMP_Text>().text = chapter.ToString() + ":" + verse.ToString();
        // show verse scroll view
        verseScrollView.SetActive(false);
    }


    // show dropdown to pick book

    // hide dropdown to pick book
    // show dropdown to pick chapter
    // hide dropdown to pick chapter
    // show dropdown to pick verse
    // hide dropdown to pick verse
}
