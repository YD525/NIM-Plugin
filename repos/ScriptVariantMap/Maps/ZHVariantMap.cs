using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using NIM_Plugin.Core;
using NIM_Plugin.Interface.DB.Tables;
using ScriptVariantMap.ADO;

namespace ScriptVariantMap.Maps
{
    public enum ZHType
    {
        Null = 2, Traditional = 0, Simplified = 1
    }
    public class ZHConvertReturnJson
    {
        public int code { get; set; }
        public ZHConvertData data { get; set; }
        public string msg { get; set; }
        public ZHConvertRevisions revisions { get; set; }
        public float execTime { get; set; }
    }
    public class ZHConvertData
    {
        public string converter { get; set; }
        public string text { get; set; }
        public object diff { get; set; }
        public string textFormat { get; set; }
        public object[] usedModules { get; set; }
        public object[] jpTextStyles { get; set; }
    }
    public class ZHConvertRevisions
    {
        public string build { get; set; }
        public string msg { get; set; }
        public int time { get; set; }
    }
    public class ZHConvertJson
    {
        public string text { get; set; }
        public string apiKey { get; set; }
        public string ignoreTextStyles { get; set; }
        public string jpTextStyles { get; set; }
        public string jpTextConversionStrategy { get; set; }
        public string jpStyleConversionStrategy { get; set; }
        public string modules { get; set; }
        public string userPostReplace { get; set; }
        public string userPreReplace { get; set; }
        public string userProtectReplace { get; set; }
        public int diffCharLevel { get; set; }
        public int diffContextLines { get; set; }
        public int diffEnable { get; set; }
        public int diffIgnoreCase { get; set; }
        public int diffIgnoreWhiteSpaces { get; set; }
        public string diffTemplate { get; set; }
        public int cleanUpText { get; set; }
        public int ensureNewlineAtEof { get; set; }
        public int translateTabsToSpaces { get; set; }
        public int trimTrailingWhiteSpaces { get; set; }
        public int unifyLeadingHyphen { get; set; }
        public string converter { get; set; }
    }
    public class ZHVariantMap
    {
        private const string Host = "https://api.zhconvert.org";
        private const string UserAgentStr = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/144.0.0.0 Safari/537.36";
        private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);

        private static VariantMap CurrentMap = null;

        public static readonly HashSet<string> VariantAList =new HashSet<string>
        {
             // Thanks to 撒倫 for providing the comparison phrases.
             "麵", "隻", "彆", "穀", "製", "係", "鬥", "誌", "妳",

             // CHIOUSF
             "牠", "祂", "鉈",

             "書", "開", "關", "門", "間", "問",
             "聞", "閃", "閉", "閒", "閱", "隊",
             "陳", "險", "隨", "際", "陽", "陰",
             "電", "雲", "氣", "風", "飛", "頭",
             "頁", "顏", "額", "類", "題", "願",
             "聲", "響", "讓", "認", "識", "證",
             "讀", "說", "話", "講", "談", "變",
             "難", "歡", "觀", "覺", "覓", "親",
             "屬", "盡", "盜", "盧", "盪", "盞",
             "處", "應", "廣", "廳", "廢", "廟",
             "歷", "壓", "賣", "買", "貴", "費",
             "資", "賴", "賠", "賺", "贈", "贊",
             "權", "歲", "歸", "歐",
             "點", "熱", "無", "為", "烏", "焰",
             "燭", "燦", "爐", "爭", "爾", "牆",
             "狀", "獨", "獲", "環", "現", "產",
             "當", "畫", "異", "畢", "療", "發",
             "真", "眾", "睡", "瞭", "矯",
             "礦", "碼", "確", "礎", "禍", "離",
             "種", "稱", "穩", "積", "穫", "競",
             "筆", "築", "簡", "籌", "簽", "籠",
             "糧", "糾", "紀", "約", "紅", "納",
             "純", "紙", "級", "紛", "紹", "終",
             "經", "結", "絕", "統", "絲", "緊",
             "線", "練", "縱", "總", "績", "繼",
             "續", "纖", "缸", "罰", "羅", "羨",
             "義", "習", "翹", "翻", "職", "聽",
             "聯", "聰", "肅", "腦", "腳",
             "臉", "臨", "與", "興", "舉", "舊",
             "艦", "藝", "節", "範", "薦", "藍",
             "號", "計", "訂"
        };
        public static void Init()
        {
            var TraditionalChinese = PluginApi.FindLanguageByName("TraditionalChinese");
            var SimplifiedChinese = PluginApi.FindLanguageByName("SimplifiedChinese");

            if (TraditionalChinese != null && SimplifiedChinese != null)
            {
                CurrentMap = new VariantMap(
                SQL => SQLiteHelper.Instance.ExecuteQuery(SQL),
                SQL => SQLiteHelper.Instance.ExecuteNonQuery(SQL),
                SQL => SQLiteHelper.Instance.ExecuteScalar(SQL)
                );

                CurrentMap.Init(TraditionalChinese, SimplifiedChinese);

                PluginApi.RegisterMethod("IsTraditionalChinese", new Func<object[], string>((Parameters) =>
                {
                    if (Parameters != null)
                    {
                        if (Parameters.Length == 1)
                        {
                            try
                            {
                                return IsTraditionalChinese((string)Parameters[0]).ToString();
                            }
                            catch { }
                        }
                    }

                    return false.ToString();
                }));
                PluginApi.RegisterMethod("SimplifiedToTraditionalByReq", new Func<object[], string>((Parameters) =>
                {
                    if (Parameters != null)
                    {
                        if (Parameters.Length == 2)
                        {
                            try
                            {
                                return SimplifiedToTraditionalByReq((string)Parameters[0], (WebProxy)Parameters[1]);
                            }
                            catch { }
                        }
                    }

                    return null;
                }));
                PluginApi.RegisterMethod("TraditionalToSimplifiedByDB", new Func<object[], string>((Parameters) =>
                {
                    if (Parameters != null)
                    {
                        if (Parameters.Length == 1)
                        {
                            try
                            {
                                return TraditionalToSimplifiedByDB((string)Parameters[0]);
                            }
                            catch { }
                        }
                    }

                    return null;
                }));
                PluginApi.RegisterMethod("SimplifiedToTraditionalByDB", new Func<object[], string>((Parameters) =>
                {
                    if (Parameters != null)
                    {
                        if (Parameters.Length == 1)
                        {
                            try
                            {
                                return SimplifiedToTraditionalByDB((string)Parameters[0]);
                            }
                            catch { }
                        }
                    }

                    return null;
                }));
                PluginApi.RegisterMethod("ZHVariantMapAdd", new Func<object[], string>((Parameters) =>
                {
                    if (Parameters != null)
                    {
                        if (Parameters.Length == 2)
                        {
                            try
                            {
                                return ZHVariantMapAdd((string)Parameters[0], (string)Parameters[1]).ToString();
                            }
                            catch { }
                        }
                    }

                    return false.ToString();
                }));
            }
        }

