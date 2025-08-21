using System;

namespace Identifiable_Object
{
    public class Bag : Item, IHaveInventory // Lớp Bag thừa kế từ Item lẫn IHaveInventory chứng tỏ nó là 1 Item mà Item thì lại kế thừa GameObvject
        // Nên có thể nói Bag cũng là 1 GameObject nhưng nó là dạng 1 Item để ta có thể bỏ nó vào trong Object khác vì có trường hợp là bỏ bag vào trong inventory của người chơi nữa
        // Nên ta khong thể coi Bag là 1 GameObject trực tiếp được mà chỉ có thể coi nó là 1 Item nhưng có đầy đủ thuộc tính của 1 GameObject\
        // Lớp IHaveInventory cho thấy Bag cũng có 1 Object có inventory cho riêng mình nghĩa là có khả năng chứa đồ bên trong và định vị đồ bên trong đó 
    {
        private Inventory _inventory;
        // Tạo 1 biến private _inventory đứng dưới lớp Inventory để coi nó là kho đồ cho class Bag hiện giờ 
        // Dưới đây ta khởi tạo constructor như bth ở các lớp con của Parent Class
        // Ở đây Bag là Child của Lớp Item nên do trong Item ta chỉ có constructor từ lớp GameObject 
        // Nên là ta vẫn sẽ tạo lại constructor này
        // Sau đó khởi tạo biến _inventory = new Inventory(); để khi tạo 1 biến con của class Bag, mọt list rỗng sẽ được gán vào trong biến đó 
        public Bag(string[] idents, string name, string desc) : base(idents, name, desc)
        {
            _inventory = new Inventory();
        }

        public Inventory Inventory { get { return _inventory; } }

        // Do đây là một biến Read-only nên khi gọi nó ta sẽ chỉ có trả về giá trị (get) của _inventory 
        // mà thôi chứ không có lệnh set tức ta không thể gán giá trị cho _inventory được 
       

        public GameObject Locate(string id)
            // Gọi ra 1 constructor Locate để kiểm tra xem item ta đang muốn tìm có nằm bên trong cái inventory hiện tại hay không (là inventory của thg Bag)
        {
            if (this.AreYou(id)) // Dòng này kiểm tra xem liệu đối tượng đang muốn Locate có nằm trong định danh
                // mà ta đã đề ra trước đó hay là không
                // Ví dụ lúc ta tạo 1 đối tượng Bag tên là mybag
                // Bằng cách là Bag mybag = new Bag(new string[] {"bag","backpack"}, "brown bag", "A big brown bag");
                // Thì lúc này biến mybag có định danh (Tương ứng với idents là bag và backpack
                // Sau đó khi ta gọi mybag.Locate("bag") qua đó nhằm kiểm tra liệu mybag có định danh nào là bag hay không
                // do lúc này mybag khi được khai báo có 1 định danh là bag
                // nên kết qả lúc này được trả về thành true 
                // khi đó nó sẽ thực hiện lệnh return this; tức là trả toàn giá trị mybag.Locate về chính đối tượng mybag
                // Còn nếu sai nó sẽ trả về 

                // Hay nói cách khác là kiểm tra xem đối tượng hiện tại ta đang tìm có phải là chính chúng ta hay là không
            {
                return this; // Nếu có thì trả về là chính chúng ta hiện tại là cái Bag
            }
            return _inventory.Fetch(id);
            //Còn ở đây nếu không trùng thì nó sẽ tiếp tục thực hiện lệnh Fetch đối với _inventory để lùng tìm xem trong 
            // inventory có item nào trùng với cái mà ta mong muốn tìm kiếm hay không (hay đó chính là parameter id)
            // Inventory ở đây chính lầ inventory của thg BAg chứ không phải inventory của người chơi, nghĩa là hiện giờ ta chỉ đang tìm bên trong cái bag thôi 
        }
        public override string FullDescription   // Trong GameObject do ta đang set nó là virtual ở method 
            // Full Description nên ta nên dùng override trong code để nó có thể ghi đè lên 
            // Giữ được tính abtract của class GameObject
        {   // Do đây là một biến Readonly nên chỉ có lệnh get được thực hiện tức nó chỉ trả về một giá trị nào đó khi 
            // được gọi chứ không gán giá trị được 
            // khi được gọi nó sẽ trả về đống ở bên dưới chỗ return

            // Và đồng thời ta ghi đè là để ta có thể thay đổi được cách chúng ta muốn in cái FullDescription của cái bag 
            // chứ không phải chỉ tuân theo cách trả về trong GameObject đó là trả về description khi chúng ta khai báo 
            get
            {
                return $"So in your {Name}, there are {_inventory.ItemList}";
                // Dùng {Name} là để có thể tùy biến được tên của túi chứ không bị gò bó vào 1 tên nhất định
                // Trong class GameObject ta đã tạo 1 biến Name dạng Read-only nên ta có thể tùy ý gáng tên cho cái túi
                // Do đó ở đây khi ta gọi Name nó sẽ trả về cho ta là tên của cái túi 
                // VD khai báo là new string[] {"bag"},"A bag","A short bag" thì nó sẽ trả về "A bag"
                // _inventory.ItemList: In ra tất cả các item hiện đang có bên trong inventory hiện giờ hay đó chính là inventory của cái Bag chứ khong phải là của người chơi 
                // Do khi  ta gọi look at bag nó sẽ chỉ trả về cho ta là Gun chứ không có triden hay bow do triden và bow nằm trong inveotory của Player (là một container khác) chứ không phải trong inventory của bag
            }
        }
    }
}
