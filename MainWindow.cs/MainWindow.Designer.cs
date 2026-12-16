namespace MainWindow.cs
{
    partial class MainWindow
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
            this.haveText = new System.Windows.Forms.Label();
            this.containsText = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.dropButton = new System.Windows.Forms.Button();
            this.pickupButton = new System.Windows.Forms.Button();
            this.useButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Nbutton
            // 
            this.Nbutton.Location = new System.Drawing.Point(926, 290);
            this.Nbutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Nbutton.Name = "Nbutton";
            this.Nbutton.Size = new System.Drawing.Size(130, 121);
            this.Nbutton.TabIndex = 0;
            this.Nbutton.Text = "N";
            this.Nbutton.UseVisualStyleBackColor = true;
            this.Nbutton.Click += new System.EventHandler(this.Nbutton_Click);
            // 
            // Sbutton
            // 
            this.Sbutton.Location = new System.Drawing.Point(926, 525);
            this.Sbutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Sbutton.Name = "Sbutton";
            this.Sbutton.Size = new System.Drawing.Size(130, 121);
            this.Sbutton.TabIndex = 1;
            this.Sbutton.Text = "S";
            this.Sbutton.UseVisualStyleBackColor = true;
            this.Sbutton.Click += new System.EventHandler(this.Sbutton_Click);
            // 
            // Wbutton
            // 
            this.Wbutton.Location = new System.Drawing.Point(800, 408);
            this.Wbutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Wbutton.Name = "Wbutton";
            this.Wbutton.Size = new System.Drawing.Size(130, 121);
            this.Wbutton.TabIndex = 2;
            this.Wbutton.Text = "W";
            this.Wbutton.UseVisualStyleBackColor = true;
            this.Wbutton.Click += new System.EventHandler(this.Wbutton_Click);
            // 
            // Ebutton
            // 
            this.Ebutton.Location = new System.Drawing.Point(1052, 408);
            this.Ebutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Ebutton.Name = "Ebutton";
            this.Ebutton.Size = new System.Drawing.Size(130, 121);
            this.Ebutton.TabIndex = 3;
            this.Ebutton.Text = "E";
            this.Ebutton.UseVisualStyleBackColor = true;
            this.Ebutton.Click += new System.EventHandler(this.Ebutton_Click);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Papyrus", 20F);
            this.Title.Location = new System.Drawing.Point(24, 17);
            this.Title.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(368, 85);
            this.Title.TabIndex = 4;
            this.Title.Text = "Your Mission:";
            this.Title.Click += new System.EventHandler(this.Title_Click);
            // 
            // Mission
            // 
            this.Mission.AutoSize = true;
            this.Mission.Font = new System.Drawing.Font("Papyrus", 13F);
            this.Mission.Location = new System.Drawing.Point(24, 96);
            this.Mission.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Mission.Name = "Mission";
            this.Mission.Size = new System.Drawing.Size(973, 110);
            this.Mission.TabIndex = 5;
            this.Mission.Text = "Navigate through the rooms of the old mansion and find the exit. \r\nAvoid the tort" +
    "ure chamber, becaue you would die instantly!";
            this.Mission.Click += new System.EventHandler(this.InfoText_Click);
            // 
            // Navi
            // 
            this.Navi.AutoSize = true;
            this.Navi.Location = new System.Drawing.Point(932, 244);
            this.Navi.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Navi.Name = "Navi";
            this.Navi.Size = new System.Drawing.Size(114, 25);
            this.Navi.TabIndex = 6;
            this.Navi.Text = "Navigation";
            this.Navi.Click += new System.EventHandler(this.Navi_Click);
            // 
            // WhichRoom
            // 
            this.WhichRoom.AutoSize = true;
            this.WhichRoom.Location = new System.Drawing.Point(46, 213);
            this.WhichRoom.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.WhichRoom.Name = "WhichRoom";
            this.WhichRoom.Size = new System.Drawing.Size(192, 25);
            this.WhichRoom.TabIndex = 7;
            this.WhichRoom.Text = "You\'re currently in:";
            this.WhichRoom.Click += new System.EventHandler(this.WhichRoom_Click);
            // 
            // RoomName
            // 
            this.RoomName.AutoSize = true;
            this.RoomName.Font = new System.Drawing.Font("Matura MT Script Capitals", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomName.ForeColor = System.Drawing.Color.Red;
            this.RoomName.Location = new System.Drawing.Point(42, 262);
            this.RoomName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.RoomName.Name = "RoomName";
            this.RoomName.Size = new System.Drawing.Size(341, 53);
            this.RoomName.TabIndex = 8;
            this.RoomName.Text = "Room in question.";
            this.RoomName.Click += new System.EventHandler(this.RoomName_Click);
            // 
            // haveText
            // 
            this.haveText.AutoSize = true;
            this.haveText.Location = new System.Drawing.Point(52, 346);
            this.haveText.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.haveText.Name = "haveText";
            this.haveText.Size = new System.Drawing.Size(116, 25);
            this.haveText.TabIndex = 9;
            this.haveText.Text = "You have: ";
            // 
            // containsText
            // 
            this.containsText.AutoSize = true;
            this.containsText.Location = new System.Drawing.Point(512, 346);
            this.containsText.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.containsText.Name = "containsText";
            this.containsText.Size = new System.Drawing.Size(214, 25);
            this.containsText.TabIndex = 10;
            this.containsText.Text = "The Room Contains: ";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 25;
            this.listBox1.Location = new System.Drawing.Point(52, 377);
            this.listBox1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(236, 179);
            this.listBox1.TabIndex = 11;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.ItemHeight = 25;
            this.listBox2.Location = new System.Drawing.Point(518, 377);
            this.listBox2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(236, 179);
            this.listBox2.TabIndex = 12;
            // 
            // dropButton
            // 
            this.dropButton.Location = new System.Drawing.Point(334, 377);
            this.dropButton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.dropButton.Name = "dropButton";
            this.dropButton.Size = new System.Drawing.Size(150, 44);
            this.dropButton.TabIndex = 13;
            this.dropButton.Text = "Drop >";
            this.dropButton.UseVisualStyleBackColor = true;
            // 
            // pickupButton
            // 
            this.pickupButton.Location = new System.Drawing.Point(334, 433);
            this.pickupButton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pickupButton.Name = "pickupButton";
            this.pickupButton.Size = new System.Drawing.Size(150, 44);
            this.pickupButton.TabIndex = 14;
            this.pickupButton.Text = "< Pick Up";
            this.pickupButton.UseVisualStyleBackColor = true;
            // 
            // useButton
            // 
            this.useButton.Location = new System.Drawing.Point(52, 573);
            this.useButton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.useButton.Name = "useButton";
            this.useButton.Size = new System.Drawing.Size(150, 44);
            this.useButton.TabIndex = 15;
            this.useButton.Text = "Use";
            this.useButton.UseVisualStyleBackColor = true;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 667);
            this.Controls.Add(this.useButton);
            this.Controls.Add(this.pickupButton);
            this.Controls.Add(this.dropButton);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.containsText);
            this.Controls.Add(this.haveText);
            this.Controls.Add(this.RoomName);
            this.Controls.Add(this.WhichRoom);
            this.Controls.Add(this.Navi);
            this.Controls.Add(this.Mission);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.Ebutton);
            this.Controls.Add(this.Wbutton);
            this.Controls.Add(this.Sbutton);
            this.Controls.Add(this.Nbutton);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MainWindow";
            this.Text = "Form1";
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
        private System.Windows.Forms.Label haveText;
        private System.Windows.Forms.Label containsText;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Button dropButton;
        private System.Windows.Forms.Button pickupButton;
        private System.Windows.Forms.Button useButton;
    }
}