        private static bool ZHVariantMapAdd(string VariantA,string VariantB)
        {
            if (VariantAList.Contains(VariantA) || VariantAList.Contains(VariantB))
            {
                return true;
            }

            return CurrentMap.Add(VariantA, VariantB);
        }
        private static string TraditionalToSimplifiedByDB(string VariantA)
        {
           return CurrentMap.ConvertVariant(VariantA, "VariantA", "VariantB");
        }
        private static string SimplifiedToTraditionalByDB(string VariantB)
        {
            return CurrentMap.ConvertVariant(VariantB, "VariantB", "VariantA");
        }

        private static bool IsTraditionalChinese(string VariantA)
        {
            if (VariantAList.Contains(VariantA))
            {
                return true;
            }

            if (CurrentMap.GetVariantA(VariantA))
            {
                return true;
            }

            return false;
        }

        public static string SimplifiedToTraditionalByReq(string Str, WebProxy Proxy)
        {
            ZHConvertJson ConvertJson = new ZHConvertJson();
            ConvertJson.apiKey = "";
            ConvertJson.cleanUpText = 0;
            ConvertJson.converter = "Taiwan";
            ConvertJson.diffCharLevel = 0;
            ConvertJson.diffContextLines = 1;
            ConvertJson.diffEnable = 1;
            ConvertJson.diffIgnoreCase = 0;
            ConvertJson.diffIgnoreWhiteSpaces = 0;
            ConvertJson.diffTemplate = "Inline";
            ConvertJson.ensureNewlineAtEof = 0;
            ConvertJson.ignoreTextStyles = "";
            ConvertJson.jpStyleConversionStrategy = "protectOnlySameOrigin";
            ConvertJson.jpTextConversionStrategy = "protectOnlySameOrigin";
            ConvertJson.jpTextStyles = "";
            ConvertJson.modules = "{\"ChineseVariant\":\"0\",\"Computer\":\"0\",\"EllipsisMark\":\"0\",\"EngNumFWToHW\":\"0\",\"GanToZuo\":\"-1\",\"Gundam\":\"0\",\"HunterXHunter\":\"0\",\"InternetSlang\":\"-1\",\"Mythbusters\":\"0\",\"Naruto\":\"0\",\"OnePiece\":\"0\",\"Pocketmon\":\"0\",\"ProperNoun\":\"-1\",\"QuotationMark\":\"0\",\"RemoveSpaces\":\"0\",\"Repeat\":\"-1\",\"RepeatAutoFix\":\"-1\",\"Smooth\":\"-1\",\"TengTong\":\"0\",\"TransliterationToTranslation\":\"0\",\"Typo\":\"-1\",\"Unit\":\"-1\",\"VioletEvergarden\":\"0\"}";
            ConvertJson.text = Str;
            ConvertJson.translateTabsToSpaces = -1;
            ConvertJson.trimTrailingWhiteSpaces = 0;
            ConvertJson.unifyLeadingHyphen = 0;
            ConvertJson.userPostReplace = "";
            ConvertJson.userPreReplace = "";
            ConvertJson.userProtectReplace = "";

            return new ZHVariantMap().SimplifiedToTraditionalByReq(ConvertJson, Proxy);
        }
        //https://docs.zhconvert.org/license/
        public string SimplifiedToTraditionalByReq(ZHConvertJson Convert, WebProxy Proxy)
        {
            try
            {
                string Json = JsonConvert.SerializeObject(Convert);
                byte[] Body = Utf8NoBom.GetBytes(Json);

                string GetResult = Send("POST", Host + "/convert", Body, Proxy, 60000);

                ZHConvertReturnJson GetReturn;
                if (!TryParseResponse(GetResult, out GetReturn))
                    return string.Empty;

                if (GetReturn.data != null && GetReturn.code == 0)
                {
                    if (GetReturn.data.text != null)
                    {
                        if (GetReturn.data.text.Length > 0)
                        {
                            return GetReturn.data.text;
                        }
                    }
                }
            }
            catch { }

            return "";
        }

