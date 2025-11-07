using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Meteor;

/// <summary>
/// MDatabase 的摘要说明
/// 0x03000000 数据库错误
/// </summary>
namespace Meteor
{
    public class MDatabase
    {
        private bool DBOpen;//数据库打开状态
        private string ConnectionString;//数据库连接字符串
        private SqlConnection conn;//数据库连接
        private SqlCommand sqlcmd;//数据库操作
        public SqlDataReader dr;//数据集
        private string SQL;//预设SQL语句
        private bool ReaderOpen;//数据集打开

        public object ConfigurationManager { get; }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="SQL">SQL语句模板，使用{参数排序.参数名}格式标记替换的参数</param>
        /// <param name="Parameters">按参数排序传入参数</param>
        /// <returns>生成的SQL语句</returns>
        public string GenerateSQL(string SQL,params object []Parameters)
        {
            int Num = 1;
            foreach (object item in Parameters )
            {//{1.*?}
                string data = (item == null ? "" : Parameters[Num - 1].ToString());
                Regex r = new Regex("{" + Num + ".*?}");
                SQL = r.Replace(SQL, data);
                Num++;
            }
            this.SQL = SQL;
            return SQL;
        }
        /// <summary>
        /// 自识别SQL执行器，必须搭配GenerateSQL使用
        /// </summary>
        public void ExcuteSQL()
        {
            if(this.SQL.ToLower().IndexOf("output")>=0)
            {
                //带ouput
                this.ExcuteSQLOpenReader(this.SQL);
            }
            else
            {
                this.ExcuteSQL(SQL);
            }
        }
        public MDatabase(string ConnString)
        {
            //
            // TODO: 在此处添加构造函数逻辑
            //
            this.ConnectionString = ConnString;
            this.DBOpen = false;
            this.ReaderOpen = false;
        }
        public bool DBopen()
        {
            bool Retn = true;
            try
            {
                this.conn = new SqlConnection(this.ConnectionString);
                this.conn.Open();//打开数据库
                this.sqlcmd = new SqlCommand();
                sqlcmd.Connection = this.conn;//绑定数据源
            }
            catch
            {
                Retn = false;
                MeteorDatabaseError err = new MeteorDatabaseError(0x100001);
                //加入错误信息！！！！！！！！！
            }

                return Retn;
        }
        //打开reader的查询
        public void ExcuteSQLOpenReader(string SQL)
        {
            if (this.ReaderOpen)
            {
                this.dr.Close();//重置数据集
            }
            this.sqlcmd.CommandText = SQL;
            this.dr = this.sqlcmd.ExecuteReader();//执行SQL查询
            this.dr.Read();
            this.ReaderOpen = true;
        }
        public void ExcuteSQL(string SQL)
        {
            if(SQL.TrimStart().ToLower().StartsWith("select"))
            {//select语句
                if(this.ReaderOpen)
                {
                    this.dr.Close();//重置数据集
                }
                this.sqlcmd.CommandText = SQL;
                this.dr = this.sqlcmd.ExecuteReader();//执行SQL查询
                this.dr.Read();
                this.ReaderOpen = true;
            }
            else
            {
                this.sqlcmd.CommandText = SQL;
                this.sqlcmd.ExecuteNonQuery();
            }
        }
        public void CloseDataReader()
        {
            if (this.ReaderOpen)
            {
                this.dr.Close();//重置数据集
            }
        }
        public void Close()
        {
            if (this.ReaderOpen)
            {
                this.dr.Close();//重置数据集
            }
            this.conn.Close();//关闭连接
        }
    }

    public class MeteorDatabaseError:MeteorError
    {
        // 0x03000000 数据库错误
        protected Int32 ErrCode;
        public MeteorDatabaseError(Int32 Code):base(0x03000000 + Code)
        {
            if (Code > 0x01000000)//防止出界
            {
                MeteorInnerError err = new MeteorInnerError(0x100001);
                throw (err);
            }
            ErrCode = 0x03000000 + Code;
            
        }
        public string GetErrorInfo(string DetailInfo)
        {
            string Retn = "错误代码 " + this.ErrCode + " \r\n  发生了数据库错误,请联系管理员或开发人员已解决该问题。\r\n 详细信息" + DetailInfo;
            return Retn;
        }
    }
}