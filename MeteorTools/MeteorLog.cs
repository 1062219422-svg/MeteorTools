using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeteorTools
{
    /// <summary>
    /// Meteor日志文件对象
    /// </summary>
    public class MeteorLog
    {
        /// <summary>
        /// 信息等级
        /// </summary>
        public LogLevel logLevel;
        /// <summary>
        /// 记录内容
        /// </summary>
        public string LogContent;
        /// <summary>
        /// 记录标题
        /// </summary>
        public string LogTitle;
        /// <summary>
        /// 记录时间
        /// </summary>
        public DateTime logTime;

        /// <summary>
        /// 记录等级
        /// </summary>
        public enum LogLevel
        {
            Info,//通知
            InfoWithLogFile,//记录文件的通知
            ImportantInfo,//重要通知
            Caution,//注意
            MasterWarning,//主警告
            Error,//错误
        }
        /// <summary>
        /// 添加日志信息
        /// </summary>
        /// <param name="level">记录等级</param>
        /// <param name="Content">记录内容</param>
        /// <param name="Title">记录标题</param>
        /// <returns>MeteorLog对象</returns>
        public static MeteorLog AddLog(string Content,LogLevel level=LogLevel.Info,string Title="")
        {
            MeteorLog ml=new MeteorLog();
            ml.logLevel = level;
            ml.logTime = DateTime.Now;
            ml.LogContent = Content;
            ml.LogTitle = Title;
            /*
            if (!File.Exists("MeteorLog.log"))
            {
                File.Create("MeteorLog.log");
            }
            switch (level)
            {
                case LogLevel.InfoWithLogFile:
                    File.AppendAllText("MeteorLog.log", DateTime.Now.ToString("MM-dd HH:mm:ss ")+" 通知:"+Title+" "+ Content+"\r\n");
                    break;
                case LogLevel.ImportantInfo:
                    File.AppendAllText("MeteorLog.log", DateTime.Now.ToString("MM-dd HH:mm:ss ") + " #通知#:" + Title + " " + Content + "\r\n");
                    break;
                case LogLevel.Caution:
                    File.AppendAllText("MeteorLog.log", DateTime.Now.ToString("MM-dd HH:mm:ss ") + " 警告:" + Title + " " + Content + "\r\n");
                    break;
                case LogLevel.MasterWarning:
                    File.AppendAllText("MeteorLog.log", DateTime.Now.ToString("MM-dd HH:mm:ss ") + " ⚠警告⚠:" + Title + " " + Content + "\r\n");
                    break;
                case LogLevel.Error:
                    File.AppendAllText("MeteorLog.log", DateTime.Now.ToString("MM-dd HH:mm:ss ") + " ❌错误❌:" + Title + " " + Content + "\r\n");
                    break;
                default: 
                    break;
            }*/
            return ml;
        }

    }
}
