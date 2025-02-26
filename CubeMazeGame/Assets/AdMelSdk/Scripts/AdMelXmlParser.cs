using System.Linq;
using System.Xml.Linq;
using UnityEngine;

namespace AdMel
{
    public static class AdMelXmlParser
    {
        public static AdMelData Parse(XDocument xmlDoc)
        {
            if (xmlDoc == null)
            {
                AdMelSdkLogger.Error("AdMelXmlParser: XML document is null");
                return null;
            }

            // Define the namespace
            XNamespace ns = "http://www.iab.com/VAST";
            var adMelData = new AdMelData();

            try
            {
                adMelData.MediaFileUrl = xmlDoc.Descendants(ns + "MediaFile").FirstOrDefault()?.Value.Trim();
                adMelData.ClickThroughUrl = xmlDoc.Descendants(ns + "ClickThrough").FirstOrDefault()?.Value.Trim();

                var trackingEvents = xmlDoc.Descendants(ns + "Tracking");

                foreach (var tracking in trackingEvents)
                {
                    string eventType = tracking.Attribute("event")?.Value;
                    string offset = tracking.Attribute("offset")?.Value;
                    string url = tracking.Value.Trim();

                    if (string.IsNullOrEmpty(url))
                    {
                        continue;
                    }

                    if (eventType == "start")
                    {
                        adMelData.Progress0Url = url;
                    }
                    else if (eventType == "firstQuartile")
                    {
                        adMelData.Progress25Url = url;
                    }
                    else if (eventType == "midpoint")
                    {
                        adMelData.Progress50Url = url;
                    }
                    else if (eventType == "thirdQuartile")
                    {
                        adMelData.Progress75Url = url;
                    }
                    else if (eventType == "complete")
                    {
                        adMelData.CompleteUrl = url;
                    }
                }

                var impression = xmlDoc.Descendants(ns + "Impression").FirstOrDefault();

                if (impression != null)
                {
                    adMelData.ImpressionUrl = impression.Value.Trim();
                }

                adMelData.StaticResourceUrl = xmlDoc.Descendants(ns + "StaticResource").FirstOrDefault()?.Value.Trim();

                adMelData.CompanionClickThroughUrl =
                    xmlDoc.Descendants(ns + "CompanionClickThrough").FirstOrDefault()?.Value.Trim();
            }
            catch (System.Exception ex)
            {
                AdMelSdkLogger.Error($"AdXmlParser: Failed to parse XMl - {ex.Message}");
            }

            return adMelData;
        }
    }
}