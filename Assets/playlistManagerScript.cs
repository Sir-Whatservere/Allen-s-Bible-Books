using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using static BibleManager;


public class playlistManagerScript : MonoBehaviour
{

    public GameObject selectVerseManager;

    public List<playlist> playlists = new List<playlist>();
    public GameObject openPlaylistsButton;
    public Button loadPlaylistButtonPrefab;
    public Transform playlistsContainerTransform;
    public GameObject visiblePlaylistsParts;
    public GameObject saveThisVerseToPlaylistButton;    
    public int indexOfOpenPlaylist = 0;
    public int indexOfVerseInOpenPlaylist = 0;

    [System.Serializable]
    public class verseLocation
    {
        public int verseNumber;
        public int chapterNumber;
        public string bookName;
        public verseLocation(int verseNumber, int chapterNumber, string bookName)
        {
            this.verseNumber = verseNumber;
            this.chapterNumber = chapterNumber;
            this.bookName = bookName;
        }
    }

    [System.Serializable]
    public class playlist
    {
        public string playlistName;
        public List<verseLocation> versesInPlaylist;
        public playlist(string playlistName, List<verseLocation> versesInPlaylist)
        {
            this.playlistName = playlistName;
            this.versesInPlaylist = versesInPlaylist;
        }
    }

    private void Start()
    {
        visiblePlaylistsParts.SetActive(false);
        saveThisVerseToPlaylistButton.SetActive(false);
        playlists.Add(new playlist("My Playlist", new List<verseLocation>()));
        generatePlaylistsButtons();
    }

    // use 0 for myplaylist 
    public void onSaveThisVerseClicked(int playlistIndex)
    {
        playlist playlistToSaveTo = playlists[playlistIndex];
        verseLocation savingVerseLocation = new verseLocation(
            selectVerseManager.GetComponent<selectVerseScript>().selectedVerse,
            selectVerseManager.GetComponent<selectVerseScript>().selectedChapter,
            selectVerseManager.GetComponent<selectVerseScript>().selectedBook
        );

        playlistToSaveTo.versesInPlaylist.Add(savingVerseLocation);
    }
    // Completed - add a feature so you can only save verses after initially selected
    public void onOpenPlaylistsClicked()
    {
        visiblePlaylistsParts.SetActive(!visiblePlaylistsParts.activeSelf);
    }
    public void generatePlaylistsButtons()
    {
        // clear old buttons in playlists container
        foreach (Transform child in playlistsContainerTransform)
        {
            Destroy(child.gameObject);
        }
        for (int i = 0; i < playlists.Count; i++)
        {
            CreateButtonForPlaylists(i);
        }
    }

    // add a feature to load playlists
    /*
     
     done - prefab for load playlist button
     access playlists by index
     onclick load selected playlist
     
     */
    public void CreateButtonForPlaylists(int playlistIndex)
    {
        Button newButton = Instantiate(loadPlaylistButtonPrefab, playlistsContainerTransform);
        GameObject newObject = newButton.gameObject;
        TMP_Text buttonText = newButton.GetComponentInChildren<TMP_Text>();
        // maybe use name later
        buttonText.text = "Playlist #: " + playlistIndex.ToString();

        newButton.onClick.AddListener(() => OnLoadPlaylistClicked(playlistIndex, newObject));
    }

    void OnLoadPlaylistClicked(int playlistIndex, GameObject buttonObject)
    {
        Debug.Log(playlistIndex + " playlist clicked!");
    }

    public void nextInPlaylist()
    {
        playlist openPlaylist = playlists[indexOfOpenPlaylist];
        if ((indexOfVerseInOpenPlaylist+1) <= openPlaylist.versesInPlaylist.Count - 1) { 
            indexOfVerseInOpenPlaylist++; 
        } else { 
            indexOfVerseInOpenPlaylist = 0; 
            Debug.Log("End of playlist. Restarting...");
        }
        openPlaylistToIndex(indexOfVerseInOpenPlaylist);
    }

    public void openPlaylistToIndex(int indexInPlaylist)
    {
        Debug.Log("Preparing verse ");
        playlist openPlaylist = playlists[indexOfOpenPlaylist];
        if (indexOfVerseInOpenPlaylist <= openPlaylist.versesInPlaylist.Count - 1)
        {
            Debug.Log("Opening verse ");
            verseLocation newVerseLocation = openPlaylist.versesInPlaylist[indexOfVerseInOpenPlaylist];

            selectVerseManager.GetComponent<selectVerseScript>().selectedBook = newVerseLocation.bookName;
            TextAsset jsonFile = Resources.Load<TextAsset>($"Bible/{selectVerseManager.GetComponent<selectVerseScript>().selectedBook}");
            selectVerseManager.GetComponent<selectVerseScript>().selectedBookData = JsonUtility.FromJson<BibleManager.BookData>(jsonFile.text);

            selectVerseManager.GetComponent<selectVerseScript>().selectedChapter = newVerseLocation.chapterNumber;
            selectVerseManager.GetComponent<selectVerseScript>().selectedChapterData = selectVerseManager.GetComponent<selectVerseScript>().selectedBookData.chapters[selectVerseManager.GetComponent<selectVerseScript>().selectedChapter - 1];

            selectVerseManager.GetComponent<selectVerseScript>().selectedVerse = newVerseLocation.verseNumber;
            
        }
        else if (indexOfVerseInOpenPlaylist > openPlaylist.versesInPlaylist.Count - 1)
        {
            Debug.Log(openPlaylist.versesInPlaylist.Count.ToString());
        }
    }

}
