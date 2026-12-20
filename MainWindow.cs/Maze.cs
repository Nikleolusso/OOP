using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MainWindow.cs
{
    public class Maze
    {
        private Room startRoom;
        private Room winningRoom;
        private Room losingRoom;
        private Player player;

        public Maze()
        {
            
            Room kitchen = new Room("Kitchen");
            Room livingRoom = new Room("Living Room");
            Room exit = new Room("Exit");
            Room bathroom= new Room("Bathroom");
            Room bedroom = new Room("Bedroom");
            Room tortureChamber = new Room("Torture Chamber");

            this.player = new Player(bathroom);

            Item Broom = new Item("Broom", true);
            bathroom.addItem(Broom);
            Item Dishcloth = new Item("Dishcloth", true);
            player.addItem(Dishcloth);
            Item Table = new Item("Table", false);
            kitchen.addItem(Table);


            kitchen.setConnectedRooms(null, livingRoom, bathroom, null); // N, E, S, W
            livingRoom.setConnectedRooms(null, exit, bedroom, kitchen); // N, E, S, W
            exit.setConnectedRooms(null, null, null, livingRoom); // N, E, S, W
            bathroom.setConnectedRooms(kitchen, bedroom, null, null); // N, E, S, W
            bedroom.setConnectedRooms(livingRoom, null, tortureChamber, bathroom); // N, E, S, W
            tortureChamber.setConnectedRooms(bedroom, null, null, null); // N, E, S, W

            this.startRoom = bathroom;
            this.winningRoom = exit;
            this.losingRoom = tortureChamber;
            // it is sufficient to only store starting and exiting points, because all other rooms can be accessed via the direction references set
            // the rooms aren't deleted by the garbage collector, as long as there are references to them. Setting up the map gives at least one refernce to each room
        }

        public Player getPlayer()
        {
            return this.player;
        }

        public Room getStartRoom()
        {
            return this.startRoom;
        }

        public Room getWinningRoom()
        {
            return this.winningRoom;
        }

        public Room getLosingRoom()
        {
            return this.losingRoom;
        }
    }
}