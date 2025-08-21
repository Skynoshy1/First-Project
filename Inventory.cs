using System;


namespace Identifiable_Object
{
    public class Inventory // Đây là class sẽ giúp ra triển khai những biến hay những method cần thiết khi chúng ta làm việc liên quan đến Inventory(Kho đồ) của một Object trong game
        // NHư đã phân tích, ta có Player, Bag và Location là 3 class sẽ có Inventory 
    {
        private List<Item> _items;  // Đầu tiên tạo 1 List để chứa cái vật phẩm vào bên trong, tượng trưng như đây chính là kho đồ của chúng ta
        public Inventory()
        {
            _items = new List<Item>();
        }

        // 1 consstructor để khi bất kì biến nào khởi tạo bằng constructor này thì đều sẽ hình thành 1 cái list 
        // VD Inventory _inventory = new Inventory() thì khi này một list trống đã được tạo ra và lưu vào trong biến _inventory
        // KHi đó ta có thể gọi _inventory.Add để thêm vật phẩm vào trong Inventory hoặc .Put


        public bool HasItem(string id)  // Kiểm tra xem liệu có vật phẩm này hay không trong list _items hay ItemList của chúng ta
        {
            
            return _items.Any(item => item.AreYou(id));
            //_items: đây là list items của chúng ta
            // .Any: Phương thức này sẽ duyệt qua từng phần tử bên trong list _items và nếu tìm thấy ít nhất 1 phần tử thỏa mãn điều kiện đi sau đó
            // Tức là điều kiện item.AreYou(): có phần tử trùng với phần tử ta muốn tìm, thì lệnh Any sẽ dừng việc duyệt ngay lập tức 
            // Nếu duyệt mà KHÔNG CÓ phần tử nào ta cần thì nó sẽ trả về giá trị false
            // Biến item nằm riêng ở chỗ item ==> nó đại diện cho từng phần tử mà Any duyệt qua trong list _items với điều kiện là theo mũi tên
            // nó chỉ tới là item.AreYou(), nó như vật đại diện vậy

            // Tóm lại phương thức này kiểm tra xem trong list _items có phần tử nào trùng với phần tử mà ta đang tìm hay là không
            // nếu có thì dừng việc tìm ngay lập tức và trả về cho ta giá trị là true còn không là False
        }

        public void Put(Item itm)   // Phương thức này giúp ta thêm 1 item nào đó vào list _items
        {
            _items.Add(itm);  // Phương thức Add giúp ta thêm item mà ta vừa nêu (itm) vào trong list _items
        }
        // QUa đây ta có thể thấy mỗi khi chúng ta muốn thêm 1 vật phẩm vào trong inventory nào đó thì câu lệnh chúng ta sẽ gồm có 3 phần
        // player.Inventory.Put() thì Player chính là Object có chứa inventory mà ta muốn store vào, Inventory là gọi cái kho đò của Object đó ra và 
        // cuối cùng là dùng method Put(item) để thêm vật phẩm đó vào bên trong kho đồ của Object có inventory mà ta mong muốn 
       

        public Item Take(string id) // Đây là phương thức giúp ta bỏ 1 item nào đó ra khỏi kho đồ inventory mà ta mong muốn ( như kiểu đem nó ra ngoài ) nghĩa đen với Take luon 
        {
            Item founditem = Fetch(id);
            // Phương thức này sẽ tìm item trong danh sách _items theo item mà ta mong muốn (vị trí của id) ví dụ Fetch("bag") là tìm item
            // "bag" bên trong list _items 
            // Nếu có thì item đó sẽ được gán cho founditem
            if (founditem != null)  //Kiểm tra xem liệu giá trị của founditem có rỗng không (Tức là không tìm được)
            {
                _items.Remove(founditem); // Nếu không (Tức là có tìm được) thì loại bỏ nó đi 
            }
            return founditem;  // Trả lại giá trị founditem (Trong trường hợp này sẽ là tìm không ra, còn nếu tìm ra rồi thì đã bị xóa luôn rồi
            // mầ dù vậy thì lúc này biến này vẫn là một biến mang giá trị rỗng (null) vì tìm có ra đâu :))
        }

        public Item Fetch(string id)
        {
            return _items.FirstOrDefault(item => item.AreYou(id));

            // Ở đây _item là một list đang chứa các item bên trong nó 
            // Lệnh fetch ở đây sẽ duyệt qua từng cái value trong list _item 
            // nếu nó tìm thấy item nào thỏa mãn điều kiện mà ta đưa ra (hay đó chính parameter id) thì nó
            // Sẽ trả về cho ta giá trị đó (lệnh return)
            // FirstOrDefault ở đây đóng vai trò như 1 lệnh để lệnh Fetch duyệt qua từng item trong list _item
            // item ==> item.AreYou(id): Như ta đã phân tích lệnh .AreYou sẽ kiểm tra xem liệu biến ta đang gọi 
            // có trùng khớp với biến hay tên mà ta đã khai báo ở đầu hay không, nếu có nó sẽ trả về true 
            // Khi đó lệnh Fetch sẽ vẫn đang lướt qua từng item trong _item, khi đó khi được AreYou báo về là 
            // True tức là nó trùng với tên mà được khai báo trước đó trong test
            // Thì lúc này lệnh Fetch sẽ trả về (return) cho ta chính cái Item đó 
        }

        public string ItemList   // Đây là nơi chúng ta sẽ dùng để mà in cái List item của chúng ta từ trong cái Inventory
            // Method này được đặt ở đây là để cho chúng ta có thể gọi lệnh ItemList này với bất kì inventory của object nào 
            // Chứ không bị giới hạn chỉ trong của cái nào 
        {
            get
            {
                if (_items.Count == 0)  // Kiểm tra xem liệu inventory hay kho đồ có rỗng không bằng cách dùng lệnh Count để đếm các giá trị
                    // trong list _items
                {
                    return "nothing";  // Nếu rỗng thì trả về nothing là một string 
                }
                return string.Join("\n", _items.Select(item => "\t" + item.ShortDescription));
                // _items ở đây là list items của chúng ta
                // lệnh .Select sẽ duyệt qua từng item trong _items và biến đổi mỗi item đó thành dạng mà chúng ta cung cấp ngay sau đó 
                // Phần trong ngoặc của Select :
                //  item.ShortDescription: lấy thuộc tính ShortDescription của item đó với ShortDescription được miêu tả trong GameObject 
                // là lấy tên vật phẩm + First ID của vật phẩm đó được bỏ vào trong ngoặc đơn VD a shovel (shovel) với "a shovel" là tên vật phẩm
                // còn (shovel) là First ID của vật phẩm đó 
                // \t: thêm một kí tự Tab vào trước ShortDescription giúp ta thụt đầu dòng vào một tí 
                // Kết quả sau phần Select là nó sẽ trả về cho ta một tập hợp các chuỗi (string) với mỗi chuỗi có dạng là \ta shovel (shovel)
                //string.Join là phương thức để nối các chuỗi sau khi được Select lại với nhau với mỗi chuỗi cách nhau một dòng
                // \n là kí tự báo hiệu mỗi chuỗi (string) sẽ cách nhau 1 dòng 
                // Nói chung phương thức này giúp ta tạo các chuỗi (string) (_items.Select) có dạng \tname + First ID ("\t" + _items.ShortDescription) sau đó nối các chuỗi lại với nhau (string.Join) 
                // với mỗi chuỗi cách nhau 1 dòng (\n)

            }
        }
    }
}

        
            
        
    

