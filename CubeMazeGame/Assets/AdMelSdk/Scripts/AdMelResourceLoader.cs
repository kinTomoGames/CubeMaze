using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace AdMel
{
    public class AdMelResourceLoader
    {
        private static bool _isLoaded = false;
        public bool IsLoaded => _isLoaded;

        public async Task LoadResourceAsync(AdMelData adMelData)
        {
            _isLoaded = false;

            if (adMelData == null)
            {
                AdMelSdkLogger.Error("AdMelData is null. Cannot load resources.");
                return;
            }

            try
            {
                Task<byte[]> mediaFileTask = DownloadResourceAsync(adMelData.MediaFileUrl);
                Task<byte[]> staticResourceTask = DownloadResourceAsync(adMelData.StaticResourceUrl);

                byte[] mediaFileData = await mediaFileTask;
                byte[] staticResourceData = await staticResourceTask;
                
                adMelData.MediaFilePath = await SaveAudioDataToTempFileAsync(mediaFileData);

#if UNITY_EDITOR
                // EditorではAudioClipで再生するのでAudioClipに変換                
                adMelData.MediaFileClip = await ConvertToAudioClipAsync(adMelData.MediaFilePath);
#endif
                // 画像データをSpriteに変換
                adMelData.StaticResourceSprite = ConvertToSprite(staticResourceData);
                if (adMelData.StaticResourceSprite == null)
                {
                    AdMelSdkLogger.Error("Failed to convert StaticResourceData to Sprite.");
                    return;
                }

                _isLoaded = true;

                AdMelSdkLogger.Debug("All resources successfully loaded and cached");
            }
            catch (Exception ex)
            {
                AdMelSdkLogger.Error($"Failed to load resources: {ex.Message}");
            }
        }

        private async Task<byte[]> DownloadResourceAsync(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                throw new Exception($"URL is null or empty");
            }

            using (HttpClient client = new HttpClient())
            {
                AdMelSdkLogger.Debug($"Downloading resource: {url}");
                byte[] data = await client.GetByteArrayAsync(url);
                return data;
            }
        }

        private async Task<string> SaveAudioDataToTempFileAsync(byte[] audioData)
        {
            // 一時ファイルにMP3を保存
            string tempPath = Path.Combine(Application.temporaryCachePath, "tempAdAudio.mp3");
            await File.WriteAllBytesAsync(tempPath, audioData);

            return tempPath;
        }
        
        private async Task<AudioClip> ConvertToAudioClipAsync(string audioPath)
        {
            // UnityWebRequestでAudioClipとしてロード
            using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip($"file://{audioPath}", AudioType.MPEG))
            {
                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await Task.Yield();
                }

                if (request.result != UnityWebRequest.Result.Success)
                {
                    AdMelSdkLogger.Error($"Failed to load AudioClip from file: {request.error}");
                    return null;
                }

                return DownloadHandlerAudioClip.GetContent(request);
            }
        }        

        private Sprite ConvertToSprite(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
            {
                AdMelSdkLogger.Error("Image data is null or empty.");
                return null;
            }

            Texture2D texture = new Texture2D(2, 2);
            if (texture.LoadImage(imageData))
            {
                return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }
            else
            {
                AdMelSdkLogger.Error("Failed to load Texture2D from image data.");
                return null;
            }
        }
    }
}