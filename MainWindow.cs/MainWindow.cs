using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainWindow.cs
{
    public partial class MainWindow : Form
    {
        private Maze maze;
        private Player player;
        public MainWindow()
        {
            InitializeComponent();
            this.maze = new Maze();
            this.player = new Player(maze.getStartRoom());
            this.updateRoom();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Ebutton_Click(object sender, EventArgs e)
        {
            //hello >0
        }

        private void RoomName_Click(object sender, EventArgs e)
        {

        }
        private void updateRoom()
        {
            this.RoomName.Text = this.player.getCurrentRoom().getName();
        }
        private void movePlayer(char direction)
        {
            if(this.player.move(direction))
            {
                this.updateRoom();
                if(this.player.getCurrentRoom() == this.maze.getWinningRoom())
                {
                    MessageBox.Show("Congratulations! You won!");
                    Close();
                }
                else if(this.player.getCurrentRoom() == this.maze.getLosingRoom())
                {
                    MessageBox.Show("Sorry, you lost!");
                    Close();
                }
            else
                {
                    MessageBox.Show("Sorry, you can't move in that direction!"); // Display an error message if the player can't move in that direction
                }
            }
        }
    }
}
