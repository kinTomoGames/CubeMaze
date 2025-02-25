using System.Collections.Generic;
using UnityEngine;

namespace AdMel
{
    /// <summary>
    /// Represents the data associated with an advertisement in the AdMel SDK.
    /// Contains properties for media files, tracking URLs, and related resources.
    /// </summary>    
    public class AdMelData
    {
        /// <summary>
        /// URL of the media file associated with the ad.
        /// </summary>        
        public string MediaFileUrl { get; set; }

        /// <summary>
        /// URL to be opened when the ad is clicked.
        /// </summary>        
        public string ClickThroughUrl { get; set; }

        public string ImpressionUrl { get; set; }

        /// <summary>
        /// URL to be called when 0% of the ad's playback progress is reached.
        /// </summary>        
        public string Progress0Url { get; set; }

        /// <summary>
        /// URL to be called when 25% of the ad's playback progress is reached.
        /// </summary>        
        public string Progress25Url { get; set; }

        /// <summary>
        /// URL to be called when 50% of the ad's playback progress is reached.
        /// </summary>        
        public string Progress50Url { get; set; }

        /// <summary>
        /// URL to be called when 75% of the ad's playback progress is reached.
        /// </summary>        
        public string Progress75Url { get; set; }

        /// <summary>
        /// URL to be called when the ad playback is completed.
        /// </summary>        
        public string CompleteUrl { get; set; }

        /// <summary>
        /// URL of the static resource (e.g., an image) associated with the ad.
        /// </summary>        
        public string StaticResourceUrl { get; set; }

        /// <summary>
        /// URL to be opened when a companion ad is clicked.
        /// </summary>        
        public string CompanionClickThroughUrl { get; set; }

        /// <summary>
        /// Local file path of the media file (used for resource management).
        /// </summary>        
        public string MediaFilePath { get; set; }

#if UNITY_EDITOR

        /// <summary>
        /// The media file loaded as an AudioClip (used in the Unity Editor).
        /// </summary>        
        public AudioClip MediaFileClip { get; set; }
#endif

        /// <summary>
        /// The static resource loaded as a Sprite.
        /// </summary>        
        public Sprite StaticResourceSprite { get; set; }

        /// <summary>
        /// Retrieves a dictionary containing progress percentages and their corresponding URLs.
        /// </summary>
        /// <returns>
        /// A dictionary where the key is the progress percentage (as a float) and the value is the URL.
        /// </returns>        
        public Dictionary<float, string> GetProgressUrls()
        {
            var progressUrls = new Dictionary<float, string>();

            if (!string.IsNullOrEmpty(ImpressionUrl))
            {
                progressUrls[0.00f] = ImpressionUrl;
            }

            if (!string.IsNullOrEmpty(Progress0Url))
            {
                progressUrls[0.01f] = Progress0Url;
            }

            if (!string.IsNullOrEmpty(Progress25Url))
            {
                progressUrls[0.25f] = Progress25Url;
            }

            if (!string.IsNullOrEmpty(Progress50Url))
            {
                progressUrls[0.50f] = Progress50Url;
            }

            if (!string.IsNullOrEmpty(Progress75Url))
            {
                progressUrls[0.75f] = Progress75Url;
            }

            if (!string.IsNullOrEmpty(CompleteUrl))
            {
                progressUrls[0.99f] = CompleteUrl;
            }

            return progressUrls;
        }

        /// <summary>
        /// Returns a debug string that summarizes the ad's data for logging purposes.
        /// </summary>
        /// <returns>
        /// A formatted string containing details of the ad's data.
        /// </returns>        
        public string ToDebugString()
        {
            return $"--- Ad Data Debug Info ---\n" +
                   $"MediaFile URL: {MediaFileUrl ?? "N/A"}\n" +
                   $"ClickThrough URL: {ClickThroughUrl ?? "N/A"}\n" +
                   $"Impression URL: {ImpressionUrl ?? "N/A"}\n" +
                   $"Progress 0%: {Progress0Url ?? "N/A"}\n" +
                   $"Progress 25%: {Progress25Url ?? "N/A"}\n" +
                   $"Progress 50%: {Progress50Url ?? "N/A"}\n" +
                   $"Progress 75%: {Progress75Url ?? "N/A"}\n" +
                   $"Complete: {CompleteUrl ?? "N/A"}\n" +
                   $"StaticResource URL: {StaticResourceUrl ?? "N/A"}\n" +
                   $"CompanionClickThrough URL: {CompanionClickThroughUrl ?? "N/A"}\n" +
                   $"---------------------------";
        }
    }
}