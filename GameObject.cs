using System;
using System.Reflection.PortableExecutable;
namespace Identifiable_Object
{
    public abstract class GameObject : IdentifiableObject
    // Đây là 1 lớp mà nó sẽ quy định tất cả những thuộc tính của Các item sẽ có khi chúng ta khởi tạo
    // Bất kì 1 lớp nào được kế thừa từ GameObject đều chứng tỏ rằng chúng cũng có cho mình những thuộc tính như Name, ShortDes hay FullDes và Idents
    // Đây là 1 abstract class nên nó sẽ quy định những thuộc tính cần có khi các lớp con kế thừa nó như Name. Ids, Description để các lớp con không cần
    // Phải khai báo lại nhiều lần nữa mà có thể dùng luôn 
    // Hay nói ngắn gọn nó là lớp quy định các thuộc tính cần có của các Object trong game
    {
        // Do các vật phẩm trong game đều descrioption (Mô tả) và Name(Tên) nên ta sẽ khởi tạo 1 attributes đó ở đây 
        private string _description;
        private string _name;
        public GameObject(string[] ids, string name, string desc) : base(ids)  // Do GameOBject thừa hưởng từ Identifiable_Object nên nó lấy constructor của Iden tifiable_object làm base cho Idents ở đây 
        {
            _name = name;
            _description = desc;
        }
        // 1 constructor để khởi tạo các vật phẩm. khi ta khởi tạo bất kì vật phẩm nào thông qua GameObject thì đều phải khai báo đủ ids, name và desc
        // DO Item, Player, LOcation đều thừa hưởng constructor này từ GameObject nên ta để ý khí ta tạo Item hay Location ta đều phải khai báo đủ cả 3 
        //  Fields đó là ids, name và desc 

        public string Name { get { return _name; } }
        // Đây là một biên Read-only thì khi mà gọi nó thì nó sẽ chỉ trả lại (return) lại giá trị của biến _name, hay đó cũng là cái tên của Item khi ta khởi tạo 
        // Vd new string[] {"shovel"}, "a shovel","A long shovel" thì khi ta gọi name với biến này nó sẽ trả về cho ta là "a shovel" đúng theo thứ tự của constructor
        public string ShortDescription => _name + " (" + this.FirstID + ")";   
        // KHi ta gọi cái này nó sẽ trả về cho 1 short description của 1 vật phẩm bao gồm có tên kèm identifier đầu tiên của item đó 
        // Do FirstID method sẽ trả về cho ta identifier đầu tiên trong list _identifer khi ta khởi tạo nên nó sẽ có dạng như a shovel (shovel)
        public virtual string FullDescription { get { return _description; } }
        // Đây cũng là một biến Read-only khi nó không thể được set giá trị mà chỉ được gọi (Read) giá trị và khi ta gọi nó ra,  nó sẽ trá về cho ta giá trị
        // của _description của item
        // Ví dụ như item1.FullDescription thì nó sẽ trả về cho ta là "A long shovel" chính là description của vật phẩm ta đã tạo


    }
}
