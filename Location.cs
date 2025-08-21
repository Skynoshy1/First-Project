using System;
using System.Linq;
using Identifiable_Object;

namespace Identifiable_Object   
{
    public class Location : GameObject, IHaveInventory
        // Cho class location kế thừa từ class GameObject chứng tỏ nó cx là 1 game object (đối tượng trong game
        // Có nghĩa là location cũng có Name, description, shortdescription và full description cũng như khả năng nhận diện AreYou thông qua Identifiable Object
        // Có nghĩa là ta có thể dùng method AreYou trong Identifable Object để nhận diện Location
        //Đồng thời nó cx kế thừa IHaveInventory chứng tỏ là Location cũng có cho mình 1 inventory (Kho đồ) hay có thể hiểu đó chính là những vật phẩm nằm bên trong cái location đó
        // VD như đền thờ sẽ có bình cổ kiểu vậy (Vậy là Location cũng có khả năng chứa Player hay Bag vào bên trong nó vì ta đã gán nó có thể chứa vật phẩm rồi)
        // ĐỒng thời nó cũng cho phép ta đùng được method Locate(String id)
    {
        private Inventory _inventory;
        // Tạo 1 biens thuộc lớp Inventory để khởi tạo 1 kho đồ cho location của chúng ta 
        // Tạo cái này để ta có thể Put vật phẩm vào bên trong location
        // VD Bỏ bình vô trong đền thờ 

        private List<Path> _paths;  // Tạo 1 list chỉ nhận các thông đứng dưới lớp Path tức những thông tin về phương hướng đi như South, West 
        public Location(string[] idents, string name, string desc) : base(idents, name, desc)
        {
            _inventory = new Inventory();

            _paths = new List<Path>();
        }

        // Khởi tạo các thuộc tính cần thiết khi tạo 1 location bao gồm có identifier, name, và description dựa theo khuôn mẫu từ GameOBject
        // CŨng như khai báo khởi tạo biến đóng vai trò như kho đồ cho location của chúng ta 

       


        public Inventory Inventory {  get { return _inventory; } }
        // Khởi tạo 1 placeholder cho biến inventory của chúng ta để có thể tiện lợi hơn trong việc triển khai method
        // Tức khi ta gọi LocateInventory nó sẽ trả về cho ta giá trị của _locateinventory

        public void AddPath(Path path)  // 1 Method dùng để thêm hướng đi vào trong list _paths 
        {
            if (path != null)
            {
                _paths.Add(path);
            }
        }

        public Path GetPath (String direction)
        {
            return _paths.FirstOrDefault(path => path.AreYou(direction));
        }


        public GameObject Locate(string id)  // Đây là method được dùng để tìm kiếm vật phẩm bên trong cái Location của chúng ta 
            // VD như ta muốn tìm cái bình bên trong location thì ta dùng Location.Locate("vase") kiểu vậy
        {
            if (this.AreYou(id)) // Đầu tiên check xem liệu câu lệnh nhập vào của ng dùng khi nhập đến tên của location VD Như "look at temple" thì cái 
                // Tên temple đó có trùng với idents của location chúng ta đã khởi tạo hay không 
            {
                return this;  // Nếu trùng thì nó sẽ trả về cho ta đúng cái location đó để chúng ta làm việc 
            }

            GameObject FoundInInventory = _inventory.Fetch(id);
            if (FoundInInventory != null)
            {
                return FoundInInventory;
            }

            Path FoundPath = GetPath(id);
            if (FoundPath != null)
            {
                return FoundPath;
            }

            return null;
            // Sau đó nó sẽ thực hiện lệnh tìm bên trong location thông qua method Fetch như ta đã bàn trước đó đây là phương thức giúp ta tìm vật phẩm 
            // Thông qua cái ident đầu tiên của item, nếu có thì nó sẽ trả về cho ta Item đó 
        }

        public override string FullDescription
        {
            get
            {
                string description = $"You are in {Name}. {base.FullDescription}";

                string ListItem = _inventory.ItemList;
                if (ListItem != "nothing")
                {
                    description += $"\nIn this location, you can see:\n{ListItem}";
                }
                else
                {
                    description += $"\nThere is nothing in this location.";
                }

                string ListPath = "";
                if (_paths.Count > 0)
                {
                    ListPath = "\nExits:";
                    foreach (Path path in _paths)
                    {
                        ListPath += $" {path.FirstID}";
                    }
                }
                description += ListPath;

                return description;
            }
        }


    }
}
