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
            this.SuspendLayout();
            // 
            // Nbutton
            // 
            this.Nbutton.Location = new System.Drawing.Point(618, 252);
            this.Nbutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Nbutton.Name = "Nbutton";
            this.Nbutton.Size = new System.Drawing.Size(190, 67);
            this.Nbutton.TabIndex = 0;
            this.Nbutton.Text = "N";
            this.Nbutton.UseVisualStyleBackColor = true;
            this.Nbutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // Sbutton
            // 
            this.Sbutton.Location = new System.Drawing.Point(618, 392);
            this.Sbutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Sbutton.Name = "Sbutton";
            this.Sbutton.Size = new System.Drawing.Size(190, 67);
            this.Sbutton.TabIndex = 1;
            this.Sbutton.Text = "S";
            this.Sbutton.UseVisualStyleBackColor = true;
            // 
            // Wbutton
            // 
            this.Wbutton.Location = new System.Drawing.Point(416, 313);
            this.Wbutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Wbutton.Name = "Wbutton";
            this.Wbutton.Size = new System.Drawing.Size(190, 67);
            this.Wbutton.TabIndex = 2;
            this.Wbutton.Text = "W";
            this.Wbutton.UseVisualStyleBackColor = true;
            // 
            // Ebutton
            // 
            this.Ebutton.Location = new System.Drawing.Point(820, 313);
            this.Ebutton.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Ebutton.Name = "Ebutton";
            this.Ebutton.Size = new System.Drawing.Size(190, 67);
            this.Ebutton.TabIndex = 3;
            this.Ebutton.Text = "E";
            this.Ebutton.UseVisualStyleBackColor = true;
            this.Ebutton.Click += new System.EventHandler(this.Ebutton_Click);
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Papyrus", 20F);
            this.Title.Location = new System.Drawing.Point(-4, -2);
            this.Title.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(368, 85);
            this.Title.TabIndex = 4;
            this.Title.Text = "Your Mission:";
            // 
            // Mission
            // 
            this.Mission.AutoSize = true;
            this.Mission.Font = new System.Drawing.Font("Papyrus", 10F);
            this.Mission.Location = new System.Drawing.Point(24, 79);
            this.Mission.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Mission.Name = "Mission";
            this.Mission.Size = new System.Drawing.Size(761, 84);
            this.Mission.TabIndex = 5;
            this.Mission.Text = "Navigate through the rooms of the old mansion and find the exit. \r\nAvoid the tort" +
    "ure chamber, becaue you would die instantly!";
            this.Mission.Click += new System.EventHandler(this.label2_Click);
            // 
            // Navi
            // 
            this.Navi.AutoSize = true;
            this.Navi.Location = new System.Drawing.Point(656, 204);
            this.Navi.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Navi.Name = "Navi";
            this.Navi.Size = new System.Drawing.Size(114, 25);
            this.Navi.TabIndex = 6;
            this.Navi.Text = "Navigation";
            // 
            // WhichRoom
            // 
            this.WhichRoom.AutoSize = true;
            this.WhichRoom.Location = new System.Drawing.Point(46, 204);
            this.WhichRoom.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.WhichRoom.Name = "WhichRoom";
            this.WhichRoom.Size = new System.Drawing.Size(192, 25);
            this.WhichRoom.TabIndex = 7;
            this.WhichRoom.Text = "You\'re currently in:";
            // 
            // RoomName
            // 
            this.RoomName.AutoSize = true;
            this.RoomName.Font = new System.Drawing.Font("Matura MT Script Capitals", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoomName.ForeColor = System.Drawing.Color.Red;
            this.RoomName.Location = new System.Drawing.Point(42, 252);
            this.RoomName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.RoomName.Name = "RoomName";
            this.RoomName.Size = new System.Drawing.Size(341, 53);
            this.RoomName.TabIndex = 8;
            this.RoomName.Text = "Room in question.";
            this.RoomName.Click += new System.EventHandler(this.RoomName_Click);
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 483);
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
    }
}

