using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Museum
{
    public class MuseumWallVideo : MonoBehaviour
    {
        public string fileName = "rocket_cutaway.mp4";
        public RawImage image;
        public int width = 1280;
        public int height = 720;

        private RenderTexture _renderTexture;
        private VideoPlayer _player;

        private void Start()
        {
            if (image == null) return;

            _renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
            _renderTexture.Create();
            image.texture = _renderTexture;
            image.color = Color.white;

            string path = Path.Combine(Application.streamingAssetsPath, fileName);
            if (!File.Exists(path))
            {
                Debug.LogWarning("[MuseumWallVideo] Video not found: " + path);
                return;
            }

            _player = gameObject.AddComponent<VideoPlayer>();
            _player.playOnAwake = false;
            _player.isLooping = true;
            _player.renderMode = VideoRenderMode.RenderTexture;
            _player.targetTexture = _renderTexture;
            _player.audioOutputMode = VideoAudioOutputMode.None;
            _player.url = new System.Uri(path).AbsoluteUri;
            _player.prepareCompleted += OnPrepared;
            _player.errorReceived += OnError;
            _player.Prepare();
        }

        private void OnPrepared(VideoPlayer source)
        {
            source.Play();
        }

        private void OnError(VideoPlayer source, string message)
        {
            Debug.LogWarning("[MuseumWallVideo] Video error: " + message);
        }

        private void OnDestroy()
        {
            if (_player != null)
            {
                _player.prepareCompleted -= OnPrepared;
                _player.errorReceived -= OnError;
            }
            if (_renderTexture != null)
            {
                _renderTexture.Release();
                Destroy(_renderTexture);
            }
        }
    }
}
