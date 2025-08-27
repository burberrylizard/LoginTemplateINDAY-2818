namespace LoginTemplateINDAY_2818
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            usernameTb = new TextBox();
            passwordTb = new TextBox();
            login = new Button();
            messageLbl = new Label();
            SuspendLayout();
            // 
            // usernameTb
            // 
            usernameTb.Font = new Font("Times New Roman", 20F);
            usernameTb.Location = new Point(186, 146);
            usernameTb.Multiline = true;
            usernameTb.Name = "usernameTb";
            usernameTb.PlaceholderText = "USERNAME";
            usernameTb.Size = new Size(406, 39);
            usernameTb.TabIndex = 0;
            // 
            // passwordTb
            // 
            passwordTb.Font = new Font("Times New Roman", 20F);
            passwordTb.Location = new Point(186, 220);
            passwordTb.Multiline = true;
            passwordTb.Name = "passwordTb";
            passwordTb.PasswordChar = '!';
            passwordTb.PlaceholderText = "PASSWORD";
            passwordTb.Size = new Size(406, 39);
            passwordTb.TabIndex = 1;
            // 
            // login
            // 
            login.Font = new Font("Times New Roman", 15F);
            login.Location = new Point(322, 281);
            login.Name = "login";
            login.Size = new Size(156, 51);
            login.TabIndex = 2;
            login.Text = "Login";
            login.UseVisualStyleBackColor = true;
            login.Click += login_Click;
            // 
            // messageLbl
            // 
            messageLbl.AutoSize = true;
            messageLbl.Font = new Font("Times New Roman", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            messageLbl.Location = new Point(308, 346);
            messageLbl.Name = "messageLbl";
            messageLbl.Size = new Size(0, 23);
            messageLbl.TabIndex = 3;
            messageLbl.Visible = false;
            messageLbl.Click += messageLbl_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(736, 553);
            Controls.Add(messageLbl);
            Controls.Add(login);
            Controls.Add(passwordTb);
            Controls.Add(usernameTb);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox usernameTb;
        private TextBox passwordTb;
        private Button login;
        private Label messageLbl;
    }
}
