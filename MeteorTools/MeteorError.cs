using System;

using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// MeteorError 的摘要说明
/// 库名称：Meteor工具库
/// 创建时间：2016/11/17
/// 版本：0.2
/// 更新日志
/// 2016/12/1 0.2 加入了前缀0x06为错误类使用检错
/// 2016/12/3 0.21将ErrCode和ErrorInfo改为protected
/// 2022/02/24 0.3 添加了NetError网络错误，包含了一般网络错误和网络服务错误
/// //错误代码对应表,基类向后推
//0x00000000 缺少文件
//0x01000000 参数错误
//0x02000000 溢出错误
//0x03000000 数据库错误
//0x04000000 网络错误
//0x05000000 硬件错误
//0x06000000 内部错误
//0x07000000 
//0x08000000 
//0x09000000 未知
/// </summary>
namespace Meteor
{
    public class MeteorError : SystemException
    {
        private Int32 ErrCode;
        public string Details;
        public MeteorError(Int32 Code,string Details="")
        {
            //
            // TODO: 在此处添加构造函数逻辑
            //
            this.Details = Details;
            this.ErrCode = Code;
        }
        public string GetErrorMessage(string DetailInfo)
        {
            string Retn = "错误代码 0x09000000 \r\n  发生了未知的错误,请联系管理员或开发人员已解决该问题。\r\n 详细信息" + Details + "，附加信息:" + DetailInfo;
            return Retn;
        }
    }
    public class MeteorInnerError : MeteorError
    {
        //0x06000000 内部错误
        //0x06000001 参数不应为空
        //0x06000002 数据不正确
        //0x06000009 未知错误
        //0x0600000F 未知错误
        //0x06100000 版本问题
        //0x06200000 登录账户问题
        protected Int32 ErrCode;
        public MeteorInnerError(Int32 Code, string Details = "") : base(0x06000000 + Code)
        {
            this.Details = Details;
            if (Code > 0x01000000)//防止出界
            {
                MeteorInnerError err = new MeteorInnerError(0x190000);
                throw (err);
            }
            ErrCode = 0x06000000 + Code;

        }
        public string GetErrorInfo(string DetailInfo)
        {
            string Retn = "错误代码 " + this.ErrCode + " \r\n  发生了内部错误,请联系管理员或开发人员已解决该问题。\r\n 详细信息" + Details + "，附加信息:" + DetailInfo;
            return Retn;
        }
    }
    public class MeteorNetError : MeteorError
    {
        //0x04000000 网络错误
        //0x04000001 远端错误
        //0x04FFFFFFF 远端错误
        protected Int32 ErrCode;
        public MeteorNetError(Int32 Code, string Details = "") : base(0x04000000 + Code)
        {
            this.Details = Details;
            if (Code > 0x01000000)//防止出界
            {
                MeteorInnerError err = new MeteorInnerError(0x190000);
                throw (err);
            }
            ErrCode = 0x04000000 + Code;
        }
        public string GetErrorInfo(string DetailInfo)
        {
            string Retn = "错误代码 " + this.ErrCode + " \r\n  发生了网络错误,请联系管理员或开发人员已解决该问题。\r\n 详细信息" +Details+"，附加信息:"+ DetailInfo;
            return Retn;
        }
    }
}
