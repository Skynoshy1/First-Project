//using System;
//using System.Linq;
//using Identifiable_Object;

//namespace Identifiable_Object
//{
//    public class Player : GameObject, IHaveInventory
//    {
//        private Inventory _inventory;

//        private Location _location;

//        public Player(string name, string desc) : base(new string[] { "me", "inventory" }, name, desc)
//        {
//            _inventory = new Inventory();

//            _location = null;
//        }

//        public Location Location { get => _location; set => _location = value; }

//        public GameObject Locate(string id)
//        {
//            if (this.AreYou(id))
//            {
//                return this;
//            }

//            Item foundItem = _inventory.Fetch(id);

//            if (foundItem != null)
//            {
//                return foundItem;
//            }

//            if (Location != null)
//            {
//                GameObject foundinthelocation = Location.Locate(id);

//                if (foundinthelocation != null)
//                {
//                    return foundinthelocation;
//                }
//            }

//            return null;
//        }

//        public override string FullDescription
//        {
//            get
//            {
//                string locationinfo = "";

//                if (Location != null)
//                {
//                    locationinfo = $"You are currently in {Location.Name}";
//                }
//                return $"You are {Name}, {base.FullDescription}. You are carrying: \n{_inventory.ItemList}";
//            }
//        }

//        public Inventory Inventory { get { return _inventory; } }


//    }
//}
