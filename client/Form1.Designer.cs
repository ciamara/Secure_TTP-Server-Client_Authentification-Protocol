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
            usernameBox = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            AllRecipesBtn = new Button();
            LikedRecipesBtn = new Button();
            navPanel = new Panel();
            LockIcon = new PictureBox();
            serviceRequestBtn = new Button();
            LikeButton = new Button();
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
            login_button.ForeColor = Color.Coral;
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
            label1.ForeColor = Color.Coral;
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
            label2.ForeColor = Color.Coral;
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
            LogBox.Location = new Point(0, 550);
            LogBox.Name = "LogBox";
            LogBox.ReadOnly = true;
            LogBox.Size = new Size(1182, 203);
            LogBox.TabIndex = 5;
            LogBox.Text = "";
            // 
            // usernameBox
            // 
            usernameBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            usernameBox.BackColor = Color.BlanchedAlmond;
            usernameBox.BorderStyle = BorderStyle.None;
            usernameBox.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernameBox.ForeColor = Color.DarkGoldenrod;
            usernameBox.Location = new Point(970, 12);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(200, 25);
            usernameBox.TabIndex = 1;
            usernameBox.TextAlign = HorizontalAlignment.Center;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(157, 12);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(703, 532);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // AllRecipesBtn
            // 
            AllRecipesBtn.BackColor = Color.BlanchedAlmond;
            AllRecipesBtn.FlatAppearance.BorderSize = 0;
            AllRecipesBtn.FlatStyle = FlatStyle.Flat;
            AllRecipesBtn.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AllRecipesBtn.ForeColor = Color.Coral;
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
            LikedRecipesBtn.ForeColor = Color.Coral;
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
            navPanel.BackColor = Color.Coral;
            navPanel.Location = new Point(136, 12);
            navPanel.Name = "navPanel";
            navPanel.Size = new Size(14, 29);
            navPanel.TabIndex = 9;
            // 
            // LockIcon
            // 
            LockIcon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LockIcon.BackColor = Color.Transparent;
            LockIcon.Image = (Image)resources.GetObject("LockIcon.Image");
            LockIcon.InitialImage = null;
            LockIcon.Location = new Point(879, 12);
            LockIcon.Name = "LockIcon";
            LockIcon.Size = new Size(20, 20);
            LockIcon.SizeMode = PictureBoxSizeMode.Zoom;
            LockIcon.TabIndex = 11;
            LockIcon.TabStop = false;
            // 
            // serviceRequestBtn
            // 
            serviceRequestBtn.Anchor = AnchorStyles.Top;
            serviceRequestBtn.BackColor = Color.BlanchedAlmond;
            serviceRequestBtn.FlatAppearance.BorderSize = 0;
            serviceRequestBtn.FlatStyle = FlatStyle.Flat;
            serviceRequestBtn.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            serviceRequestBtn.Location = new Point(12, 420);
            serviceRequestBtn.Name = "serviceRequestBtn";
            serviceRequestBtn.Size = new Size(118, 29);
            serviceRequestBtn.TabIndex = 0;
            serviceRequestBtn.Text = "Get recipes";
            serviceRequestBtn.UseVisualStyleBackColor = false;
            serviceRequestBtn.Click += ServiceRequestBtn_Click;
            // 
            // LikeButton
            // 
            LikeButton.BackColor = Color.BlanchedAlmond;
            LikeButton.FlatAppearance.BorderSize = 0;
            LikeButton.FlatStyle = FlatStyle.Flat;
            LikeButton.ForeColor = Color.Transparent;
            LikeButton.Image = Properties.Resources.smallheart;
            LikeButton.Location = new Point(12, 87);
            LikeButton.Name = "LikeButton";
            LikeButton.Size = new Size(46, 43);
            LikeButton.TabIndex = 12;
            LikeButton.UseVisualStyleBackColor = false;
            LikeButton.Click += LikeButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1182, 753);
            Controls.Add(LikeButton);
            Controls.Add(serviceRequestBtn);
            Controls.Add(LockIcon);
            Controls.Add(navPanel);
            Controls.Add(LikedRecipesBtn);
            Controls.Add(AllRecipesBtn);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(usernameBox);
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
        private TextBox usernameBox;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button AllRecipesBtn;
        private Button LikedRecipesBtn;
        private Panel navPanel;
        private PictureBox LockIcon;
        private Button serviceRequestBtn;
        private Button LikeButton;
    }
}
