using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AdMel
{
    public static class AdMelXmlLoader
    {
        public static async Task<XDocument> LoadAdXmlAsync(string url)
        {
            try
            {
                AdMelSdkLogger.Debug($"Requesting Ad XML from: {url}");

                string xmlContent = await AdMelSdkNetworkManager.SendRequestAsync(url);

                if (string.IsNullOrEmpty(xmlContent))
                {
                    return null;
                }
                
                XDocument adXml = XDocument.Parse(xmlContent);
                return adXml;
                
            }
            catch (Exception ex)
            {
                AdMelSdkLogger.Error($"Failed to load Ad XML: {ex.Message}");
                return null;
            }
        }
    }
}