namespace SCS_client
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
            login_button = new Button();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            LogBox = new RichTextBox();
            textBox1 = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            AllRecipesBtn = new Button();
            LikedRecipesBtn = new Button();
            navPanel = new Panel();
            AuthenticationBtn = new Button();
            LockIcon = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)LockIcon).BeginInit();
            SuspendLayout();
            // 
            // login_button
            // 
            login_button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            login_button.BackColor = Color.BlanchedAlmond;
            login_button.FlatAppearance.BorderSize = 0;
            login_button.FlatStyle = FlatStyle.Flat;
            login_button.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_button.ForeColor = Color.DarkGoldenrod;
            login_button.Location = new Point(1021, 86);
            login_button.Name = "login_button";
            login_button.Size = new Size(94, 29);
            login_button.TabIndex = 0;
            login_button.Text = "log in";
            login_button.UseVisualStyleBackColor = false;
            login_button.Click += LoginBtn_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox2.BackColor = Color.BlanchedAlmond;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.DarkGoldenrod;
            textBox2.Location = new Point(970, 49);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 25);
            textBox2.TabIndex = 2;
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGoldenrod;
            label1.Location = new Point(905, 12);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 3;
            label1.Text = "login:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGoldenrod;
            label2.Location = new Point(866, 49);
            label2.Name = "label2";
            label2.Size = new Size(98, 20);
            label2.TabIndex = 4;
            label2.Text = "password:";
            // 
            // LogBox
            // 
            LogBox.Anchor = AnchorStyles.Bottom;
            LogBox.BackColor = Color.BlanchedAlmond;
            LogBox.BorderStyle = BorderStyle.None;
            LogBox.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LogBox.ForeColor = Color.DarkGoldenrod;
            LogBox.Location = new Point(0, 689);
            LogBox.Name = "LogBox";
            LogBox.ReadOnly = true;
            LogBox.Size = new Size(1182, 64);
            LogBox.TabIndex = 5;
            LogBox.Text = "";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox1.BackColor = Color.BlanchedAlmond;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.DarkGoldenrod;
            textBox1.Location = new Point(970, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 25);
            textBox1.TabIndex = 1;
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(157, 12);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(703, 643);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // AllRecipesBtn
            // 
            AllRecipesBtn.BackColor = Color.BlanchedAlmond;
            AllRecipesBtn.FlatAppearance.BorderSize = 0;
            AllRecipesBtn.FlatStyle = FlatStyle.Flat;
            AllRecipesBtn.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AllRecipesBtn.ForeColor = Color.DarkGoldenrod;
            AllRecipesBtn.Location = new Point(12, 12);
            AllRecipesBtn.Name = "AllRecipesBtn";
            AllRecipesBtn.Size = new Size(118, 29);
            AllRecipesBtn.TabIndex = 7;
            AllRecipesBtn.Text = "All Recipes";
            AllRecipesBtn.TextAlign = ContentAlignment.MiddleLeft;
            AllRecipesBtn.UseVisualStyleBackColor = false;
            AllRecipesBtn.MouseClick += AllRecipesBtn_Click;
            // 
            // LikedRecipesBtn
            // 
            LikedRecipesBtn.BackColor = Color.BlanchedAlmond;
            LikedRecipesBtn.FlatAppearance.BorderSize = 0;
            LikedRecipesBtn.FlatStyle = FlatStyle.Flat;
            LikedRecipesBtn.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LikedRecipesBtn.ForeColor = Color.DarkGoldenrod;
            LikedRecipesBtn.Location = new Point(12, 49);
            LikedRecipesBtn.Name = "LikedRecipesBtn";
            LikedRecipesBtn.Size = new Size(118, 29);
            LikedRecipesBtn.TabIndex = 8;
            LikedRecipesBtn.Text = "Liked Recipes";
            LikedRecipesBtn.TextAlign = ContentAlignment.MiddleLeft;
            LikedRecipesBtn.UseVisualStyleBackColor = false;
            LikedRecipesBtn.MouseClick += LikedRecipesBtn_Click;
            // 
            // navPanel
            // 
            navPanel.BackColor = Color.SandyBrown;
            navPanel.Location = new Point(136, 49);
            navPanel.Name = "navPanel";
            navPanel.Size = new Size(14, 29);
            navPanel.TabIndex = 9;
            // 
            // AuthenticationBtn
            // 
            AuthenticationBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            AuthenticationBtn.BackColor = Color.BlanchedAlmond;
            AuthenticationBtn.FlatAppearance.BorderSize = 0;
            AuthenticationBtn.FlatStyle = FlatStyle.Flat;
            AuthenticationBtn.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AuthenticationBtn.ForeColor = Color.DarkGoldenrod;
            AuthenticationBtn.Location = new Point(1012, 641);
            AuthenticationBtn.Name = "AuthenticationBtn";
            AuthenticationBtn.Size = new Size(158, 33);
            AuthenticationBtn.TabIndex = 10;
            AuthenticationBtn.Text = "Authenticate";
            AuthenticationBtn.UseVisualStyleBackColor = false;
            AuthenticationBtn.Click += AuthenticationBtn_Click;
            // 
            // LockIcon
            // 
            LockIcon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LockIcon.BackColor = Color.Transparent;
            LockIcon.Image = (Image)resources.GetObject("LockIcon.Image");
            LockIcon.InitialImage = null;
            LockIcon.Location = new Point(985, 647);
            LockIcon.Name = "LockIcon";
            LockIcon.Size = new Size(20, 20);
            LockIcon.SizeMode = PictureBoxSizeMode.Zoom;
            LockIcon.TabIndex = 11;
            LockIcon.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1182, 753);
            Controls.Add(LockIcon);
            Controls.Add(AuthenticationBtn);
            Controls.Add(navPanel);
            Controls.Add(LikedRecipesBtn);
            Controls.Add(AllRecipesBtn);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(textBox1);
            Controls.Add(LogBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(login_button);
            ForeColor = Color.Coral;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Cooking Recipes App";
            ((System.ComponentModel.ISupportInitialize)LockIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button login_button;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private RichTextBox LogBox;
        private TextBox textBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button AllRecipesBtn;
        private Button LikedRecipesBtn;
        private Panel navPanel;
        private Button AuthenticationBtn;
        private PictureBox LockIcon;
    }
}
