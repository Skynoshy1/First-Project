using System;

namespace Identifiable_Object
{
    public abstract class Command : IdentifiableObject
    {
        // Đây là một class sẽ định nghĩa cấu trúc câu lệnh của người chơi mong muốn, vì đây là một abstract class nên nó sẽ định nghĩa những gì cần thiết cho lớp con của nó là Lookcommand cần phải triển khai
        public string[] Ids { get; set; }
        // Đây ta sẽ tạo 1 list để nhận diện câu lệnh của người chơi 
        //VD class Lookcommand có Ids là Look thì khi ngưởi chơi nhập vào là look thì người hệ thống sẽ nhận biết đó là câu thuộc class Lookcommand
        // Tức là 1 câu lệnh dùng để tìm thứ gì đó 
        // Ngoài ra ta có thể thêm nhiều loại command khác như removecommand hay Addcommand kiểu vậy 

        public Command(string[] ids) : base(ids)
        {
           
        }
        // COnstructor này sẽ nhân diện cái Ids mà người chơi mong muốn (VD như Look) và gán giá trị đó cho Ids chính của câu lệnh 
        // VD người chơi muốn tạo 1 command cho việc Look (tìm một cái gì đó) thì sẽ tạo bằng  chữ Look

        public abstract string Execute(Player p, string[] text);
        // Đây là method mà Lớp Lookcommand sẽ cần phải triển khai để phân tích câu lênh của người dùng thành từng phần nhỏ 
        // Bao gồm có 2 para là player và câu lệnh của người dùng để triển khai nó ra 
    }
}