        private string Send(string Method, string Url, byte[] Body, WebProxy Proxy, int Timeout)
        {
            HttpWebRequest Req = (HttpWebRequest)WebRequest.Create(Url);
            Req.Method = Method;
            Req.UserAgent = UserAgentStr;
            Req.Accept = "*/*";
            Req.Referer = "https://zhconvert.org/";
            Req.Timeout = Timeout;
            Req.ReadWriteTimeout = Timeout;
            Req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            Req.Proxy = Proxy;

            Req.Headers["sec-ch-ua"] = "Not(A:Brand\";v=\"8\", \"Chromium\";v=\"144\", \"Google Chrome\";v=\"144";
            Req.Headers["sec-ch-ua-mobile"] = "?0";
            Req.Headers["Origin"] = "https://zhconvert.org";
            Req.Headers["Sec-Fetch-Site"] = "same-site";
            Req.Headers["Sec-Fetch-Mode"] = "cors";
            Req.Headers["Sec-Fetch-Dest"] = "empty";
            Req.Headers["Accept-Language"] = "en-GB,en-US;q=0.9,en;q=0.8,zh-CN;q=0.7,zh;q=0.6";
            Req.Headers["Accept-Encoding"] = "gzip, deflate";

            if (Body != null)
            {
                Req.ContentType = "application/json";
                Req.ContentLength = Body.Length;
                using (Stream ReqStream = Req.GetRequestStream())
                {
                    ReqStream.Write(Body, 0, Body.Length);
                }
            }

            try
            {
                using (HttpWebResponse Resp = (HttpWebResponse)Req.GetResponse())
                using (Stream RespStream = Resp.GetResponseStream())
                using (StreamReader Reader = new StreamReader(RespStream, Encoding.UTF8))
                {
                    return Reader.ReadToEnd();
                }
            }
            catch (WebException ex) when (ex.Response != null)
            {
                string ErrBody;
                using (ex.Response)
                using (Stream ErrStream = ex.Response.GetResponseStream())
                using (StreamReader Reader = new StreamReader(ErrStream, Encoding.UTF8))
                {
                    ErrBody = Reader.ReadToEnd();
                }

                throw new InvalidOperationException("ZHConvert HTTP error (" + Url + "): " + ErrBody, ex);
            }
        }

        /// <summary>Parses a bounded conversion response and validates its required text field.</summary>
        /// <param name="Json">The untrusted provider response.</param>
        /// <param name="Result">Receives the validated response, or <c>null</c> on failure.</param>
        /// <returns><c>true</c> when the provider reports success with non-empty converted text.</returns>
        internal static bool TryParseResponse(string Json, out ZHConvertReturnJson Result)
        {
            return NIM_Plugin.Json.JsonPayload.TryDeserialize(
                Json,
                Value => Value != null &&
                    Value.code == 0 &&
                    Value.data != null &&
                    !string.IsNullOrWhiteSpace(Value.data.text),
                out Result);
        }
    }
}
