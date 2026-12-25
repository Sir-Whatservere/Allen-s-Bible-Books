using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playlistManagerScript : MonoBehaviour
{

    public GameObject selectVerseManager;

    public List<playlist> playlists = new List<playlist>();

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
        playlists.Add(new playlist("My Playlist", new List<verseLocation>()));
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
    // add a feature so you can only save verses after initially selected
    // add a feature to load playlists
}
