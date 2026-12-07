using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using NIM_Plugin.Json;
using NIM_Plugin.Node;

namespace NIM_LegacyNodePack.Nodes
{
    /// <summary>
    /// Baidu General Text Translation API node.
    /// ApiKey format: "appid:secretkey"
    /// FromLang / ToLang are ISO 639-1 / BCP-47 codes (I_Language.Code).
    /// </summary>
    public class BaiDuApi : I_Node
    {
        public int Type { get; set; } = 3;
        public string Name { get; set; } = "Baidu (General 1.0)";
        public bool IsSystemNode { get; set; } = false;

        private const string Url = "https://fanyi-api.baidu.com/api/trans/vip/translate";

        // Standard edition QPS = 1, throttle requests per instance
        private readonly object ThrottleLock = new object();
        private DateTime LastCall = DateTime.MinValue;
        private const int MinIntervalMs = 1100;

        private readonly Random Rnd = new Random();

        /// <summary>
        /// ISO code (key) -> Baidu code (value).
        /// Section 1: languages currently supported by the project.
        /// Section 2: reserved for future languages.
        /// Unlisted codes are passed through lower-cased.
        /// </summary>
        private readonly Dictionary<string, string> IsoToBaidu = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // ===== Section 1: currently supported =====
            { "en", "en" },        // English
            { "de", "de" },        // German
            { "fr", "fra" },       // French
            { "es", "spa" },       // Spanish
            { "it", "it" },        // Italian
            { "pt", "pt" },        // Portuguese
            { "pt-BR", "pot" },    // Brazilian Portuguese
            { "pl", "pl" },        // Polish
            { "tr", "tr" },        // Turkish
            { "vi", "vie" },       // Vietnamese
            { "id", "id" },        // Indonesian
            { "ru", "ru" },        // Russian
            { "uk", "ukr" },       // Ukrainian
            { "cs", "cs" },        // Czech
            { "hi", "hi" },        // Hindi
            { "ur", "urd" },       // Urdu
            { "fa", "per" },       // Persian
            { "ar", "ara" },       // Arabic
            { "zh-TW", "cht" },    // Traditional Chinese
            { "zh-CN", "zh" },     // Simplified Chinese
            { "ja", "jp" },        // Japanese
            { "ko", "kor" },       // Korean
            { "th", "th" },        // Thai

            // ===== Section 2: reserved =====
            // aliases
            { "zh", "zh" }, { "zh-Hans", "zh" }, { "zh-Hant", "cht" },
            { "yue", "yue" },      // Cantonese (non-ISO-639-1)
            { "wyw", "wyw" },      // Classical Chinese (non-ISO-639-1)
            { "auto", "auto" },

            // European
            { "el", "el" }, { "nl", "nl" }, { "bg", "bul" }, { "et", "est" }, { "da", "dan" },
            { "fi", "fin" }, { "ro", "rom" }, { "sl", "slo" }, { "sv", "swe" }, { "hu", "hu" },
            { "sk", "sk" }, { "hr", "hrv" }, { "lt", "lit" }, { "lv", "lav" }, { "no", "nor" },
            { "nb", "nob" }, { "nn", "nno" }, { "is", "ice" }, { "ga", "gle" }, { "cy", "wel" },
            { "mt", "mlt" }, { "mk", "mac" }, { "sq", "alb" }, { "sr", "srp" }, { "bs", "bos" },
            { "be", "bel" }, { "ca", "cat" }, { "gl", "glg" }, { "eu", "baq" }, { "la", "lat" },
            { "eo", "epo" }, { "fy", "fry" }, { "af", "afr" }, { "hy", "arm" }, { "ka", "geo" },
            { "oc", "oci" }, { "lb", "ltz" }, { "wa", "wln" },

            // Middle East / Central Asia
            { "he", "heb" }, { "ku", "kur" }, { "az", "aze" }, { "tg", "tgk" }, { "tt", "tat" },
            { "tk", "tuk" }, { "ky", "kir" }, { "ps", "pus" },

            // South / Southeast Asia
            { "bn", "ben" }, { "ne", "nep" }, { "si", "sin" }, { "ta", "tam" }, { "te", "tel" },
            { "kn", "kan" }, { "ml", "mal" }, { "mr", "mar" }, { "gu", "guj" }, { "pa", "pan" },
            { "as", "asm" }, { "or", "ori" }, { "sd", "snd" }, { "ms", "may" }, { "my", "bur" },
            { "km", "hkm" }, { "lo", "lao" }, { "tl", "tgl" }, { "jv", "jav" }, { "su", "sun" },
            { "mg", "mg" },

            // Africa / others
            { "sw", "swa" }, { "so", "som" }, { "am", "amh" }, { "xh", "xho" }, { "zu", "zul" },
            { "st", "sot" }, { "sn", "sna" }, { "yo", "yor" }, { "ig", "ibo" }, { "ha", "hau" },
            { "yi", "yid" }, { "ti", "tir" }, { "ht", "ht" }, { "mi", "mao" }, { "sm", "sm" },
        };

