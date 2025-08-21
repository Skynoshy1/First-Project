using System;


namespace Identifiable_Object
{
    // Ở đây ta sẽ khởi tạo các giá trị mặc định mà 1 người chơi (Player) sẽ có như kiểu location hay inventory (kho đồ)
    public class Player : GameObject, IHaveInventory // Để ý ở đây player kế thừa tử cả  GameObject lẫn IHaveinventory qua đó chứng tỏ cho ta một điều là
        // Các đối tượng thuộc lớp Player đều sẽ có các thuộc tính cơ bản như Name, Ident, description và có khả năng chứa đồ (Có inventory) và định vị item bên trong inventory 
    {
        private Inventory _inventory;  // Tạo 1 biến inventory được dùng để làm kho đồ cho người chơi

        private Location _location;  // Thêm 1 giá trị mặc định cho Player là location để chứng tỏ Player lúc này còn có thêm 1 thuộc tính cần phải nhận biết nữa
        // Đó chỉnh là location của Player là vị trí hiện tại người chơi đang ở đâu, có vật phẩm gì bên trong khu người chơi đang đứng hay là không 

        public Player(string name, string desc) : base(new string[] { "me", "inventory" }, name, desc)  // Khởi tạo 1 constructor để khai báo các biến thuộc lớp player
            // Cái này thường chỉ được dùng ở đầu khi ta muốn tạo 1 người chơi mới với các thuộc tính cần khai báo là name và description
            // Đồng thời ta thấy ở đây do chúng ta để ý là GameOBject yêu cầu phải khai báo đủ 3 thuộc tính đó là Ident, Name và Des nhưng ở đây 
            // Ta khai báo là chỉ nhận vào name và desscription nên nó sẽ còn thiếu ident 
            // Nên thay vì để người dùng tự nhập ta sẽ mặc định luôn idents để nhận diện chính người chơi đó là thông qua "me" hoặc là "inventory"
            // Qua đó nếu ta dùng look at me hay look at inventory thì có nghĩa là ta đang tự nhìn vào bản thân mình 
        {
            _inventory = new Inventory();  // Khai báo kho đồ của người dùng (inventory)

            _location = null;  // KHởi tạo giâ trị mặc định cho location là null nghĩa là ban đầu người chơi sẽ không ở đâu cả 
        }

        public Location Location { get => _location; set => _location = value; }
         // CŨng như bên kia tạo 1 placeholder cho location của người chơi
        public GameObject Locate(string id) // Đây là phương thức giúp ta tìm kiếm 1 thứ gì đó trong thế giới game của chúng ta và sau đó trả về cho 
            // Một biến hay value là con của lớp GameObject nghĩa là trả về 1 thứ có đầy đủ các thuộc tính như name, ident,  và description
        {
            if (this.AreYou(id))  // Kiểm tra xem liệu ID đang được tìm kiếm có phải là chính người chơi hay không (VD "me" hay "inventory")
            {
                return this;  // nếu đúng là vấy thì trả về cho ta là chính người chơi hiện tại với đầy đủ các name, ident và description
            }

            Item foundItem = _inventory.Fetch(id);  // Nếu ID đang tìm không phải là người chơi thì hệ thống sẽ tiếp tục tạo 1 biến để chứa vật phẩm mà 
            // người chơi đang muốn tìm bên trong kho đồ hiện tại (_inventory ở đây là kho đồ hiện tại của người chơi còn ID là thứ mà người chơi đang muốn tìm)

            if (foundItem != null)
            {
                return foundItem;
            }

            if (Location != null)  // Thêm 1 nhận diện nếu như location của người không phải là null tức là người chơi đang thực sự đứng ở đâu đó
            { 
                GameObject foundinthelocation = Location.Locate(id); // Tìm ID của location nơi mà người chơi đang đứng bằng cách dùng lệnh Locate từ class Location (Tức là vị trí người chơi đang ở )
                // Câu này có nghĩa là đầu tiên ta sẽ tìm ID của nơi người dùng đang đứng là ở đâu (ví đụ là "temple", "Chamber")

                if (foundinthelocation != null)  // Nếu kết qả không null tức là lệnh Locate có trả về cho ta giá trị ID của location nơi mà người chơi đang đứngv
                {
                    return foundinthelocation;  // Trả về cho method Locate này trong Player là Location hiện tại của người dùng 
                }
            }

            return null; // Còn không thì trả về null tức là không có gì 
        }

        public override string FullDescription  // Ở đây chúng ta sẽ điều chỉnh lại cái FullDescription của player khi chúng ta gọi Look at me 
            // Thay vì như bên gameObject là chỉ có trả về đúng cái description của bản thân thôi, hay dễ hiểu hơn là chỉ có y chang như dạng chúng ta nhập vào
            // Thì bây giờ chúng ta sẽ ghi đè lên cách print out đó bằng cái ta mong muốn để khi chúng ta gọi player.FullDescription nó sẽ có dạng nhưu bên dưới đây
        {
            get
            {
                string locationinfo = "";  // Tạo 1 biến để chứa thông tin về vị trí nơi mà người chơi đang đứng 

                if (Location != null)  // Nếu thông tin về location của người chơi là không bị null, có thể nói ở đây là luôn luôn đúng
                {
                    locationinfo = $"You are currently in {Location.Name}";  // Thì gán giá trị cho biến đó là dòng string sau kèm thêm location.Name tức là tên của location
                }
                return $"You are {Name}, {base.FullDescription}. You are carrying: \n{_inventory.ItemList}";
                // Sau đó trả về cho ta dòng bên trên để miêu tả về người chơi bao gồm có Name(tên), base.FullDecription là dạng fullDescription ban đầu của gameObject
                // Chữ base ở đây tức là lấy cái FullDescription gốc để in ra, và trong GameOBject tức là cái base của class Player này thì FullDescription sẽ trả về Description khi ta khai báo 
                // Nên ở đây nó sẽ trả về là cái dòng description khi chúng ta khai báo player 
                // Ví dụ nếu ta khai báo là "Khang","A mighty soldier" thì khi gặp dòng base.FullDescription nó sẽ trả về "A mighty soldier"
                // Đây là một cách giúp chúng ta kết hợp giữa cái mới và cái cũ mà không bị gặp lỗi
                // Và cuối cùng trong đó là _inventory.ItemList thì dòng này sẽ in ra các vật phẩm bên trong _inventory tức là kho đồ của người chơi sau khi chúng ta put item đó vào trong Inventory
            }
        }

        public Inventory Inventory { get { return _inventory; } }

        
    }
}
