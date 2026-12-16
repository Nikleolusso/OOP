using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MainWindow.cs
{
    public class Item
    {
        private string name;
        private bool pickable;

        public Item(string name, bool pickable)
        {
            this.name = name;
            this.pickable = pickable;
        }

        public override string ToString()
        {
            return this.name;
        }

        public bool isPickable()
        {
            return this.pickable;
        }

        public void use(Player user)
        {
            throw new System.NotImplementedException(); //empty for now, will be implemented later
        }
    }
}