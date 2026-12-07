using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using NIM_Plugin.Json;
using NIM_Plugin.Node;

namespace NIM_LegacyNodePack.Nodes
{
    /// <summary>
    /// Microsoft (Azure) Translator Text API v3.0 node.
    /// ApiKey format: "key" (global resource) or "key:region" (regional / multi-service resource).
    /// FromLang / ToLang are ISO 639-1 / BCP-47 codes (I_Language.Code).
    /// FromLang empty or "auto" lets the service detect the source language.
    /// </summary>
    public class MicrosoftApi : I_Node
    {
        public int Type { get; set; } = 3;
        public string Name { get; set; } = "Microsoft (Azure 3.0)";
        public bool IsSystemNode { get; set; } = false;

        /// <summary>
        /// Service endpoint without trailing slash. Global: https://api.cognitive.microsofttranslator.com,
        /// Azure China: https://api.translator.azure.cn
        /// </summary>
        public string Endpoint { get; set; } = "https://api.cognitive.microsofttranslator.com";

        public int TimeoutMs { get; set; } = 30000;

        /// <summary>
        /// When true, sends textType=html so tags in the source text are preserved and only the
        /// text between them is translated. When false, textType=plain (service default) is used.
        /// Note: in html mode a literal '&lt;' or '&amp;' in plain text may be treated as markup.
        /// </summary>
        public bool Html { get; set; } = true;

        /// <summary>The entire request text can't exceed 50,000 characters including spaces.</summary>
        private const int MaxChars = 50000;

        /// <summary>
        /// ISO code (key) -> Microsoft code (value).
        /// Microsoft uses standard codes for almost everything, so only codes that differ are listed.
        /// Unlisted codes are passed through unchanged.
        /// </summary>
        private readonly Dictionary<string, string> IsoToMicrosoft = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // ===== Section 1: currently supported (only the ones that differ) =====
            { "pt", "pt-pt" },      // Portuguese (Portugal)   NOTE: Microsoft "pt" = Brazil
            { "pt-BR", "pt" },      // Brazilian Portuguese
            { "zh-TW", "zh-Hant" }, // Traditional Chinese
            { "zh-CN", "zh-Hans" }, // Simplified Chinese

            // ===== Section 2: reserved =====
            { "zh", "zh-Hans" },
            { "pt-PT", "pt-pt" },
            { "fr-CA", "fr-ca" },
            { "wyw", "lzh" },       // Classical Chinese (Baidu-style alias)
            { "no", "nb" },         // Norwegian
            { "nn", "nb" },
            { "tl", "fil" },        // Filipino
            { "sr", "sr-Cyrl" },    // Serbian (Cyrillic); use sr-Latn directly for Latin
            { "mn", "mn-Cyrl" },    // Mongolian (Cyrillic)
            { "hmn", "mww" },       // Hmong Daw
        };

