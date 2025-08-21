using System;

namespace Identifiable_Object
{
    public interface IHaveInventory  // Đây là 1 class có công dụng là định nghĩa rằng 1 GameObject hay 1 object nào đó trong game có khả năng chứa đồ 
        // Hay có 1 inventory cho riêng nó và có khả năng chứa đô bên trong và định vị các item bên trong inventory đó 
        // VD ta để ý có 3 class thừa kế từ class này đó là Player, Bag và Location và đồng thời cả 3 thg đều có khả năng có 1 inventory của riêng nó và chừa đồ bên  trong và định vị các item bên trong đó
        // PLayer thì có inventory, Bag thì là inventory để chứa nhiều vật phẩm còn Location là các vật phẩm bên trong location đó (VD đền thờ có bình cổ bên trong)
    {
        GameObject Locate(string id);
        // Đây là 1 phương thức giúp ta tìm kiếm 1 item nào đó bên trong inventory hay container 
        // Mục đích của nó là hỏi 1 Object có inventory rằng bạn có món đồ này trong inventory của bạn hay khong
        // VD player.Inventory.Locate("shovel") thì nó sẽ tìm trong inventory (kho đồ) của người chơi 1 item dó Idents là "shovel" hay không, nếu có thì trả về cho ta vật phẩm đó 
        string Name { get; } 
        // Đây là biến read-only để nó có thể giúp ta trả về tên của object của inventory trong game
        // Hay dễ hiểu hơn nó sẽ được dùng để khi ta in thông báo "I cannot find the {item.Name} in the {container.Name} thì container.Name ở đây chính là công dụng của biến này
        // đó là trả về cho tên của Container (VD khi khai báo là {"bag"},"A gucci bag","An expensive bag" thì nó sẽ trả về cho ta "A gucci bag"

    }
}
