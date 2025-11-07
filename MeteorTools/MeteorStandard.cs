using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Meteor
{
    /// <summary>
    /// Meteor标准性文件库
    /// </summary>
    public class MeteorStandard
    {
        /// <summary>
        /// Web返回代码
        /// </summary>
        public enum Status
        {
            /// <summary>
            /// 正常
            /// </summary>
            Success=200,
            /// <summary>
            /// 未知型或需进一步描述的错误
            /// </summary>
            Faild=201,
            /// <summary>
            /// API缺少参数
            /// </summary>
            MissingArg=202,
            /// <summary>
            /// 登录检测失败
            /// </summary>
            LoginCheckFailed=203,
            /// <summary>
            /// 拒绝访问
            /// </summary>
            AccessDenied=204
        }


        /// <summary>
        /// Web返回数据包
        /// </summary>
        public class RetnData
        {
            public int code;
            public string data;
            public string msg;
            /// <summary>
            /// 从字符串中获取返回的RetnData
            /// </summary>
            /// <param name="RetnData">字符串RetnData</param>
            /// <returns>RetnData对象</returns>
            public static RetnData GetRetnData(string RetnData)
            {
                return JsonConvert.DeserializeObject<RetnData>(RetnData);
            }
        }
    }
}