        private string MapLang(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang)) return string.Empty;
            lang = lang.Trim();
            string v;
            return IsoToMicrosoft.TryGetValue(lang, out v) ? v : lang;
        }

        private const int MaxSameContentRetryCount = 5;
        private (int Key, int Count) StrCount = (0, 0);

        public string Call(string ApiKey, string SourceText, string FromLang, string ToLang, out string ResponseStr, string[] Proxy = null)
        {
            var GetHash = SourceText.GetHashCode();

            if (StrCount.Key.Equals(GetHash))
            {
                if (StrCount.Count >= MaxSameContentRetryCount)
                {
                    ResponseStr = string.Empty;
                    return string.Empty;
                }
            }

            ResponseStr = string.Empty;

            if (string.IsNullOrEmpty(SourceText))
                return string.Empty;

            if (string.IsNullOrWhiteSpace(ApiKey))
                return "{\"error\":{\"code\":-1,\"message\":\"ApiKey is empty\"}}";

            if (SourceText.Length > MaxChars)
                return "{\"error\":{\"code\":-3,\"message\":\"Text exceeds 50000 characters\"}}";

            // "key" or "key:region"
            string key = ApiKey.Trim();
            string region = string.Empty;
            int sep = key.IndexOf(':');
            if (sep >= 0)
            {
                region = key.Substring(sep + 1).Trim();
                key = key.Substring(0, sep).Trim();
            }

            string from = MapLang(FromLang);
            if (string.Equals(from, "auto", StringComparison.OrdinalIgnoreCase))
                from = string.Empty;
            string to = MapLang(ToLang);

            StringBuilder Query = new StringBuilder();
            Query.Append(Endpoint.TrimEnd('/')).Append("/translate?api-version=3.0");
            Query.Append("&to=").Append(Uri.EscapeDataString(to));
            if (from.Length > 0)
                Query.Append("&from=").Append(Uri.EscapeDataString(from));
            Query.Append("&textType=").Append(Html ? "html" : "plain");

            string Json = JsonConvert.SerializeObject(
                new List<MicrosoftRequestItem> { new MicrosoftRequestItem { Text = SourceText } },
                Formatting.None);

            HttpClientHandler Handler = new HttpClientHandler();
            if (Proxy != null && Proxy.Length > 0 && !string.IsNullOrWhiteSpace(Proxy[0]))
            {
                WebProxy NProxy = new WebProxy(Proxy[0]);
                if (Proxy.Length > 2 && !string.IsNullOrEmpty(Proxy[1]))
                    NProxy.Credentials = new NetworkCredential(Proxy[1], Proxy[2]);
                Handler.Proxy = NProxy;
                Handler.UseProxy = true;
            }

            try
            {
                using (HttpClient Client = new HttpClient(Handler))
                using (HttpRequestMessage Req = new HttpRequestMessage(HttpMethod.Post, Query.ToString()))
                {
                    Client.Timeout = TimeSpan.FromMilliseconds(TimeoutMs);

                    Req.Headers.Add("Ocp-Apim-Subscription-Key", key);
                    if (region.Length > 0)
                        Req.Headers.Add("Ocp-Apim-Subscription-Region", region);
                    Req.Content = new StringContent(Json, new UTF8Encoding(false), "application/json");

                    HttpResponseMessage Resp = Client.SendAsync(Req).GetAwaiter().GetResult();
                    string Raw = Resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    ResponseStr = ParseResult(Raw);

                    if (StrCount.Key.Equals(GetHash))
                    {
                        StrCount.Count++;
                    }
                    else
                    {
                        StrCount.Key = GetHash;
                        StrCount.Count = 0;
                    }

                    return Raw;
                }
            }
            catch (Exception ex)
            {
                ResponseStr = string.Empty;
                return "{\"error\":{\"code\":-2,\"message\":" + JsonConvert.ToString(ex.Message) + "}}";
            }
        }

        private string ParseResult(string raw)
        {
            MicrosoftResult[] Result;
            bool Ok = JsonPayload.TryDeserialize<MicrosoftResult[]>(
                raw,
                value => value != null &&
                    value.Length > 0 &&
                    value[0] != null &&
                    value[0].Translations != null &&
                    value[0].Translations.Length > 0 &&
                    value[0].Translations[0] != null &&
                    value[0].Translations[0].Text != null,
                out Result);

            // An error body is a JSON object, not an array, so it fails here and yields an empty string.
            return Ok ? Result[0].Translations[0].Text : string.Empty;
        }

        public class MicrosoftRequestItem
        {
            [JsonProperty("Text")]
            public string Text { get; set; }
        }

        public class MicrosoftResult
        {
            /// <summary>Only present when language auto-detection was requested.</summary>
            [JsonProperty("detectedLanguage")]
            public MicrosoftDetectedLanguage DetectedLanguage { get; set; }

            [JsonProperty("translations")]
            public MicrosoftTranslation[] Translations { get; set; }
        }

        public class MicrosoftDetectedLanguage
        {
            [JsonProperty("language")]
            public string Language { get; set; }

            [JsonProperty("score")]
            public double Score { get; set; }
        }

        public class MicrosoftTranslation
        {
            [JsonProperty("text")]
            public string Text { get; set; }

            [JsonProperty("to")]
            public string To { get; set; }
        }
    }
}