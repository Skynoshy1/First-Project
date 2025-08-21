using System;
using System.Linq;
namespace Identifiable_Object
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Dòng lệnh yêu cầu người dùng hãy nhập tên cho người chơi trong game mà họ mong muốn
            Console.Write("How do you want to name your character: ");  // Ở đây ta cũng dùng console.Write để tránh từ người chơi nhập vào bị xuống dòng 
            // Đọc dòng chữ mà người chơi vừa nhập và lưu nó vào trong biến name có type là string 
            string name = Console.ReadLine();

            // YÊu cầu người chơi nhập student ID 
            Console.Write("Please enter your Student ID: ");
            // DO đề yêu cầu là lấy student ID của người chơi làm description cho người chơi nên ta sẽ lưu giá trị ID đó 
            // Vào một biến tên là description tượng trưng cho description về ngươi chơi 
            string description = Console.ReadLine();

            // Tạo 1 người chơi mới sử dụng Constructor từ class Player vơi thứ tự lần lượt là name xong tới FullDescription
            // Ta thay thế vị trí Name bẳng biến name ta mới đọc từ người chơi, FullDescription là đoạn mô tả kèm biến ta vừa đọc
            // từ người chơi nhập vào 
            Player player = new Player(name, $"The mighty hero who is well-known with the ID {description}");



            // Tạo 2 item mới là triden vs bow
            // theo thứ tự theo constructor trong class Item là ident (hay còn gọi là identifier) xong tới name 
            //  rồi tới description
            Item triden = new Item(new string[] { "triden" }, "a triden", "a powerful triden from Aquaman");
            Item bow = new Item(new string[] { "bow" }, "a bow", "a legendary bow from the indigenous people");


            // Đặt triden và bow (thương và cung) vào trong inventory của người 
            // do ta dùng lệnh player.Inventory.Put nên item sẽ nhảy vào trong inventory chứ không phải là vào bag
            // nếu là bag thì ta phải dùng Bag.Inventory.Put()
            player.Inventory.Put(triden);
            player.Inventory.Put(bow);
            // In ra dòng chữ thông báo về item người chơi vừa nhặt đc vào kho đồ (inventory)
            // sử dụng dòng lệnh {triden.Name} để tăng độ linh hoạt mà ta mong muốn chứ ta sẽ không muốn nó cố định
            // Kiểu nó phải là gì đó mà khi ta dùng triden.Name như vậy thì nếu ta muốn nó đổi tên thì chỉ cần
            // Đổi ở lúc ta khai báo ra nó ở trên kia là dòng " a triden "
            Console.WriteLine($"You have pick up {triden.Name} and {bow.Name}");

            // Tạo 1 cái túi (bag) bằng constructor trong Bag với thú tự lần lượt là idents, tới name rồi tới description
            Bag Outerbag = new Bag(new string[] { "bag2" }, "Outerbag", "An outerbag");
            
            Bag bag = new Bag(new string[] { "bag" }, "a bag", "a large bag");
            Outerbag.Inventory.Put(bag);
            // Dùng lệnh Inventory.Put(bag) để cái túi đó vào trong inventory (kho đồ) của người chơi
            
            player.Inventory.Put(Outerbag);
            


            Console.WriteLine($"{bag.Name} was added to your inventory");
            
            // Taọ thêm 1 item nữa để có thể thêm item này vào trong bag, bag thì lại đang nằm trong inventory của người chơi 
            Item gun = new Item(new string[] { "gun" }, "a gun", "a powerful weapon that can eliminate most of the thing");
            // Bỏ item ta mới tao là gun vào trong bag đang nằm trong inventory (kho đồ) của người chơi
            bag.Inventory.Put(gun);

            Console.WriteLine($"{gun.Name} was added to your bag in your inventory");
            // In ra dòng lệnh chào đón người chơi, với tên là player.Name vì ta muốn lấy name từ người chơi chứ không phải từ biến name
            // mà ta đọc từ người dùng nhập nên ta phải gọi là player.Name 
            // Tương tự như description cũng vậy ta muốn lấy description từ người chơi chứ không phải người dùng nhập vào
            // Nên ta phải viết là player.FullDescription
            




            Location forest = new Location(new string[] { "forest", "woods" }, "a Dark Forest", "A dense, ancient forest with tall, whispering trees.");
            Location cave = new Location(new string[] { "cave", "cavern" }, "a Whispering Cave", "A dark, echoing cavern with strange rock formations.");
            Location mountain = new Location(new string[] { "mountain", "peak" }, "a Windy Mountain Peak", "The summit of a towering mountain, windswept and barren.");
            Location river = new Location(new string[] { "river", "stream" }, "a Flowing River", "A wide river, its waters rushing towards the sea.");
            Location village = new Location(new string[] { "village", "hamlet" }, "a Peaceful Village", "A small, quiet village nestled in the valley.");
            Location swamp = new Location(new string[] { "swamp", "marsh" }, "a Murky Swamp", "A desolate swamp, filled with stagnant water and strange sounds.");
            Location ruins = new Location(new string[] { "ruins", "ancient" }, "Ancient Ruins", "The crumbling remains of an ancient civilization.");
            Location desert = new Location(new string[] { "desert", "sands" }, "a Scorching Desert", "Vast, endless dunes under a relentless sun.");
            Location oasis = new Location(new string[] { "oasis", "spring" }, "a Lush Oasis", "A small, verdant oasis in the heart of the desert.");



            forest.AddPath(new Path(new string[] { "north", "n" }, "north path", "A path leading north.", mountain));
            forest.AddPath(new Path(new string[] { "south", "s" }, "south path", "A path leading south.", river));
            forest.AddPath(new Path(new string[] { "east", "e" }, "east path", "A path leading east.", village));
            forest.AddPath(new Path(new string[] { "west", "w" }, "west path", "A path leading west.", cave));
            forest.AddPath(new Path(new string[] { "northeast", "ne" }, "northeast path", "A path leading northeast.", ruins));
            forest.AddPath(new Path(new string[] { "northwest", "nw" }, "northwest path", "A path leading northwest.", swamp));
            forest.AddPath(new Path(new string[] { "southeast", "se" }, "southeast path", "A path leading southeast.", desert));
            forest.AddPath(new Path(new string[] { "southwest", "sw" }, "southwest path", "A path leading southwest.", oasis));


            mountain.AddPath(new Path(new string[] { "south", "s" }, "south path", "A path leading south.", forest));
            river.AddPath(new Path(new string[] { "north", "n" }, "north path", "A path leading north.", forest));
            village.AddPath(new Path(new string[] { "west", "w" }, "west path", "A path leading west.", forest));
            cave.AddPath(new Path(new string[] { "east", "e" }, "east path", "A path leading east.", forest));
            ruins.AddPath(new Path(new string[] { "southwest", "sw" }, "southwest path", "A path leading southwest.", forest));
            swamp.AddPath(new Path(new string[] { "southeast", "se" }, "southeast path", "A path leading southeast.", forest));
            desert.AddPath(new Path(new string[] { "northwest", "nw" }, "northwest path", "A path leading northwest.", forest));
            oasis.AddPath(new Path(new string[] { "northeast", "ne" }, "northeast path", "A path leading northeast.", forest));


            player.Location = cave;
            Console.WriteLine($"You are currently standing in {player.Location.Name} ");

            Item vase = new Item(new string[] { "vase" }, "a vase", "an old vase from a long time ago, maybe we should not touch it");

            cave.Inventory.Put(vase);

            Console.WriteLine($"You can see the {vase.Name} on an sold shelter in the {player.Location.Name}");


            Console.WriteLine($"Welcome to the game, {player.Name}: You are {player.FullDescription}");


            CommandProcessor commandprocessor = new CommandProcessor();



            
            while (true)
            {
                // Dùng lệnh Console.Write để tránh dòng lệnh người chơi nhập bị xuống dòng 
                // Khi dùng console.WriteLine nó sẽ bị xuống dòng và nhìn sẽ không còn đẹp nữa
                Console.Write("Please let us know what you want to do: ");
                string command = Console.ReadLine();  // Tạo 1 biến để có thứa nội dung người dùng nhập vào 
                // đó chính là dòng command look at cái gì đó mà chúng ta đang muốn test thử 
                // nhiệm vụ tiếp theo là phải chuyển cái chuỗi liên tục mà người dùng nhập vào đó thành dạng 
                //{"look", "at","shovel"} mà ta đã khởi tạo bên file lookcommaand chứ không nó sẽ không thể xử lý được

               if (command != null && command.ToLower() == "quit")
               {
                    Console.WriteLine($"Goodbye {player.Name}, hope to see you again soon");
                    break;
               }
               if (string.IsNullOrWhiteSpace(command))
                {
                    Console.WriteLine("Your command is not quite right, can you please enter it again");
                    continue;
                }




                // Dòng lệnh này sẽ hơi rắc rối một chút khi nó giúp ta xử lý vấn đề ta đề ra khi nãy là chuyển từ một dòng command
                // liền nhau thành từng đoạn string trong 1 array để lookcommand class có thể xử lý được
                // Đầu tiên tạo 1 biến rỗng là commandintoarrray để chứa dòng lệnh command được chuyển đổi vào trong đó
                // dòng lookcommand.Split('') sẽ duyệt qua dòng lệnh người chơi vừa nhập
                // sau đó tách các thành phần thông qua khoảng cách (1 lần space) giữa các chữ và mỗi chứ lại được tách nhau bằng dấu phẩy và được bọc lại bằng dấu ""
                // Tức lúc này nó sẽ thành dạng từ Look at shovel thành "Look", "at", "shovel
                // Nhưng lúc này các chữ người chơi nhập vẫn bị in hoa chữ đầu ở vài chữ
                // nhưng trong class lookcommand nó chỉ có thể nhận diện command là ở dạng in thường 
                // nên lúc này ta lại dùng thêm 1 dòng lệnh Select để nó có thể duyệt qua cái dòng command vừa tách xong
                // dùng biến p  như 1 placeholder để nó duyệt qua 
                // p => p.Tolower(): đối với mỗi từ nó duyệt qua nó sẽ biến đổi chữ đó thành chữ in thường
                // ví dụ như chữ "Look" vừa nãy nó sẽ biến thành "look"
                // .ToArray: dòng này sẽ làm nhiệm vụ cuối cùng là biến dòng command đó thành 1 array đề class Lookcommand có thể duyệt qua được
                // Ví dụ như đang từ "look","at","shovel" là dạng string nó sẽ biến thành {"look","at","shovel"}
                string[] commandintoarray = command.Split(" ").Select(p => p.ToLower()).ToArray();


                // Kiểm tra xem liệu từ đầu tiên trong command của người chơi có phải là look hay không
                
                // Tìm và thực thi lệnh phù hợp
                if (commandintoarray.Length == 0)
                {
                    Console.WriteLine("Please enter the command again");
                }

                string result = commandprocessor.Execute(player, commandintoarray);
                Console.WriteLine(result);
            } 
            


            }



        }
    }
