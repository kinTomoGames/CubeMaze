using System.Threading.Tasks;
using UnityEngine;

namespace AdMel
{
    public interface IAdMelSdkHandler
    {
        /// <summary>
        /// Initializes the SDK by setting the appropriate platform handler 
        /// and calling its initialization logic.
        /// </summary>
        void Initialize(AdMelSdkEnvironment environment);

        /// <summary>
        /// Enables automatic refresh of advertisements.
        /// </summary>
        void EnableAutoRefresh();

        /// <summary>
        /// Disables automatic refresh of advertisements.
        /// </summary>
        void DisableAutoRefresh();

        /// <summary>
        /// Updates the SlotId associated with the ad placement.
        /// </summary>
        /// <param name="slotId">The new SlotId</param>
        void UpdateSlotId(string slotId);

        /// <summary>
        /// Loads an advertisement. 
        /// This method requires the SDK to be initialized.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement.</param>
        void LoadAd(string slotId);

        /// <summary>
        /// Displays an advertisement in the specified position with an optional offset.
        /// </summary>
        /// <param name="slotId">The SlotId associated with the ad placement</param>
        /// <param name="position">The position where the ad should be displayed (TopLeft, TopRight, BottomLeft, BottomRight)</param>
        /// <param name="offset">Optional offset from the specified position. If not provided, default offset will be used</param>
        void ShowAd(string slotId, AdPosition position, Vector2 offset);

        /// <summary>
        /// Checks if the SDK has been initialized.
        /// </summary>
        /// <returns>Returns true if the SDK has been initialized, false otherwise</returns>
        bool IsInitialized();

        /// <summary>
        /// Checks if the ad has been loaded.
        /// </summary>
        /// <returns>Returns true if the ad has been loaded, false otherwise</returns>
        bool IsAdLoaded();

        /// <summary>
        /// Checks if auto-refresh is enabled.
        /// </summary>
        /// <returns>Returns true if auto-refresh is enabled, false otherwise</returns>
        bool IsAutoRefreshEnabled();

        /// <summary>
        /// Checks if an advertisement is currently being shown.
        /// </summary>
        /// <returns>Returns true if an ad is currently showing, false otherwise</returns>
        bool IsAdShowing();

        /// <summary>
        /// Forcefully stops the currently playing advertisement.
        /// </summary>
        void StopAd();

    }
}