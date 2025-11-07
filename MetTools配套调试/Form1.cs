using Meteor;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace MetTools配套调试
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show( Meteor.Meteor.GetVersion());
            string Public="",Private="";
            MeteorEncrypt.GenerateRSAKey(out Public, out Private);
            MeteorEncrypt mePr = MeteorEncrypt.Init_RSA(Private);
            string Retn=mePr.Encrypt("草泥马");
            MeteorEncrypt mePu = MeteorEncrypt.Init_RSA(Public);
            Retn = mePu.Decrypt<string>(Retn);
            Retn = mePu.Encrypt("凌秋兰");
            Retn=mePr.Decrypt<string>(Retn);
            return;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AES_MODE.SelectedIndex = 1;
            txt_Result.Text = "测试字符";
            AES_KEY_TEXT.Text = "pwd";
        }

        private CipherMode GetCipherMode()
        {
            switch (AES_MODE.SelectedIndex)
            {
                case 0:
                    return CipherMode.ECB;
                    case 1: return CipherMode.CBC;
                    case 2: return CipherMode.CFB;
                    case 3: return CipherMode.OFB;
                case 4: return CipherMode.CTS;

                default:
                    return CipherMode.CBC;
            }
        }

        private void btn_AES_encrypt_Click(object sender, EventArgs e)
        {
            MeteorEncrypt me = MeteorEncrypt.Init_AES(AES_KEY_TEXT.Text);
            me.AES_MODE=GetCipherMode();
            if (AES_IV_TEXT.Text != "")
            {
                me.AES_IV = AES_IV_TEXT.Text;
            }
            txt_Result.Text=me.Encrypt(txt_Result.Text);
        }

        private void btn_AES_decrypt_Click(object sender, EventArgs e)
        {
            MeteorEncrypt me = MeteorEncrypt.Init_AES(AES_KEY_TEXT.Text);
            me.AES_MODE = GetCipherMode();
            if (AES_IV_TEXT.Text!="")
            {
                me.AES_IV = AES_IV_TEXT.Text;
            }
            txt_Result.Text = me.Decrypt<string>(txt_Result.Text);
        }
    }



    /// <summary>
    /// 用户管理自动化类
    /// </summary>
    public class UserHelper : SQLHelper<UserMeta>
    {
        public UserHelper() : base("UserData", typeof(UserMeta), "Data Source=.;Initial Catalog=Meteoreon;Persist Security Info=True;User ID=MetApp;Password=MetApp123")
        {
        }
        /// <summary>
        /// 查找指定的用户是否已在数据库中
        /// </summary>
        /// <param name="um">需要查找的用户</param>
        /// <param name="UpdateSheet">是否需要更新对象</param>
        /// <returns>true为存在，false为不存在</returns>
        public bool isAlreadyInDatabase(UserMeta um, bool UpdateSheet = true)
        {
            if (UpdateSheet)
            {
                this.GenerateSheet();
            }
            foreach (UserMeta umm in this.DataList)
            {
                if (umm.UserName == um.UserName)
                {
                    return true;
                }
            }
            return false;
        }

    }
    /// <summary>
    /// 单个用户信息
    /// </summary>
    public class UserMeta
    {
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.INTEGER,isMajorKey =true, ToDataBase = false)]
        public string ID
        {
            get; set;
        }
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.STRING, ToDataBase = true)]
        public string UserData
        {
            get;
            set;
        }
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.STRING, ToDataBase = true)]
        public string UserName
        {
            get; set;
        }
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.STRING, ToDataBase = true)]
        public string NickName
        {
            get; set;
        }
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.STRING, ToDataBase = true)]
        public string AppData { get; set; }
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.STRING, ToDataBase = true)]
        public string PasswordHash { get; set; }
        [SQLHelperDetails(dataType = SQLHelperDetails.DataType.INTEGER, ToDataBase = true)]
        public string UserAuth { get; set; }

        private ArrayList objAppData;
        public UserMeta()
        {
            objAppData = new ArrayList();
        }
        public UserMeta(string UserData, string UserName, string AppData,
            string NickName, string PasswordHash, string UserAuth)
        {
            this.UserData = UserData;
            this.UserName = UserName;
            this.NickName = NickName;
            this.PasswordHash = PasswordHash;
            this.UserAuth = UserAuth;
            this.AppData = AppData;
        }

        public void AddAppData<T>(T AppData)
        {
            objAppData = JsonConvert.DeserializeObject<ArrayList>(this.AppData);
            objAppData.Add(AppData);
            this.AppData = JsonConvert.SerializeObject(objAppData);
        }
    }
}
