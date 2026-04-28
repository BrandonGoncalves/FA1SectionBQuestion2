namespace HomeAffairsDigitalIdentityProcessor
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
            HeadingLabel = new Label();
            label1 = new Label();
            nameTextBox = new TextBox();
            label2 = new Label();
            IDTextBox = new TextBox();
            label3 = new Label();
            CitizenComboBox = new ComboBox();
            button1 = new Button();
            validateIDLabel = new Label();
            validLabel = new Label();
            DigitalCitizenInfo = new ListBox();
            generateProfileButton = new Button();
            SuspendLayout();
            // 
            // HeadingLabel
            // 
            HeadingLabel.AutoSize = true;
            HeadingLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            HeadingLabel.ForeColor = Color.Green;
            HeadingLabel.Location = new Point(640, 11);
            HeadingLabel.Name = "HeadingLabel";
            HeadingLabel.Size = new Size(435, 31);
            HeadingLabel.TabIndex = 0;
            HeadingLabel.Text = "Home Affairs Digital Identity Processor";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(640, 64);
            label1.Name = "label1";
            label1.Size = new Size(132, 20);
            label1.TabIndex = 1;
            label1.Text = "Enter your Name:";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(822, 61);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(241, 27);
            nameTextBox.TabIndex = 2;
            nameTextBox.TextChanged += nameTextBox_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(640, 114);
            label2.Name = "label2";
            label2.Size = new Size(106, 20);
            label2.TabIndex = 3;
            label2.Text = "Enter your ID:";
            // 
            // IDTextBox
            // 
            IDTextBox.Location = new Point(822, 111);
            IDTextBox.Name = "IDTextBox";
            IDTextBox.Size = new Size(241, 27);
            IDTextBox.TabIndex = 4;
            IDTextBox.TextChanged += IDTextBox_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(640, 162);
            label3.Name = "label3";
            label3.Size = new Size(151, 20);
            label3.TabIndex = 5;
            label3.Text = "Choose your Citizen:";
            // 
            // CitizenComboBox
            // 
            CitizenComboBox.FormattingEnabled = true;
            CitizenComboBox.Location = new Point(822, 159);
            CitizenComboBox.Name = "CitizenComboBox";
            CitizenComboBox.Size = new Size(241, 28);
            CitizenComboBox.TabIndex = 6;
            CitizenComboBox.SelectedIndexChanged += CitizenComboBox_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(864, 215);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 7;
            button1.Text = "Validate ID";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // validateIDLabel
            // 
            validateIDLabel.AutoSize = true;
            validateIDLabel.Location = new Point(822, 270);
            validateIDLabel.Name = "validateIDLabel";
            validateIDLabel.Size = new Size(0, 20);
            validateIDLabel.TabIndex = 8;
            // 
            // validLabel
            // 
            validLabel.AutoSize = true;
            validLabel.Location = new Point(822, 270);
            validLabel.Name = "validLabel";
            validLabel.Size = new Size(50, 20);
            validLabel.TabIndex = 9;
            validLabel.Text = "label4";
            validLabel.Click += validLabel_Click;
            // 
            // DigitalCitizenInfo
            // 
            DigitalCitizenInfo.FormattingEnabled = true;
            DigitalCitizenInfo.Location = new Point(822, 316);
            DigitalCitizenInfo.Name = "DigitalCitizenInfo";
            DigitalCitizenInfo.Size = new Size(241, 164);
            DigitalCitizenInfo.TabIndex = 10;
            DigitalCitizenInfo.SelectedIndexChanged += DigitalCitizenInfo_SelectedIndexChanged;
            // 
            // generateProfileButton
            // 
            generateProfileButton.BackColor = Color.Green;
            generateProfileButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            generateProfileButton.Location = new Point(864, 529);
            generateProfileButton.Name = "generateProfileButton";
            generateProfileButton.Size = new Size(137, 29);
            generateProfileButton.TabIndex = 11;
            generateProfileButton.Text = "Generate Profile";
            generateProfileButton.UseVisualStyleBackColor = false;
            generateProfileButton.Click += generateProfileButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Salmon;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1262, 625);
            Controls.Add(generateProfileButton);
            Controls.Add(DigitalCitizenInfo);
            Controls.Add(validLabel);
            Controls.Add(validateIDLabel);
            Controls.Add(button1);
            Controls.Add(CitizenComboBox);
            Controls.Add(label3);
            Controls.Add(IDTextBox);
            Controls.Add(label2);
            Controls.Add(nameTextBox);
            Controls.Add(label1);
            Controls.Add(HeadingLabel);
            Name = "Form1";
            Text = "Home Affairs Digital Identity Processor";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label HeadingLabel;
        private Label label1;
        private TextBox nameTextBox;
        private Label label2;
        private TextBox IDTextBox;
        private Label label3;
        private ComboBox CitizenComboBox;
        private Button button1;
        private Label validateIDLabel;
        private Label validLabel;
        private ListBox DigitalCitizenInfo;
        private Button generateProfileButton;
    }
}
