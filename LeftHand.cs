using System;
using System.Linq;

namespace Identifiable_Object
{
    public class LeftHand : Item, IHaveInventory
    {
        private Inventory _lefthandinventory;
        
        public LeftHand(string[] idents, string name, string desc) : base(idents, name, desc)
        {
            _lefthandinventory = new Inventory();
        }
        public Inventory Inventory { get { return _lefthandinventory; } }

        public GameObject Locate(string id)
        {
            if (this.AreYou(id))
            {
                return this;
            }

            return _lefthandinventory.Fetch(id);
        }
        public override string FullDescription
        {
            get
            {
                return $"So in your {Name} there are {_lefthandinventory.ItemList}";
            }
        }


    }
}
