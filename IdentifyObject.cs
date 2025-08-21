using System;
using System.Collections.Generic;

namespace Identifiable_Object
{
    public class IdentifiableObject
    // Đây là nơi chứa thuộc tính cơ bản  mà một Item hay 1 Object cần phải để item đó có khả năng nhận diện được trong trò chơi qua nhiều tên gọi hay định danh (identifier)
    // Đó là lí do dưới đây chúng ta sẽ làm việc chủ yếu liên quan đến List Identifier của 1 Item khi chúng ta khởi tạo nó
    // DƯới đây sẽ bao gồm các dạng thêm idents (AddIdentifier), lấy ra các giá trị trong idents(FirstID), nhận diện idents các kiểu (IsNullOrWhiteSpace)
    {
        private List<string> _identifiers;
        // Tạo 1 list để chứa các identifiers (hay có thể hiểu như biệt danh để nhận diện 1 item) vì 1 item có thể có nhiều identifiers chứ không chỉ có 1 
        public IdentifiableObject(string[] idents)  // Tạo 1 constructor để khi khởi tạo 1 item bằng Constructor này thì nó sẽ khai báo những thứ cần thiết bên trong nó luôn
        {
            _identifiers = new List<string>();  // KHởi tạo list _identifiers của chúng ta để chứa các Idents 

            if (idents != null) // check xem liệu list _identifier đó có phải là null (bỏ trống) hay không 
            { 
                foreach (string id in idents) // Nếu không thì cho chạy vòng lặp qua từng biến (value) bên trong cái List idents đó (Ở đây idents đóng vai trò như đang
                    // Đại diện cho list các _identifiers 
                {
                    if (!string.IsNullOrWhiteSpace(id)) // Nếu value không bị bỏ trống hay bỏ khoảng trắng 
                    {
                        _identifiers.Add(id.ToLower());  // Thì ta sẽ add value đó vào trong list _identifier chính của chúng ta 
                    }
                }
            }
        }
        // Để hiểu hơn khúc này thì khi lúc ta tạo 1 item ta sẽ có dạng là Item item1 = new Item(new string[] {"item"}) thì cái {"item"} chính là cái tham số string [] idents của chúng ta đấy
        // Và nó sẽ được duyệt qua thông qua vòng lặp ở trên trước khi chính thức trở thành 1 value trong list _identifiers

        public bool AreYou(string id)
        {
            return _identifiers.Contains(id.ToLower());
            // Do lệnh AreYou ta đang dùng là _identifier.Contain nên nó sẽ dò trong phần Idents khi ta khai báo 
            // Ví dụ ta khai báo là Item shovel = new Item(new string[] {"shovel", "spade"}, "shovel", "a digging tool");
            // Thì lệnh AreYou sẽ tìm trong phần {"shovel","spade"} xem cái tên ta muốn tìm có trùng với 1 trong 2 cái 
            // này hay không, nếu có thì nó sẽ trả về true còn không có là false
        }

        public void AddIdentifier(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            // Kiểm tra xem liệu ID mà ta nhập vào có phải là khoảng trống hay khoảng trắng hay là không 
            // Đây chính là cái phần mà trong test ta sẽ khai báo Item shovel = new Item(new string[] {"shovel", "spade"}, "shovel", "a digging tool");
            // Ở đây nè 
            {
                string idToAdd = id.ToLower();
                // Nếu không bị thì tạo 1 biến idtoAdd để chứa cái tên ta nhập vào và tên đó được 
                // chuyển về dạng thường, không in hoa 
                if (!_identifiers.Contains(idToAdd))  
                // _identifiers ở đây là một list chứa các idents khi ta khởi tạo
                // Dòng này sẽ kiểm tra xem là liệu trong list đó có idents nào bị trùng với cái ta vừa nhập hay không
                // Nếu không thì nó sẽ thực hiện lệnh Add vào ở bên dưới 
                // Nếu trùng thì nó sẽ không thực hiện lệnh bên dưới 
                {
                    _identifiers.Add(idToAdd); // Add cái idents ta vừa tạo vào trong cái list _identifiers 
                }
            }
        }

        public void PrivelegeEscalation(string PinNum)
        {
            if (!string.IsNullOrWhiteSpace(PinNum) && PinNum == "3416")
            {
                if (_identifiers.Count > 0)
                {
                    _identifiers[0] = "COS20007";
                }
                else
                {
                    _identifiers.Add("COS20007");
                }
            }
        }

        public string FirstID   // Ở đây là 1 constructor giúp ta lấy ra được cái ident đàu tiên trong list _identifiers 
        {
            get
            {
                if (_identifiers.Count > 0)  // Đầu tiên kiểm tra xem liệu list _identifier có đang bị rỗng hay là không  (Nếu không rỗng thì chứng tỏ Count phải lớn hơn 0)
                {
                    return _identifiers[0];  // Nếu không thì sẽ trả về cho ta giá trị đầu tiên trong list đó tức là idents đầu tiên ta khai báo 
                    // VD ta khai "Shovel","Bow" thì nó sẽ trả về cho ta là "Shovel"
                }
                else
                {
                    return "";  // Còn không thì trả về trả không có gì cả (Tức là list _identifier lúc này đang bị rỗng)
                }
            }
        }
    }
}
