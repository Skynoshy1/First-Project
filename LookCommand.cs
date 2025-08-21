using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace Identifiable_Object
{
    public class LookCommand : Command  // Đây là class LookCommand sẽ thừa kế từ class Command cho ta biết rằng đây lầ 1 loại lệnh mà người chơi có thể thực hiện được
        // Lớp LookCOmmand này cần phải triển khai các method cũng như sử dụng Ids từ lớp COmmand để thực hiện câu lệnh  
    {
        public LookCommand() : base(new string[] { "look" })
            // Đây ta tạo 1 constructor với list của chúng ta gồm 3 thành phần chính, đầu  tiên là từ "look" cho ta biết đây là một lớp giúp thực hiện lênh tìm 1 cái gì đó
            // "Something": đây là thứ mình chúng  ta muốn tìm (VD: shovel, triden,..)
            // "container": đây là nơi mà ta muốn tìm, ví dụ như inventory của Bag, của player hay của location
        {

        }

        // Ở đây ta sẽ ghi đè lên method Execute deere bắt đầu triển khai công việc phân tích câu lệnh của người dùng 
        public override string Execute(Player p, string[] text)
        {
            if (text[0].ToLower() != "look") // Tiếp tục kiểm tra xem nếu chữ đầu tiên trong câu lệnh không phải là chữ look mà là 1 chữ khác
                                             // Vì câu lệnh ta đã khai báo là phải bắt đầu bằng từ look để nhận diện rằng đây là 1 câu lênh dùng để tìm 
                                             // Vì thế chữ bắt đầu của ta luôn phải là chữ "look"
            {
                return "Error in look input";  // Trả về là lỗi câu lệnh 
            }


            if (text.Length == 1)
            {
                if (p.Location == null)
                {
                    return "You are not in any location to look around.";
                }
                return p.Location.FullDescription; // Trả về mô tả đầy đủ của địa điểm hiện tại
            }


            if (text.Length != 3 && text.Length != 5) // Đầu tiên nhận diện liệu list / array của người dùng có số lượng thành phần khác hay khác 5
                // Vì câu lệnh của chúng ta bắt buộc 1 là phải đủ 3 chữ hoặc là phải đủ 5 chữ chứ nếu chỉ có 1,2,4 thì sẽ là 1 câu lênh không hợp lệ 
            {
                return "I don't know how to look like that"; // Trả về rằng tôi không nhận diện được câu lệnh trên
            }

            


           
            if (text[1].ToLower() != "at")  // nếu chữ thứ 2 không phải là at để nhận diện  thứ  mà ta đang muốn tìm 
            {
                return "What do you want to look at";  // Thì trả về là không bik đang muốn nhìn cái gì 
            }

            string thingId = "";    // Tạo 1 biến để chứa ID  (Hay còn gọi là identifier) của vật phẩm mà ta đang muốn tìm 

            IHaveInventory container = null;  // Tạo 1 biến để chứa Object có thể chứa Item mà người dùng đang muốn tìm (VD như BAg, player,Location) vì đây là 3 object duy nhất có inventory cho đến hiện tại

            if (text.Length == 3)  // kiểm tra xem nếu độ dài câu lệnh của người dùng là đủ 3 chữ
            {
                container = p;    // Sau đó gán Object để mà câu lệnh có thể tìm bên trong chính là người chơi của chúng ta 
                // Ví dụ như chúng ta đã store cái shovel vào trong inventory của người chơi qua câu player.Inventory.Put("Shovel") thì lúc này 
                // khi người dùng chỉ nhập là look at shovel thì câu lệnh đang có đủ 3 chữ nghĩa là hệ thống sẽ tự động nhận biết nơi cần tìm đó chính là 
                // trong inventory của người chơi (player) chứ không phải trong bag
                // Còn nếu ta muốn tìm trong bag thì phải ghi đủ 5 chữ là look at sth in bag

                thingId = text[2]; // Đồng thời gán giá trị id của vật phẩm người dùng muốn tìm là giá trị thứ 3 trong câu lệnh
                // Vì khi ta nhập nó sẽ là look at shovel thì cái số 3 chính là shovel đó cũng là id của vật phẩm mà người dùng đang muốn tìm
                // Nên ta sẽ gán nó chính là thingId của chúng ta cần tìm luôn 
            }

            else // Còn trường hợp nếu như câu lệnh của chúng ta không phải 3 chữ mà là lớn hơn 3 như 4 hay 5 
            {
                if (text[3].ToLower() != "in")  // Kiểm tra xem liệu chữ thứ 4 trong câu lênh có phải là chữ in hay không 
                    // VD look at shovel at bag thì lúc này chữ thứ 4 trong câu lệnh không phải là chữ in mà chữ at nên nó không hợp lệ 
                {
                    return "Where do you want to look in?";  // Trả về tui không bik cậu muốn tìm trong đâu 
                }

                // Còn nếu không có trường hợp trên tức là câu lệnh đã đủ 5 chữ và chữ số 4 là chữ in
                thingId = text[2];  // Vẫn như cú gán ID vật phẩm đang muốn tìm là giá trị ở vị trí số 3 
                string containerId = text[4]; // Sau đó gán Object nơi mà ta muốn tìm vật phẩm (nhưu Bag, player, Location) hay cũng là container chính là giá trị ở vị trí số 5 

                container = FetchContainer(p, containerId);
                // Sau đó thực hiện method Fetch Container để tìm container mà người chơi đang muốn tìm bên trong có đang thực sự tồn tại hay không và gán giá trị đó cho container 
                if (container == null)  // nếu container không tồn tại hay có thể nói là null 
                {
                    return $"I cannot find the {containerId}.";  // Thì trả về là tui không tìm thấy cái container mà bạn đang nhắc đến 
                }
            }

            return LookAtIn(thingId, container);  // Sau khi đã có được đầy đủ thingID và container thì sử dụng method LookAtIN để tìm Item mà người dùng mong muốn bên trong container của nó 
        }
        
        private IHaveInventory FetchContainer(Player p, string containerId)
            // Đây là một method giúp ta tìm xem liệu container mà người chơi đang muốn tìm có đang tồn tại hay không bằng cách tìm và trả về là giá trị thuộc lớp IhaveINventory tức là 1 object có inventory của chính nó để người chơi có thể tìm item bên trong đó 
        {
            if (p.AreYou(containerId))  // Kiểm tra xem liệu container mà người dùng đang muốn tìm có phải là trong chính người chơi luôn hay không 
            {
                return p;  // nếu có thì trả về là chính người chơi luôn, và sau đó người chơi tức Player sẽ được gán cho container để lệnh LookAtIn có thể tìm trong Player
            }
            return p.Inventory.Fetch(containerId) as IHaveInventory;
            // Còn nếu không phải là người chơi (player) thì thử tìm kiếm trong kho đồ của người có đang chứa cái container mà đang muốn tìm khong
            // Ví dụ Bag nằm trong inventory của người chơi (Player) sau khi ta Put nó vào trong đó thì câu lệnh này sẽ lôi thg BAg đó ra ngoài 
            // Và ép kết quả vừa tìm được sang dạng IHavenInventory, nhưng do Bag đã thừa kế từ IHavenInventory nên sẽ không cần làm vậy nx
            // Nhưng nếu đó là 1 kết quả khác thì nó sẽ được gán thuộc lớp IHaveinventory tức là object có inventory để chứa và định vị được đồ bên trong đó 
        }
        private string LookAtIn(string thingId, IHaveInventory container)// Có 2 tham số, với thingID chỉ là string vì nó là thứ mà người chơi muốn tìm thôi
            // Còn cái kia là IHaveINventory container là để nhận diện rằng container phải là 1 Object có inventory của riêng nó để chứa đồ và định vị đồ 
            // Ở đây chỉ có 3 Object có inventory riêng là Player, bag và Location
           
            // Đây là method dùng để tìm vật phẩm mà người chơi mong muốn bên trong container mà họ yêu cầu 
        {
            // Đầu tiên tạo 1 biến thuộc lớp GameObject (chứng tỏ nó là 1 object trong game có đủ name, ident, và description) để chứa giá trị sau khi tìm vật phẩm
            // mà người chơi cần thông qua lênh Locate(thingID) với thingid là thứ người chơi muốn tìm bên trong inventory của container
            // VD đó là inventory của thg bag hay inventory của người chơi 
            // Do Lệnh Locate sẽ trả về cho ta là 1 Item mà 1 item thì lại có đủ các thuộc tính như name, ident hay description
            // nên ta cần phải có 1 biến có khả năng chứa đủ các thuộc tính đó, nên biến ta tạo cần là thuộc lớp gameObject để được công nhận như là 1 object và có đầy đủ các thuộc tính trên 
            GameObject thing = container.Locate(thingId);

            if (thing == null)  // nếu thing rỗng tức là không tìm được vật phẩm (Lệnh locate không trả về Item của người mong muốn )
            {
                return $"I cannot find the {thingId} in the {container.Name}";  // In ra caua lệnh là tôi không thể tìm thấy vật phẩm mà bạn muốn trong {container.NAme} tức là tên của container mà người chơi đang tìm trong đó 
                // VD I cannot find the shovel in the bag
            }
            return thing.FullDescription;  // Còn không  thì trả về cho ta FullDescription của Item mà lệnh Locate trả về 
        }

    }
}
    