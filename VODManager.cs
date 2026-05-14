using UnityEngine;
using System.Collections;
using RenderHeads.Media.AVProVideo;
using System.IO;
using System.Collections.Generic;

public class VODManager : MonoBehaviour
{
    public MediaPlayer _mediaPlayer;
    public MediaPlayer _mediaPlayerB;
    public DisplayUGUI _mediaDisplay;
    public MediaPlayer.FileLocation _location = MediaPlayer.FileLocation.AbsolutePathOrURL;

    public string TargetFolderName;
    public List<string> FilePathList;
    string filepath;

    public int vod_Num;

    private MediaPlayer _loadingPlayer;

    public MediaPlayer PlayingPlayer
    {
        get
        {
            if (LoadingPlayer == _mediaPlayer)
            {
                return _mediaPlayerB;
            }
            return _mediaPlayer;
        }
    }

    public MediaPlayer LoadingPlayer
    {
        get
        {
            return _loadingPlayer;
        }
    }

    private void SwapPlayers()
    {
        PlayingPlayer.Control.Rewind();
        PlayingPlayer.Control.Stop();

        if (LoadingPlayer == _mediaPlayer)
        {
            _loadingPlayer = _mediaPlayerB;
        }
        else
        {
            _loadingPlayer = _mediaPlayer;
        }

        _mediaDisplay.CurrentMediaPlayer = PlayingPlayer;
    }

    private void Awake()
    {
        string _path = "";
        _path = TargetFolderName;

        DirectoryInfo Folder = new DirectoryInfo(_path);
        foreach (var file in Folder.GetFiles())
        {
            if (file.Extension != ".meta" && file.Extension != ".DS_Store")
            {
                filepath = _path + "/" + file.Name;
                if (!filepath.Contains("._"))
                {
                    if (filepath.Contains(".mp4"))
                    {
                        FilePathList.Add(filepath);
                    }
                }
            }
        }

        _loadingPlayer = _mediaPlayerB;
    }

    private void Start()
    {
        if (PlayingPlayer)
        {
            PlayingPlayer.Events.AddListener(OnVideoEvent);

            if (LoadingPlayer)
            {
                LoadingPlayer.Events.AddListener(OnVideoEvent);
            }

            PlayVOD(vod_Num);
            _loadingPlayer.Control.Play();
        }
    }

    public void PlayVOD(int num)
    {
        LoadingPlayer.OpenVideoFromFile(MediaPlayer.FileLocation.AbsolutePathOrURL, FilePathList[num], false);

        if (string.IsNullOrEmpty(LoadingPlayer.m_VideoPath))
        {
            LoadingPlayer.CloseVideo();
        }
        else
        {
            LoadingPlayer.OpenVideoFromFile(MediaPlayer.FileLocation.AbsolutePathOrURL, FilePathList[num], false);
        }
    }

    private void OnDestroy()
    {
        if (LoadingPlayer)
        {
            LoadingPlayer.Events.RemoveListener(OnVideoEvent);
        }

        if (PlayingPlayer)
        {
            PlayingPlayer.Events.RemoveListener(OnVideoEvent);
        }
    }

    public void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
    {
        switch (et)
        {
            case MediaPlayerEvent.EventType.ReadyToPlay:
                break;
            case MediaPlayerEvent.EventType.Started:
                break;
            case MediaPlayerEvent.EventType.FirstFrameReady:
                SwapPlayers();
                break;
            case MediaPlayerEvent.EventType.FinishedPlaying:
                PlayingPlayer.Control.Rewind();
                break;
        }
    }
}