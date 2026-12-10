using System;
using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using NIM_Plugin.Json;
using NIM_Plugin.Node;

namespace NIM_LegacyNodePack.Nodes
{
    /// <summary>
    /// Google Cloud Translation - Basic (v2) node.
    /// ApiKey format: a Google Cloud API key, sent as the "key" query parameter.
    /// FromLang / ToLang are ISO 639-1 / BCP-47 codes (I_Language.Code).
    /// FromLang empty or "auto" lets the service detect the source language.
    /// </summary>
    public class GoogleApi : I_Node
    {
        public int Type { get; set; } = 3;
        public string Name { get; set; } = "Google (Basic 2.0)";
        public bool IsSystemNode { get; set; } = false;

        public string Endpoint { get; set; } = "https://translation.googleapis.com/language/translate/v2";

        public int TimeoutMs { get; set; } = 30000;

        /// <summary>
        /// When true, sends format=html so tags in the source text are preserved and only the
        /// text between them is translated. When false, format=text is used.
        /// Note: in html mode the service may return HTML entities (e.g. &amp;#39;) in the result.
        /// </summary>
        public bool Html { get; set; } = true;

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

            string from = (FromLang ?? string.Empty).Trim();
            if (string.Equals(from, "auto", StringComparison.OrdinalIgnoreCase))
                from = string.Empty;

            GoogleRequest Request = new GoogleRequest();
            Request.Q = SourceText;
            Request.Target = (ToLang ?? string.Empty).Trim();
            Request.Source = from.Length > 0 ? from : null;
            Request.Format = Html ? "html" : "text";

            string Json = JsonConvert.SerializeObject(Request, Formatting.None);
            string Url = Endpoint + "?key=" + Uri.EscapeDataString(ApiKey.Trim());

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
                using (HttpRequestMessage Req = new HttpRequestMessage(HttpMethod.Post, Url))
                {
                    Client.Timeout = TimeSpan.FromMilliseconds(TimeoutMs);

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
            GoogleResponse Result;
            bool Ok = JsonPayload.TryDeserialize<GoogleResponse>(
                raw,
                value => value != null &&
                    value.Data != null &&
                    value.Data.Translations != null &&
                    value.Data.Translations.Length > 0 &&
                    value.Data.Translations[0] != null &&
                    value.Data.Translations[0].TranslatedText != null,
                out Result);

            // An error body has "error" instead of "data", so it fails here and yields an empty string.
            return Ok ? Result.Data.Translations[0].TranslatedText : string.Empty;
        }

        public class GoogleRequest
        {
            [JsonProperty("q")]
            public string Q { get; set; }

            [JsonProperty("target")]
            public string Target { get; set; }

            [JsonProperty("source", NullValueHandling = NullValueHandling.Ignore)]
            public string Source { get; set; }

            [JsonProperty("format")]
            public string Format { get; set; }
        }

        public class GoogleResponse
        {
            [JsonProperty("data")]
            public GoogleData Data { get; set; }
        }

        public class GoogleData
        {
            [JsonProperty("translations")]
            public GoogleTranslation[] Translations { get; set; }
        }

        public class GoogleTranslation
        {
            [JsonProperty("translatedText")]
            public string TranslatedText { get; set; }

            /// <summary>Only present when no source language was passed.</summary>
            [JsonProperty("detectedSourceLanguage")]
            public string DetectedSourceLanguage { get; set; }
        }
    }
}