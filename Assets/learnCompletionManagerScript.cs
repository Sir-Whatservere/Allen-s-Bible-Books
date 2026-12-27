using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class learnCompletionManagerScript : MonoBehaviour
{
    public GameObject playlistManagerObject;
    public GameObject instantiatorObject;
    public GameObject selectVerseObject;
    public GameObject pickVerseManager;
    public GameObject chapterVerseText;

    public void onAllBlanksFilled()
    {

        // go to next verse in playlist - handled in playlistManagerScript
        playlistManagerObject.GetComponent<playlistManagerScript>().nextInPlaylist();

        //pickVerseManager.GetComponent<pickVerseManagerScript>().onVerseButtonClicked();
        chapterVerseText.GetComponent<TMP_Text>().text = selectVerseObject.GetComponent<selectVerseScript>().selectedChapter.ToString() + ":" + selectVerseObject.GetComponent<selectVerseScript>().selectedVerse.ToString();

        instantiatorObject.GetComponent<instantiatorScript>().setUpLearnVerses(selectVerseObject.GetComponent<selectVerseScript>().numberOfBlanks);

        playlistManagerObject.GetComponent<playlistManagerScript>().saveThisVerseToPlaylistButton.SetActive(true);
    }
}
