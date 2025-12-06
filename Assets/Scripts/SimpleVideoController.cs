using UnityEngine;
using UnityEngine.Video;

namespace VRViewer
{
    [RequireComponent(typeof(VideoPlayer))]
    public class SimpleVideoController : MonoBehaviour
    {
        private VideoPlayer _videoPlayer;

        [Tooltip("Play video automatically on start.")]
        public bool playOnStart = true;

        void Awake()
        {
            _videoPlayer = GetComponent<VideoPlayer>();
        }

        void Start()
        {
            if (playOnStart)
            {
                PlayVideo();
            }
        }

        public void PlayVideo()
        {
            if (_videoPlayer != null && !_videoPlayer.isPlaying)
            {
                _videoPlayer.Play();
            }
        }

        public void PauseVideo()
        {
            if (_videoPlayer != null && _videoPlayer.isPlaying)
            {
                _videoPlayer.Pause();
            }
        }

        public void TogglePlayPause()
        {
            if (_videoPlayer == null) return;

            if (_videoPlayer.isPlaying)
            {
                PauseVideo();
            }
            else
            {
                PlayVideo();
            }
        }

        public void SeekForward(float seconds)
        {
             if (_videoPlayer == null) return;
             _videoPlayer.time += seconds;
        }

        public void SeekBackward(float seconds)
        {
             if (_videoPlayer == null) return;
             _videoPlayer.time -= seconds;
        }
    }
}
