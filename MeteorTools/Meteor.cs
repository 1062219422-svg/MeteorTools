using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Meteor
{
    public class Meteor
    {

        public static string GetVersion()
        {
            string Content = "";
             Content = "程序集版本：" +System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString() + "\n";
            Content += "编译时间:"+System.IO.File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location) + "\n"; ;
            return Content;
        }

        /// <summary>
        /// RSA加密，使用公钥加密
        /// </summary>
        /// <param name="str">需要加密的明文</param>
        /// <param name="Key">公共密钥</param>
        /// <returns>密码base64</returns>
        [Obsolete]
        public static string Encrypt(string str, string Key)
        {
            byte[] buffer = Encoding.GetEncoding(65001).GetBytes(str); // 将明文转换为byte[]

            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
            rSACryptoServiceProvider.FromXmlString(Key); // 将钥匙载入进RSA实例中
            
            // 加密后的数据就是一个byte[] 数组,可以以 文件的形式保存 或 别的形式(网上很多教程,使用Base64进行编码化保存)
            byte[] EncryptBuffer = rSACryptoServiceProvider.Encrypt(buffer, false); // 进行加密
            string EncryptBase64 = Convert.ToBase64String(EncryptBuffer); // 如果使用base64进行明文化，在解密时 需要再次将base64 转换为byte[]

            //Console.WriteLine(EncryptBase64);
            return EncryptBase64;
        }
        /// <summary>
        /// RSA解密
        /// </summary>
        /// <param name="base64String">密码</param>
        /// <param name="Key">私钥密钥</param>
        /// <returns>解密数据</returns>
        [Obsolete]
        public static string Decrypt(string base64String, string Key)
        {
            byte[] buffer = Convert.FromBase64String(base64String);
            RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
            rSACryptoServiceProvider.FromXmlString(Key); // 将密钥载入
                                                            // 解密后得到一个byte[] 数组
            byte[] DecryptBuffer = rSACryptoServiceProvider.Decrypt(buffer, false); // 进行解密
            string str = Encoding.GetEncoding(65001).GetString(DecryptBuffer); // 将byte[]转换为明文
            
            return str;
        }
        /// <summary>
        /// 根据时间戳返回指定的时间对象
        /// </summary>
        /// <param name="TimeStamps">1970年1月1日以来的秒</param>
        /// <returns>指定秒数过后的时间</returns>
        public static DateTime StampsToDateTime(long TimeStamps)
        {
            DateTime dt0 = new DateTime(1970, 1, 1);
            return dt0.AddSeconds(TimeStamps);
        }
        /// <summary>
        /// 获取时间对象的时间戳
        /// </summary>
        /// <param name="dt">时间对象</param>
        /// <returns>1970年1月1日至指定时间的秒数</returns>
        public static long GetTimeStamps(DateTime dt)
        {
            DateTime dt0 = new DateTime(1970, 1, 1);
            TimeSpan ts = new TimeSpan(dt.Ticks - dt0.Ticks);
            return ((long)ts.TotalSeconds);
        }

        /// 获取大写的MD5签名结果
        /// </summary>
        /// <param name="encypStr"></param>
        /// <param name="charset"></param>
        /// <returns></returns>
        public static string GetMD5(string encypStr)
        {
            string retStr;
            MD5CryptoServiceProvider m5 = new MD5CryptoServiceProvider();

            //创建md5对象
            byte[] inputBye;
            byte[] outputBye;

            //使用GB2312编码方式把字符串转化为字节数组．
            try
            {
                inputBye = Encoding.GetEncoding(65001).GetBytes(encypStr);
            }
            catch (Exception ex)
            {
                inputBye = Encoding.GetEncoding("GB2312").GetBytes(encypStr);
            }
            outputBye = m5.ComputeHash(inputBye);
            m5.Clear();
            retStr = System.BitConverter.ToString(outputBye);
            retStr = retStr.Replace("-", "").ToLower();
            return retStr;
        }



    }

    /// <summary>
    /// Meteor加解密
    /// </summary>
    public class MeteorEncrypt
    {
        /// <summary>
        /// 工作模式
        /// </summary>
        private Mode mode;
        /// <summary>
        /// AES工作密钥
        /// </summary>
        private string AES_Password;
        /// <summary>
        /// RSA工作密钥
        /// </summary>
        private string RSA_Key;
        /// <summary>
        /// RSA是否为私钥
        /// </summary>
        bool RSA_isPrivateKey = false;
        public enum Mode
        {
            /// <summary>
            /// RSA加解密
            /// </summary>
            RSA,
            /// <summary>
            /// AES
            /// </summary>
            AES,
        }

        #region AES加密可选
        /// <summary>
        /// AES加密模式
        /// </summary>
        public CipherMode AES_MODE=CipherMode.CBC;
        private byte[] _AES_IV=null;
        /// <summary>
        /// AES的向量
        /// </summary>
        public string AES_IV
        {
            set 
            {
                _AES_IV=Encoding.UTF8.GetBytes(value);
            }
        }
        
        #endregion

        private MeteorEncrypt()
        {
        }
        /// <summary>
        /// 生成AES密码
        /// </summary>
        public static void GenerateAESPassword(out string Password)
        {
            Password=GenerateAESPassword();
        }
        /// <summary>
        /// 生成AES引擎,AES密码不足位数的会自动补0，向量IV可自行设置也可自动生成，IV会自动补'0',未设置会同密码
        /// </summary>
        /// <param name="Password">密码</param>
        /// <returns>MeteorEncrypt对象</returns>
        public static MeteorEncrypt Init_AES(string Password)
        {
            MeteorEncrypt meteorEncrypt = new MeteorEncrypt();
            meteorEncrypt.mode = Mode.AES;
            meteorEncrypt.AES_Password=Password;
            return meteorEncrypt;
        }
        /// <summary>
        /// 初始化RSA加密引擎
        /// </summary>
        /// <param name="Key">密钥可以是公钥也可以是私钥</param>
        /// <returns>初始化好的加密引擎</returns>
        public static MeteorEncrypt Init_RSA(string Key)
        {
            MeteorEncrypt meteorEncrypt = new MeteorEncrypt();
            meteorEncrypt.mode = Mode.RSA;
            meteorEncrypt.RSA_Key = Key;
            if (Key.IndexOf("PRIVATE")>=0)
            {
                //是私钥
                meteorEncrypt.RSA_isPrivateKey = true;
            }
            return meteorEncrypt;
        }
        
        /// <summary>
        /// 自动化加密对象
        /// </summary>
        /// <param name="Content">加密对象</param>
        /// <returns>加密后的base64</returns>
        public string Encrypt(object Content)
        {
            switch (mode)   
            {
                case Mode.RSA:
                    return RSA_Encrypt(JsonConvert.SerializeObject(Content));
                case Mode.AES:
                    return AES_Encrypt(JsonConvert.SerializeObject(Content));
                default:
                    break;
            }
            return "";
        }
        /// <summary>
        /// AES加密
        /// </summary>
        /// <param name="Content">明文</param>
        /// <returns>加密后base64文本</returns>
        private string AES_Encrypt(string Content)
        {
            try
            {
                byte[] byCon = Encoding.UTF8.GetBytes(Content);
                int AES_Password_Length = System.Text.Encoding.Default.GetByteCount(AES_Password);
                int zh_cn_delta = AES_Password_Length - AES_Password.Length;
                if (zh_cn_delta>0)
                {
                    throw new Exception("密码不正确，存在非ANSI字符");
                }
                if (AES_Password_Length <= 16)
                {
                    AES_Password = AES_Password.PadRight(16- zh_cn_delta, '0');
                }
                else if (AES_Password_Length <= 24)
                {
                    AES_Password = AES_Password.PadRight(24 - zh_cn_delta, '0');
                }
                else if (AES_Password_Length <= 32)
                {
                    AES_Password = AES_Password.PadRight(32 - zh_cn_delta, '0');
                }
                else
                {
                    AES_Password=AES_Password.Substring(0, 32 - zh_cn_delta);
                }
                if (_AES_IV!=null)
                {
                    List<byte> IV_Tmp = new List<byte>(_AES_IV);
                    for (int i = IV_Tmp.Count; i < AES_Password.Length; i++)
                    {
                        IV_Tmp.Add((byte)'0');
                    }
                    if (IV_Tmp.Count>AES_Password.Length)
                    {
                        IV_Tmp.RemoveRange(AES_Password.Length, IV_Tmp.Count - AES_Password.Length);
                    }
                    _AES_IV = IV_Tmp.ToArray();
                }
                var rm = new RijndaelManaged
                {
                    BlockSize = Encoding.UTF8.GetBytes(this.AES_Password).Length * 8,
                    IV = _AES_IV == null ? Encoding.UTF8.GetBytes(this.AES_Password) : _AES_IV,
                    Key = Encoding.UTF8.GetBytes(this.AES_Password),
                    Mode = AES_MODE,
                    Padding = PaddingMode.PKCS7
                };
                ICryptoTransform cTransform = rm.CreateEncryptor();
                byte[] resultArray = cTransform.TransformFinalBlock(byCon, 0, byCon.Length);
                return Convert.ToBase64String(resultArray, 0, resultArray.Length);
            }
            catch (Exception ex)
            {
                //传递异常
                throw ex;
            }
        }
        /// <summary>
        /// AES解密
        /// </summary>
        /// <param name="EncryptionData">加密后数据base64</param>
        /// <returns>解密后的对象JSON</returns>
        private string AES_Decrypt(string EncryptionData)
        {
            try
            {
                byte[] byCon = Convert.FromBase64String(EncryptionData);
                int AES_Password_Length = System.Text.Encoding.Default.GetByteCount(AES_Password);
                int zh_cn_delta = AES_Password_Length - AES_Password.Length;
                if (zh_cn_delta > 0)
                {
                    throw new Exception("密码不正确，存在非ANSI字符");
                }
                if (AES_Password_Length <= 16)
                {
                    AES_Password = AES_Password.PadRight(16 - zh_cn_delta, '0');
                }
                else if (AES_Password_Length <= 24)
                {
                    AES_Password = AES_Password.PadRight(24 - zh_cn_delta, '0');
                }
                else if (AES_Password_Length <= 32)
                {
                    AES_Password = AES_Password.PadRight(32 - zh_cn_delta, '0');
                }
                else
                {
                    AES_Password = AES_Password.Substring(0, 32 - zh_cn_delta);
                }
                if (_AES_IV != null)
                {
                    List<byte> IV_Tmp = new List<byte>(_AES_IV);
                    for (int i = IV_Tmp.Count; i < AES_Password.Length; i++)
                    {
                        IV_Tmp.Add((byte)'0');
                    }
                    if (IV_Tmp.Count > AES_Password.Length)
                    {
                        IV_Tmp.RemoveRange(AES_Password.Length, IV_Tmp.Count - AES_Password.Length);
                    }
                    _AES_IV = IV_Tmp.ToArray();
                }
                var rm = new RijndaelManaged
                {
                    BlockSize = Encoding.UTF8.GetBytes(this.AES_Password).Length * 8,
                    IV = _AES_IV == null ? Encoding.UTF8.GetBytes(this.AES_Password) : _AES_IV,
                    Key = Encoding.UTF8.GetBytes(this.AES_Password),
                    Mode = AES_MODE,
                    Padding = PaddingMode.PKCS7
                };
                ICryptoTransform cTransform = rm.CreateDecryptor();
                byte[] resultArray = cTransform.TransformFinalBlock(byCon, 0, byCon.Length);
                return Encoding.UTF8.GetString(resultArray);
            }
            catch
            {
                return "";
            }
        }
        /// <summary>
        /// RSA加密
        /// </summary>
        /// <param name="Content">加密内容</param>
        /// <returns>密文base64</returns>
        private string RSA_Encrypt(string Content)
        {
            if (Content.Length > 120)
            {
                List<string> Text = new List<string>();
                var Tmp = Content;
                while (Tmp.Length > 120)
                {
                    var Add = Tmp.Substring(0, 120);
                    Text.Add(Add);
                    Tmp = Tmp.Substring(120);
                }
                Text.Add(Tmp);
                string Retn = "";
                foreach (var item in Text)
                {
                    Retn+= RSA_Encrypt(item)+"--";
                }
                return Retn;
            }
            if (this.RSA_isPrivateKey)
            {
                using (TextReader reader = new StringReader(this.RSA_Key))
                {
                    dynamic Key = new PemReader(reader).ReadObject() ;
                    if (Key is AsymmetricKeyParameter)
                    {
                        Key = (AsymmetricKeyParameter)Key;
                    }
                    else
                    {
                        if (Key is AsymmetricCipherKeyPair)
                        {
                            Key = ((AsymmetricCipherKeyPair)Key).Private;
                        }
                    }
                    var EnType = true;
                    var rsa = new RsaEngine();
                    rsa.Init(EnType, Key);
                    var data = Encoding.UTF8.GetBytes(Content);
                    var retdata = rsa.ProcessBlock(data, 0, data.Length);
                    return Convert.ToBase64String(retdata);
                }
            }
            else
            {
                using (TextReader reader = new StringReader(this.RSA_Key))
                {
                    var EnType = true;
                    var Key = new PemReader(reader).ReadObject() as AsymmetricKeyParameter;
                    var rsa = new RsaEngine();
                    rsa.Init(EnType, Key);
                    var data = Encoding.UTF8.GetBytes(Content);
                    var retdata = rsa.ProcessBlock(data, 0, data.Length);
                    return Convert.ToBase64String(retdata);
                }
            }
        }

        /// <summary>
        /// RSA解密
        /// </summary>
        /// <param name="EncryptionData">解密后数据base64</param>
        /// <returns>解密后的对象JSON</returns>
        private string RSA_Decrypt(string EncryptionData)
        {
            if (EncryptionData.IndexOf("--")>=0)
            {
                string[] EncryptionDataLists= Regex.Split(EncryptionData, "--", RegexOptions.IgnoreCase);
                string Retn = "";
                foreach (var item in EncryptionDataLists)
                {
                    Retn += RSA_Decrypt(item);
                }
                return Retn;
            }
            if (this.RSA_isPrivateKey)
            {
                using (TextReader reader = new StringReader(this.RSA_Key))
                {
                    dynamic Key = new PemReader(reader).ReadObject();
                    if (Key is AsymmetricKeyParameter)
                    {
                        Key = (AsymmetricKeyParameter)Key;
                    }
                    else
                    {
                        if (Key is AsymmetricCipherKeyPair)
                        {
                            Key = ((AsymmetricCipherKeyPair)Key).Private;
                        }
                    }
                    var EnType = false;
                    var rsa = new RsaEngine();
                    rsa.Init(EnType, Key);
                    var data = Convert.FromBase64String(EncryptionData);
                    var retdata = rsa.ProcessBlock(data, 0, data.Length);
                    return Encoding.UTF8.GetString(retdata);
                }
            }
            else
            {
                using (TextReader reader = new StringReader(this.RSA_Key))
                {
                    var EnType = false;
                    var Key = new PemReader(reader).ReadObject() as AsymmetricKeyParameter;
                    var rsa = new RsaEngine();
                    rsa.Init(EnType, Key);
                    var data = Convert.FromBase64String(EncryptionData);
                    var retdata = rsa.ProcessBlock(data, 0, data.Length);
                    return Encoding.UTF8.GetString(retdata);
                }
            }
        }

        /// <summary>
        /// 自动化解密
        /// </summary>
        /// <typeparam name="T">解密后的数据类型</typeparam>
        /// <param name="EncryptionData">加密后的数据</param>
        /// <returns>解密后的明文</returns>
        public T Decrypt<T>(string EncryptionData)
        {
            switch (mode)
            {
                case Mode.RSA:
                    return JsonConvert.DeserializeObject<T>(RSA_Decrypt(EncryptionData));
                case Mode.AES:
                    return JsonConvert.DeserializeObject<T>(AES_Decrypt(EncryptionData));
                default:
                    break;
            }
            return default(T);
        }
        /// <summary>
        /// 生成AES密码
        /// </summary>
        /// <param name="Size">块大小默认128</param>
        /// <returns>随机的AES密钥</returns>
        private static string GenerateAESPassword(int Size=128)
        {
            if (Size>256)
            {
                Size = 256;
            }
            if (Size>192&&Size<256)
            {
                Size = 192;
            }
            if (Size<192)
            {
                Size = 128;
            }
            Size /= 8;
            string Retn="";
            string AlphaSheet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMLMNOPQRSTUVWXYZ0123456789/*-+.";
            char[]cAlphaSheet=AlphaSheet.ToCharArray();
            int cMax=cAlphaSheet.Length;
            RNGCryptoServiceProvider csp = new RNGCryptoServiceProvider();
            byte[] byteCsp = new byte[Size+1];
            csp.GetNonZeroBytes(byteCsp);
            for (int i = 0; i < Size; i++)
            {
                UInt32 CspNum = BitConverter.ToUInt16(byteCsp, i);
                Retn += cAlphaSheet[CspNum% cMax];
            }
            return Retn;
        }

        /// <summary>
        /// 生成RSA密钥
        /// </summary>
        /// <param name="PublicKey">公钥</param>
        /// <param name="PrivateKey">私钥</param>
        public static void GenerateRSAKey(out string PublicKey,out string PrivateKey)
        {
            PublicKey = "";
            PrivateKey = "";
            RsaKeyPairGenerator r = new RsaKeyPairGenerator();
            r.Init(new KeyGenerationParameters(new SecureRandom(), 1024));
            AsymmetricCipherKeyPair keys = r.GenerateKeyPair();
            AsymmetricKeyParameter private_key = keys.Private;
            AsymmetricKeyParameter public_key = keys.Public;
            TextWriter textWriter = new StringWriter();
            PemWriter pemWriter = new PemWriter(textWriter);
            pemWriter.WriteObject(keys.Private);
            pemWriter.Writer.Flush();
            PrivateKey = textWriter.ToString();
            TextWriter textpubWriter = new StringWriter();
            PemWriter pempubWriter = new PemWriter(textpubWriter);
            pempubWriter.WriteObject(keys.Public);
            pempubWriter.Writer.Flush();
            PublicKey = textpubWriter.ToString();
        }




    }

    public class HttpContentType
    {
        public static string html = "text/html";
        public static string xml = "text/xml";
        public static string net = "application/x-www-form-urlencoded";
    }

    public class MeteorHttp
    {
        private Dictionary<string, string> headers=new Dictionary<string, string>();
        public string URL {
            get;
            private set;
        }
        public string ContentType {
            get;
            private set;
        }
        /// <summary>
        /// 设置请求ContentType
        /// </summary>
        /// <param name="contentType">ContentType列表，字符串格式，不加逗号</param>
        public void setContentType(List<string> contentType)
        {
            this.ContentType = "";
            bool First = true;
            foreach (string ct in contentType)
            {
                if(First)
                {
                    ContentType += ct;
                }
                else
                {
                    ContentType += "," + ct;
                }
            }
        }
        /// <summary>
        /// 为.NET网站设置contenttype，即能从Request.Form读取
        /// </summary>
        public void setContentTypeForASPX()
        {
            this.ContentType = HttpContentType.net;
        }
        public RequestMethod RM {
            get;
            private set;
        }
        public enum RequestMethod
        {
            GET,
            POST
        };
        public MeteorHttp(string URL,RequestMethod rm)
        {
            this.URL = URL;
            this.RM = rm;

        }
        public enum UserAgent
        {
            IOS,CHROME
        }
        public string UA
        {
            get;
            private set;
        }
        public string Data { get; set; }
        public string Host { get; set; }
        public void setUserAgent(UserAgent ua)
        {
            switch (ua)
            {
                case UserAgent.IOS:
                    UA="Mozilla/5.0 (iPhone; CPU iPhone OS 15_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/15E148 MicroMessenger/8.0.16(0x1800102c) NetType/WIFI Language/zh_CN";
                    break;
                case UserAgent.CHROME:
                    UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/72.0.3626.121 Safari/537.36";
                    break;
                default:
                    break;
            }
        }
        /// <summary>
        /// 自适应执行
        /// <paramref name="RetnBase64">是否将返回值base64编码</paramref>
        /// <paramref name="TimeoutTime">超时等待时间</paramref>
        /// </summary>
        public string SendRequest(int TimeoutTime=20000,bool RetnBase64=false)
        {
            switch (this.RM)
            {
                case RequestMethod.GET:
                    return this.HttpGet(TimeoutTime, RetnBase64);
                case RequestMethod.POST:
                    return this.HttpPost(TimeoutTime,RetnBase64);
                default:
                    break;
            }
            return "";
        }
        /// <summary>
        /// get请求
        /// <paramref name="RetnBase64">是否返回base64</paramref>
        /// <paramref name="TimeoutTime">超时等待时间</paramref>
        /// </summary>
        /// <returns>返回get返回值</returns>
        private string HttpGet(int TimeoutTime,bool RetnBase64)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(this.URL);
            request.Method = "GET";
            request.ContentType = this.ContentType;
            foreach (KeyValuePair<string, string> keyValuePair in this.headers)
            {
                request.Headers.Add(keyValuePair.Key, keyValuePair.Value);
            }
            request.Timeout = TimeoutTime;
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();

            #region 读取二进制数据
            if (RetnBase64)
            {
                int readCount = 0;
                //位运算，128k字节
                int bufferSize = 1 << 17;
                var buffer = new byte[bufferSize];
                using (var memory = new MemoryStream())
                {
                    while ((readCount = myResponseStream.Read(buffer, 0, bufferSize)) > 0)
                    {
                        memory.Write(buffer, 0, readCount);
                    }

                    string BinStream = Convert.ToBase64String(memory.ToArray());
                    return BinStream;
                }
            }
            #endregion
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();
            myStreamReader.Close();
            myResponseStream.Close();
            return retString;
        }
        /// <summary>
        /// POST请求
        /// <paramref name="RetnBase64">是否返回base64</paramref>
        /// <paramref name="TimeoutTime">超时等待时间</paramref>
        /// </summary>
        /// <returns>返回post返回值</returns>
        private string HttpPost(int TimeoutTime,bool RetnBase64)
        {
            string strURL = this.URL;
            //创建一个HTTP请求  
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strURL);
            //Post请求方式  
            request.Method = "POST";
            //内容类型
            request.ContentType = this.ContentType;
            //设置参数，并进行URL编码 
            string paraUrlCoded =Data;
            foreach (KeyValuePair<string, string> keyValuePair in this.headers)
            {
                request.Headers.Add(keyValuePair.Key, keyValuePair.Value);
            }
            byte[] payload;
            //将Json字符串转化为字节  
            payload = System.Text.Encoding.UTF8.GetBytes(paraUrlCoded);
            //设置请求的ContentLength   
            request.ContentLength = payload.Length;
            //发送请求，获得请求流 
            if (Host!=""&&Host!=null)
            {
                request.Host = Host;
            }
            //request.ServicePoint.Expect100Continue = false;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
            ServicePointManager.DefaultConnectionLimit = 500;
            request.Date=DateTime.Now; 
            request.Timeout = TimeoutTime;
            Stream writer;
            try
            {
                writer = request.GetRequestStream();//获取用于写入请求数据的Stream对象
            }
            catch (Exception ex)
            {
                writer = null;
                Console.Write("连接服务器失败! ex="+ex.Message);
                throw ex;
            }
            //将请求参数写入流
            writer.Write(payload, 0, payload.Length);
            writer.Close();//关闭请求流
                           // String strValue = "";//strValue为http响应所返回的字符流
            HttpWebResponse response;
            try
            {
                //获得响应流
                response = (HttpWebResponse)request.GetResponse();
            }
            catch (WebException ex)
            {
                response = ex.Response as HttpWebResponse;
            }
            Stream s = response.GetResponseStream();
            #region 读取二进制数据
            if (RetnBase64)
            {
                int readCount = 0;
                //位运算，128k字节
                int bufferSize = 1 << 17;
                var buffer = new byte[bufferSize];
                using (var memory = new MemoryStream())
                {
                    while ((readCount = s.Read(buffer, 0, bufferSize)) > 0)
                    {
                        memory.Write(buffer, 0, readCount);
                    }

                    string BinStream = Convert.ToBase64String(memory.ToArray());
                    return BinStream;
                }
            }
            #endregion
            //  Stream postData = Request.InputStream;
            StreamReader sRead = new StreamReader(s);
            string postContent = sRead.ReadToEnd();
            sRead.Close();
            return postContent;//返回Json数据
        }
        /// <summary>
        /// 设置http请求头
        /// </summary>
        /// <param name="headers">头字典</param>
        public void SetHeaders(Dictionary<string,string>headers)
        {
            this.headers = headers;
        }
        /// <summary>
        /// 设置Form格式的传递载荷
        /// </summary>
        /// <param name="DataDict">string，string类型的字典数据</param>
        public void SetFormData(Dictionary<string,string> DataDict)
        {
            string PayLoad = "";
            foreach (var item in DataDict)
            {
                if (PayLoad!="")
                {
                    PayLoad += "&";
                }
                PayLoad += string.Format("{0}={1}", HttpUtility.UrlEncode(item.Key), HttpUtility.UrlEncode(item.Value) );
            }
            this.Data = PayLoad;
        }
    }

    /// <summary>
    /// SQL自动化接口
    /// </summary>
    public abstract class SQLHelper<CellType>
    {
        protected string ConnetctionString
        {
            get;
            set;
        }
        protected MDatabase mdb { get; set; }
        protected string SheetName { get; set; }
        protected string SQL { get; set; }
        [Obsolete]
        public ArrayList DataList { get;protected set; }

        public List<CellType> lst_Data { get; protected set; }

        protected Type MetaType { get; set; }
        protected List<string> ColumnList { get; set; }
        PropertyInfo[] props ;

        public SQLHelper(string SheetName, Type T, string ConnectionString)
        {
            props = null;
            ColumnList = new List<string>();
            mdb = new MDatabase(ConnectionString);
            this.SheetName = SheetName;
            this.MetaType = T;
            this.DataList = new ArrayList();
            //object obj = Activator.CreateInstance(T);
            props = MetaType.GetProperties(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            
            foreach (PropertyInfo prop in props)
            {
                ColumnList.Add(prop.Name);
            }
        }
        /// <summary>
        /// 生成表数据
        /// </summary>
        /// <param name="SQLWhere">where 后的语句</param>
        public void GenerateSheet(string SQLWhere = "")
        {
            this.DataList = new ArrayList();
            this.lst_Data=new List<CellType>() ;
            this.mdb.DBopen();
            if (SQLWhere == "")
            {
                //无限定器
                this.mdb.GenerateSQL("select * from [{1.SheetName}]", this.SheetName);
            }
            else
            {
                this.mdb.GenerateSQL("select * from [{1.SheetName}] where {2.}", this.SheetName, SQLWhere);
            }
            mdb.ExcuteSQL();
            if (mdb.dr.HasRows)
            {
                do
                {
                    object obj = Activator.CreateInstance(this.MetaType);//创建一个实例
                    foreach (string ColumnName in this.ColumnList)
                    {
                        obj.GetType().GetProperty(ColumnName).SetValue(obj, mdb.dr[ColumnName].ToString(),null);
                    }
                    this.DataList.Add(obj);
                    this.lst_Data.Add((CellType)obj);
                } while (mdb.dr.Read());
            }
            this.mdb.Close();
        }

        public void DeleteRow(string SQLWhere="")
        {
            string SQL = string.Format("delete [{0}]  ", SheetName);
            if (SQLWhere!="")
            {
                SQL += "Where " + SQLWhere;
            }
            mdb.DBopen();
            mdb.ExcuteSQL(SQL);
            mdb.Close();
        }

        public void GenerateSQL(string SQL)
        {
            //提交给数据库
            mdb.DBopen();
            mdb.ExcuteSQL(SQL);
            mdb.Close();
        }

        /// <summary>
        /// 向数据库中添加新的行
        /// </summary>
        /// <param name="NewData">添加的数据，必须要与构造的类型一致</param>
        public void AddObject(object NewData)
        {
            if(NewData.GetType()!=this.MetaType)
            {
                Exception ex = new Exception("传递的对象不是初始化类型时的变量");
                throw ex;
            }
            this.mdb.DBopen();
            string SQL = "insert into [" + SheetName +
                "](";
            string SQLValue = "values(";
            int i = 1;
            foreach (PropertyInfo prop in props)
            {
                SQLHelperDetails sd = Attribute.GetCustomAttribute(prop, typeof(SQLHelperDetails)) as SQLHelperDetails;
                
                if(sd==null||sd.ToDataBase==false)
                {
                    continue;
                }
                string Model = string.Format("[{0}]", prop.Name.ToString());
                SQL += Model;
                FieldInfo fi = NewData.GetType().GetField(string.Format("<{0}>k__BackingField", prop.Name), BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                switch (sd.dataType)
                {
                    case SQLHelperDetails.DataType.STRING:
                        SQLValue += string.Format("'{0}'",
                            fi.  GetValue(NewData).ToString().Replace("'", "''"));
                        break;
                    case SQLHelperDetails.DataType.INTEGER:
                        SQLValue += string.Format("{0}",
                            fi.GetValue(NewData).ToString().Replace("'", "''"));
                        break;
                    default:
                        break;
                }

                i++;
                if(i<props.Length)
                {
                    SQL += ",";
                    SQLValue += ",";
                }
            }
            SQL += ") ";
            SQLValue += ") ";
            SQL = SQL + SQLValue;
            mdb.ExcuteSQL(SQL);
            mdb.Close();
        }
        /// <summary>
        ///  向数据库中添加新的行，并返回新添加的数据(将标记为InsertReturn的变量填充)
        /// </summary>
        /// <param name="NewData">添加的数据，必须要与构造的类型一致</param>
        /// <returns>将主键填写好的</returns>
        public CellType AddObjectWithReturn(object NewData)
        {
            if (NewData.GetType() != this.MetaType)
            {
                Exception ex = new Exception("传递的对象不是初始化类型时的变量");
                throw ex;
            }
            this.mdb.DBopen();
            string SQL = "insert into [" + SheetName +
                "](";
            string SQLOutPut = "output ";
            int OutPutCount = 0;//输出的数量
            string SQLValue = "values(";
            int i = 1;
            CellType RetnData = (CellType)NewData;
            List<string> OutputList=new List<string>();
            foreach (PropertyInfo prop in props)
            {
                SQLHelperDetails sd = Attribute.GetCustomAttribute(prop, typeof(SQLHelperDetails)) as SQLHelperDetails;
                if (sd==null)
                {
                    continue;
                }
                if (sd.OutPutInsert==true)
                {
                    //将填充output 
                    string propName = prop.Name.ToString();
                    if (OutPutCount==0)
                    {
                        SQLOutPut += "inserted." + propName + " ";
                    }
                    else
                    {
                        SQLOutPut += ",inserted." + propName + " ";
                    }
                    OutputList.Add(propName);
                    OutPutCount++;
                }
                if (sd.ToDataBase == false)
                {
                    continue;
                }
                string Model = string.Format("[{0}]", prop.Name.ToString());
                SQL += Model;
                FieldInfo fi = NewData.GetType().GetField(string.Format("<{0}>k__BackingField", prop.Name), BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                switch (sd.dataType)
                {
                    case SQLHelperDetails.DataType.STRING:
                        SQLValue += string.Format("'{0}'",
                            fi.GetValue(NewData).ToString().Replace("'", "''"));
                        break;
                    case SQLHelperDetails.DataType.INTEGER:
                        SQLValue += string.Format("{0}",
                            fi.GetValue(NewData).ToString().Replace("'", "''"));
                        break;
                    default:
                        break;
                }

                i++;
                if (i < props.Length)
                {
                    SQL += ",";
                    SQLValue += ",";
                }
            }
            SQL += ") ";
            SQLValue += ") ";
            if (OutPutCount>0)
            {
                SQL = SQL +SQLOutPut+ SQLValue;
            }
            mdb.ExcuteSQLOpenReader(SQL);
            if (mdb.dr.HasRows)
            {
                do
                {
                    foreach (string ColumnName in OutputList)
                    {
                        RetnData.GetType().GetProperty(ColumnName).SetValue(RetnData, mdb.dr[ColumnName].ToString(), null);
                    }
                } while (mdb.dr.Read());
            }
            mdb.Close();
            return RetnData;
        }


        /// <summary>
        /// 对该表执行update,不触发GenerateSheet()
        /// </summary>
        /// <param name="NewData">目标数据，null值为不更新,ToDataBase属性为false也不更新</param>
        /// <param name="SQLWhere">SQLwhere限定</param>
        public void Update(object NewData,string SQLWhere="")
        {
            string SQL = string.Format("update [{0}] set ", SheetName);
            int OnChange = 0;//修改的条目
            foreach (PropertyInfo prop in props)
            {
                SQLHelperDetails sd = Attribute.GetCustomAttribute(prop, typeof(SQLHelperDetails)) as SQLHelperDetails;
                if (sd == null||sd.ToDataBase==false)
                {
                    continue;
                }
                FieldInfo fi = NewData.GetType().GetField(string.Format("<{0}>k__BackingField", prop.Name), BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                object strNewData = fi.GetValue(NewData);
                if (strNewData==null)
                {
                    //此项无需更新
                    continue;
                }
                else
                {
                    string Model = "";
                    switch (sd.dataType)
                    {
                        case SQLHelperDetails.DataType.STRING:
                            Model = string.Format("[{0}]='{1}'", prop.Name, strNewData.ToString().Replace("'","''"));
                            break;
                        case SQLHelperDetails.DataType.INTEGER:
                            Model = string.Format("[{0}]={1}", prop.Name, strNewData.ToString());
                            break;
                        default:
                            break;
                    }
                    if(OnChange==0)
                    {
                        SQL += Model;
                    }
                    else
                    {
                        SQL += " , "+Model;
                    }
                    OnChange++;
                }
            }
            if (SQLWhere!="")
            {
                SQL += " where " + SQLWhere;
            }
            //提交给数据库
            mdb.DBopen();
            mdb.ExcuteSQL(SQL);
            mdb.Close();
        }


        /// <summary>
        /// 自动向DataList中检索指定的值，如果有，则更新，如果没有，则创建
        /// </summary>
        /// <param name="NewData">用来更新的对象</param>
        /// <param name="freshData">是否重新查询刷新数据,当为true时，会使用SQLWhere执行GenerateSheet()</param>
        /// <param name="SQLWhere">Where限定SQL语句（增加执行效率）</param>
        public void AutoAddUpdate(object NewData,bool freshData=false,string SQLWhere="")
        {
            //查找主键
            PropertyInfo MajorProp=null;
            foreach (PropertyInfo prop in props)
            {
                SQLHelperDetails sd = Attribute.GetCustomAttribute(prop, typeof(SQLHelperDetails)) as SQLHelperDetails;
                if (sd == null )
                {
                    continue;
                }
                if (sd.isMajorKey==true)
                {
                    MajorProp = prop;//主键                

                }
            }
            if (MajorProp==null)
            {
                //未找到主键
                throw new Exception("指定的行类型(Meta)没有指定主键isMajorKey");
            }
            if (freshData)
            {
                GenerateSheet(SQLWhere);
            }
            if (SQLWhere != "")
            {
                //指定了SQLWhere
                Update(NewData, SQLWhere);
                return;
            }
               
            //检索
            foreach (object item in this.DataList)
            {
                FieldInfo fi = NewData.GetType().GetField(string.Format("<{0}>k__BackingField", MajorProp.Name), BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                string ValueInBase = fi.GetValue(item).ToString();//库内主键数据
                if (fi.GetValue(NewData)==null)
                {
                    //主键缺失，需要添加
                    AddObject(NewData);
                    return;
                }
                string ValueNew = fi.GetValue(NewData).ToString();
                if (ValueInBase==ValueNew)
                {
                    //找到符合条件的数据,执行update
                    //修改SQLWhere适配                
                    SQLHelperDetails sd = Attribute.GetCustomAttribute(MajorProp, typeof(SQLHelperDetails)) as SQLHelperDetails;
                    switch (sd.dataType)
                    {
                        case SQLHelperDetails.DataType.STRING:
                            SQLWhere = string.Format("[{0}]='{1}'", MajorProp.Name, ValueInBase);
                            break;
                        case SQLHelperDetails.DataType.INTEGER:
                            SQLWhere = string.Format("[{0}]={1}", MajorProp.Name, ValueInBase);
                            break;
                        default:
                            break;
                    }
                    Update(NewData, SQLWhere);
                    return;

                }
            }
            //仍然没有找到，则新建
            AddObject(NewData);
        }
    }

    public class SQLHelperDetails : Attribute
    {
        public enum DataType
        {
            STRING,
            INTEGER
        }
        /// <summary>
        /// 指示是否写回数据库
        /// </summary>
        public bool ToDataBase { set; get; }
        public DataType dataType { set; get; }
        /// <summary>
        /// 指示是否为主键，自动更新必须有
        /// </summary>
        public bool isMajorKey { set; get; }
        /// <summary>
        /// 指示AddObjectWithReturn是否填充此变量，为true时，将自动输出并填充
        /// </summary>
        public bool OutPutInsert { set; get; }


        public SQLHelperDetails(DataType dt=DataType.STRING,bool isMajorKey=false,bool ReadOnly=false,bool OutPutInsert=false)
        {
            dataType = dt;
            ToDataBase = ReadOnly;
            this.OutPutInsert = OutPutInsert;
            this.isMajorKey = isMajorKey;
        }
    }

}
