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
            this.player = this.maze.getPlayer();
            this.updateRoom();
        }

        private void Nbutton_Click(object sender, EventArgs e)
        {
            this.movePlayer('N');
        }

        private void InfoText_Click(object sender, EventArgs e)
        {

       }

        private void Ebutton_Click(object sender, EventArgs e)
        {
            this.movePlayer('E');
        }

        private void RoomName_Click(object sender, EventArgs e)
        {

        }
        private void Sbutton_Click(object sender, EventArgs e)
        {
            this.movePlayer('S');
        }

        private void Wbutton_Click(object sender, EventArgs e)
        {
            this.movePlayer('W');
        }

        private void Title_Click(object sender, EventArgs e)
        {

        }

        private void WhichRoom_Click(object sender, EventArgs e)
        {

        }
        private void updateRoom()
        {
            this.RoomName.Text = this.player.getCurrentRoom().getName();

            this.listBoxBag.Items.Clear();
            foreach (Item it in this.player.getBag())
            {
                this.listBoxBag.Items.Add(it);
            }

            this.listBoxContent.Items.Clear();
            foreach (Item it in this.player.getCurrentRoom().getContent())
            {
                this.listBoxContent.Items.Add(it);
            }

        }
        private void movePlayer(char direction)
        {
            if (this.player.move(direction))
            {
                this.updateRoom();
                if (this.player.getCurrentRoom() == this.maze.getWinningRoom())
                {
                    MessageBox.Show("Congratulations! You won!");
                    Close();
                }
                else if (this.player.getCurrentRoom() == this.maze.getLosingRoom())
                {
                    MessageBox.Show("Sorry, you lost!");
                    Close();
                }
            }
            else
            {
                MessageBox.Show("Sorry, you can't move in that direction!"); // Display an error message 
            }
        }

        private void Navi_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dropButton_Click(object sender, EventArgs e)
        {
            Item it = (Item)this.listBoxBag.SelectedItem;
            if (it != null)
            {  
                this.listBoxContent.Items.Add(it);
                this.listBoxBag.Items.Remove(it);
                this.player.removeItem(it);
                this.player.getCurrentRoom().addItem(it);

                updateRoom();
            }
            else
            {
                MessageBox.Show("Please select an item to drop.");
            }
            
        }

        private void pickupButton_Click(object sender, EventArgs e)
        {
            Item it = (Item)this.listBoxContent.SelectedItem;
            if (it != null && it.isPickable() == true)
            {
                this.player.addItem(it);
                this.listBoxBag.Items.Add(it);

                this.listBoxContent.Items.Remove(it);
                this.player.getCurrentRoom().removeItem(it);

                updateRoom();

            }
            else if (it != null && it.isPickable() == false)
            {
                MessageBox.Show("That item cannot be picked up.");
            }
            else
            {
                MessageBox.Show("Please select an item to pick up.");
            }
        }
    }
}
