namespace MetTools配套调试
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.AES_KEY_TEXT = new System.Windows.Forms.TextBox();
            this.AES_IV_TEXT = new System.Windows.Forms.TextBox();
            this.txt_Result = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_AES_encrypt = new System.Windows.Forms.Button();
            this.btn_AES_decrypt = new System.Windows.Forms.Button();
            this.AES_MODE = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Debug";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(124, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 21);
            this.textBox1.TabIndex = 1;
            // 
            // AES_KEY_TEXT
            // 
            this.AES_KEY_TEXT.Location = new System.Drawing.Point(69, 55);
            this.AES_KEY_TEXT.Name = "AES_KEY_TEXT";
            this.AES_KEY_TEXT.Size = new System.Drawing.Size(100, 21);
            this.AES_KEY_TEXT.TabIndex = 2;
            // 
            // AES_IV_TEXT
            // 
            this.AES_IV_TEXT.Location = new System.Drawing.Point(210, 56);
            this.AES_IV_TEXT.Name = "AES_IV_TEXT";
            this.AES_IV_TEXT.Size = new System.Drawing.Size(100, 21);
            this.AES_IV_TEXT.TabIndex = 3;
            // 
            // txt_Result
            // 
            this.txt_Result.Location = new System.Drawing.Point(381, 55);
            this.txt_Result.Name = "txt_Result";
            this.txt_Result.Size = new System.Drawing.Size(100, 21);
            this.txt_Result.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 5;
            this.label1.Text = "密钥";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(175, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 6;
            this.label2.Text = "向量";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(316, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 7;
            this.label3.Text = "密文/结果";
            // 
            // btn_AES_encrypt
            // 
            this.btn_AES_encrypt.Location = new System.Drawing.Point(580, 54);
            this.btn_AES_encrypt.Name = "btn_AES_encrypt";
            this.btn_AES_encrypt.Size = new System.Drawing.Size(75, 23);
            this.btn_AES_encrypt.TabIndex = 8;
            this.btn_AES_encrypt.Text = "AES加密";
            this.btn_AES_encrypt.UseVisualStyleBackColor = true;
            this.btn_AES_encrypt.Click += new System.EventHandler(this.btn_AES_encrypt_Click);
            // 
            // btn_AES_decrypt
            // 
            this.btn_AES_decrypt.Location = new System.Drawing.Point(661, 55);
            this.btn_AES_decrypt.Name = "btn_AES_decrypt";
            this.btn_AES_decrypt.Size = new System.Drawing.Size(75, 23);
            this.btn_AES_decrypt.TabIndex = 9;
            this.btn_AES_decrypt.Text = "AES解密";
            this.btn_AES_decrypt.UseVisualStyleBackColor = true;
            this.btn_AES_decrypt.Click += new System.EventHandler(this.btn_AES_decrypt_Click);
            // 
            // AES_MODE
            // 
            this.AES_MODE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AES_MODE.FormattingEnabled = true;
            this.AES_MODE.Items.AddRange(new object[] {
            "ECB",
            "CBC",
            "CFB"});
            this.AES_MODE.Location = new System.Drawing.Point(487, 56);
            this.AES_MODE.Name = "AES_MODE";
            this.AES_MODE.Size = new System.Drawing.Size(86, 20);
            this.AES_MODE.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AES_MODE);
            this.Controls.Add(this.btn_AES_decrypt);
            this.Controls.Add(this.btn_AES_encrypt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Result);
            this.Controls.Add(this.AES_IV_TEXT);
            this.Controls.Add(this.AES_KEY_TEXT);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox AES_KEY_TEXT;
        private System.Windows.Forms.TextBox AES_IV_TEXT;
        private System.Windows.Forms.TextBox txt_Result;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_AES_encrypt;
        private System.Windows.Forms.Button btn_AES_decrypt;
        private System.Windows.Forms.ComboBox AES_MODE;
    }
}