        private string MapLang(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang)) return "auto";
            lang = lang.Trim();
            string v;
            return IsoToBaidu.TryGetValue(lang, out v) ? v : lang.ToLowerInvariant();
        }

        private string Md5(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(32);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void Throttle()
        {
            lock (ThrottleLock)
            {
                double elapsed = (DateTime.Now - LastCall).TotalMilliseconds;
                if (elapsed < MinIntervalMs)
                    System.Threading.Thread.Sleep((int)(MinIntervalMs - elapsed));
                LastCall = DateTime.Now;
            }
        }

        private string NextSalt()
        {
            lock (ThrottleLock)
            {
                return Rnd.Next(10000, 99999).ToString();
            }
        }

        private bool TemporarilyDisabled = false;
        private const int MaxSameContentRetryCount = 2;
        private (int Key, int Count) StrCount = (0, 0);
        public string Call(string ApiKey, string SourceText, string FromLang, string ToLang, out string ResponseStr, string[] Proxy = null)
        {
            var GetHash = SourceText.GetHashCode();

            if (StrCount.Key.Equals(GetHash) || TemporarilyDisabled)
            {
                if (StrCount.Count >= MaxSameContentRetryCount)
                {
                    TemporarilyDisabled = true;
                    ResponseStr = string.Empty;
                    return string.Empty;
                }
            }

            ResponseStr = string.Empty;

            if (string.IsNullOrEmpty(SourceText))
                return string.Empty;

            if (string.IsNullOrWhiteSpace(ApiKey) || !ApiKey.Contains(":"))
                return "{\"error_code\":\"-1\",\"error_msg\":\"ApiKey format must be appid:secretkey\"}";

            int sep = ApiKey.IndexOf(':');
            string appId = ApiKey.Substring(0, sep).Trim();
            string secret = ApiKey.Substring(sep + 1).Trim();

            string from = MapLang(FromLang);
            string to = MapLang(ToLang);
            if (to == "auto") to = "zh";

            string salt = NextSalt();
            // sign uses raw q (no URL encode)
            string sign = Md5(appId + SourceText + salt + secret);

            var form = new Dictionary<string, string>
            {
                { "q", SourceText },
                { "from", from },
                { "to", to },
                { "appid", appId },
                { "salt", salt },
                { "sign", sign }
            };

            var handler = new HttpClientHandler();
            if (Proxy != null && Proxy.Length > 0 && !string.IsNullOrWhiteSpace(Proxy[0]))
            {
                var wp = new WebProxy(Proxy[0]);
                if (Proxy.Length > 2 && !string.IsNullOrEmpty(Proxy[1]))
                    wp.Credentials = new NetworkCredential(Proxy[1], Proxy[2]);
                handler.Proxy = wp;
                handler.UseProxy = true;
            }

            try
            {
                Throttle();

                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    using (var content = new FormUrlEncodedContent(form))
                    {
                        var resp = client.PostAsync(Url, content).GetAwaiter().GetResult();
                        string raw = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                        ResponseStr = ParseResult(raw);

                        if (StrCount.Key.Equals(GetHash))
                        {
                            StrCount.Count++;
                        }
                        else
                        {
                            StrCount.Key = GetHash;
                            StrCount.Count = 0;
                        }

                        return raw;
                    }
                }
            }
            catch (Exception ex)
            {
                ResponseStr = string.Empty;
                return "{\"error_code\":\"-2\",\"error_msg\":" + JsonConvert.ToString(ex.Message) + "}";
            }
        }

        private string ParseResult(string raw)
        {
            BaiduResponse Result;
            bool Ok = JsonPayload.TryDeserialize<BaiduResponse>(
                raw,
                value => value != null &&
                    string.IsNullOrEmpty(value.ErrorCode) &&
                    value.TransResult != null &&
                    value.TransResult.Length > 0,
                out Result);

            if (!Ok)
                return string.Empty;

            // multiple lines in q => multiple entries, rejoin with \n
            return string.Join("\n", Result.TransResult.Select(t => t != null ? t.Dst ?? string.Empty : string.Empty));
        }

        public class BaiduResponse
        {
            [JsonProperty("from")]
            public string From { get; set; }

            [JsonProperty("to")]
            public string To { get; set; }

            [JsonProperty("trans_result")]
            public BaiduTransItem[] TransResult { get; set; }

            /// <summary>Only present on error. Baidu returns it as a string (e.g. "54001").</summary>
            [JsonProperty("error_code")]
            public string ErrorCode { get; set; }

            [JsonProperty("error_msg")]
            public string ErrorMsg { get; set; }
        }

        public class BaiduTransItem
        {
            [JsonProperty("src")]
            public string Src { get; set; }

            [JsonProperty("dst")]
            public string Dst { get; set; }
        }
    }
}