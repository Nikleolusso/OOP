namespace MainWindow.cs
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Nbutton = new System.Windows.Forms.Button();
            this.Sbutton = new System.Windows.Forms.Button();
            this.Wbutton = new System.Windows.Forms.Button();
            this.Ebutton = new System.Windows.Forms.Button();
            this.Title = new System.Windows.Forms.Label();
            this.Mission = new System.Windows.Forms.Label();
            this.Navi = new System.Windows.Forms.Label();
            this.WhichRoom = new System.Windows.Forms.Label();
            this.RoomName = new System.Windows.Forms.Label();
            this.dropButton = new System.Windows.Forms.Button();
            this.pickupButton = new System.Windows.Forms.Button();
            this.useButton = new System.Windows.Forms.Button();
            this.haveText = new System.Windows.Forms.Label();
            this.containsText = new System.Windows.Forms.Label();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // Nbutton
            // 
            this.Nbutton.Location = new System.Drawing.Point(466, 132);
            this.Nbutton.Name = "Nbutton";
            this.Nbutton.Size = new System.Drawing.Size(49, 44);
            this.Nbutton.TabIndex = 0;
            this.Nbutton.Text = "N";
            this.Nbutton.UseVisualStyleBackColor = true;
            this.Nbutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // Sbutton
            // 
            this.Sbutton.Location = new System.Drawing.Point(466, 232);
            this.Sbutton.Name = "Sbutton";
            this.Sbutton.Size = new System.Drawing.Size(49, 44);
            this.Sbutton.TabIndex = 1;
            this.Sbutton.Text = "S";
            this.Sbutton.UseVisualStyleBackColor = true;
            // 
            // Wbutton
            // 
            this.Wbutton.Location = new System.Drawing.Point(408, 182);
            this.Wbutton.Name = "Wbutton";
            this.Wbutton.Size = new System.Drawing.Size(49, 44);
            this.Wbutton.TabIndex = 2;
            this.Wbutton.Text = "W";
            this.Wbutton.UseVisualStyleBackColor = true;
            // 
            // Ebutton
            // 
            this.Ebutton.Location = new System.Drawing.Point(527, 182);
            this.Ebutton.Name = "Ebutton";
            this.Ebutton.Size = new System.Drawing.Size(49, 44);
            this.Ebutton.TabIndex = 3;
            this.Ebutton.Text = "E";
            this.Ebutton.UseVisualStyleBackColor = true;
            this.Ebutton.Click += new System.EventHandler(this.Ebutton_Click);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Papyrus", 20F);
            this.Title.Location = new System.Drawing.Point(12, -1);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(184, 42);
            this.Title.TabIndex = 4;
            this.Title.Text = "Your Mission:";
            // 
            // Mission
            // 
            this.Mission.AutoSize = true;
            this.Mission.Font = new System.Drawing.Font("Papyrus", 13F);
            this.Mission.Location = new System.Drawing.Point(14, 33);
            this.Mission.Name = "Mission";
            this.Mission.Size = new System.Drawing.Size(501, 56);
            this.Mission.TabIndex = 5;
            this.Mission.Text = "Navigate through the rooms of the old mansion and find the exit. \r\nAvoid the tort" +
    "ure chamber, becaue you would die instantly!";
            this.Mission.Click += new System.EventHandler(this.label2_Click);
            // 
            // Navi
            // 
            this.Navi.AutoSize = true;
            this.Navi.Location = new System.Drawing.Point(457, 110);
            this.Navi.Name = "Navi";
            this.Navi.Size = new System.Drawing.Size(58, 13);
            this.Navi.TabIndex = 6;
            this.Navi.Text = "Navigation";
            // 
            // WhichRoom
            // 
            this.WhichRoom.AutoSize = true;
            this.WhichRoom.Location = new System.Drawing.Point(23, 97);
            this.WhichRoom.Name = "WhichRoom";
            this.WhichRoom.Size = new System.Drawing.Size(94, 13);
            this.WhichRoom.TabIndex = 7;
            this.WhichRoom.Text = "You\'re currently in:";
            // 
            // RoomName
            // 
            this.RoomName.AutoSize = true;
            this.RoomName.Font = new System.Drawing.Font("Matura MT Script Capitals", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomName.ForeColor = System.Drawing.Color.Red;
            this.RoomName.Location = new System.Drawing.Point(21, 110);
            this.RoomName.Name = "RoomName";
            this.RoomName.Size = new System.Drawing.Size(172, 26);
            this.RoomName.TabIndex = 8;
            this.RoomName.Text = "Room in question.";
            this.RoomName.Click += new System.EventHandler(this.RoomName_Click);
            // 
            // dropButton
            // 
            this.dropButton.Location = new System.Drawing.Point(164, 172);
            this.dropButton.Name = "dropButton";
            this.dropButton.Size = new System.Drawing.Size(75, 23);
            this.dropButton.TabIndex = 9;
            this.dropButton.Text = "Drop >";
            this.dropButton.UseVisualStyleBackColor = true;
            this.dropButton.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // pickupButton
            // 
            this.pickupButton.Location = new System.Drawing.Point(164, 199);
            this.pickupButton.Name = "pickupButton";
            this.pickupButton.Size = new System.Drawing.Size(75, 23);
            this.pickupButton.TabIndex = 10;
            this.pickupButton.Text = "< Pick Up";
            this.pickupButton.UseVisualStyleBackColor = true;
            this.pickupButton.Click += new System.EventHandler(this.pickupButton_Click);
            // 
            // useButton
            // 
            this.useButton.Location = new System.Drawing.Point(26, 268);
            this.useButton.Name = "useButton";
            this.useButton.Size = new System.Drawing.Size(75, 23);
            this.useButton.TabIndex = 11;
            this.useButton.Text = "Use";
            this.useButton.UseVisualStyleBackColor = true;
            this.useButton.Click += new System.EventHandler(this.useButton_Click);
            // 
            // haveText
            // 
            this.haveText.AutoSize = true;
            this.haveText.Location = new System.Drawing.Point(23, 145);
            this.haveText.Name = "haveText";
            this.haveText.Size = new System.Drawing.Size(56, 13);
            this.haveText.TabIndex = 12;
            this.haveText.Text = "You have:";
            // 
            // containsText
            // 
            this.containsText.AutoSize = true;
            this.containsText.Location = new System.Drawing.Point(252, 145);
            this.containsText.Name = "containsText";
            this.containsText.Size = new System.Drawing.Size(98, 13);
            this.containsText.TabIndex = 13;
            this.containsText.Text = "The room contains:";
            this.containsText.Click += new System.EventHandler(this.containsText_Click);
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Location = new System.Drawing.Point(255, 161);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(120, 95);
            this.listBox2.TabIndex = 14;
            this.listBox2.SelectedIndexChanged += new System.EventHandler(this.containsList_SelectedIndexChanged);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(26, 161);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(120, 95);
            this.listBox1.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 303);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.containsText);
            this.Controls.Add(this.haveText);
            this.Controls.Add(this.useButton);
            this.Controls.Add(this.pickupButton);
            this.Controls.Add(this.dropButton);
            this.Controls.Add(this.RoomName);
            this.Controls.Add(this.WhichRoom);
            this.Controls.Add(this.Navi);
            this.Controls.Add(this.Mission);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.Ebutton);
            this.Controls.Add(this.Wbutton);
            this.Controls.Add(this.Sbutton);
            this.Controls.Add(this.Nbutton);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Nbutton;
        private System.Windows.Forms.Button Sbutton;
        private System.Windows.Forms.Button Wbutton;
        private System.Windows.Forms.Button Ebutton;
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label Mission;
        private System.Windows.Forms.Label Navi;
        private System.Windows.Forms.Label WhichRoom;
        private System.Windows.Forms.Label RoomName;
        private System.Windows.Forms.Button dropButton;
        private System.Windows.Forms.Button pickupButton;
        private System.Windows.Forms.Button useButton;
        private System.Windows.Forms.Label haveText;
        private System.Windows.Forms.Label containsText;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.ListBox listBox1;
    }
}

