using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class StreamingVideoPlayer : MonoBehaviour
{
    public string videoFileName = "Win_Cutscene.mp4";

    private VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        // Combine the StreamingAssets path with your file name
        string videoPath = Path.Combine(Application.streamingAssetsPath, videoFileName);

        videoPlayer.url = videoPath;
        videoPlayer.Play();
    }
}