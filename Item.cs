    using System;
    namespace Identifiable_Object
    {
        public class Item : GameObject  // Đây là class giúp ta tạo ra các Itew
        // Do Class Item chỉ có 1 công dụng duy nhất là giúp ta khởi tạo 1 Item và mỗi item cần có cacs thuộc tính cơ bản của 1 GameOBject nên class 
        // Này sẽ thừa kế từ class GameoBject để mỗi item đều Ident,Name và Description
        {
        public Item(string[] idents, string name, string desc) : base(idents, name, desc) // 1 constructor để tạo 1 item lấy base là các tham số từ constructor của GameObject
            // Vậy là chứng tỏ mỗi item khi được tạo đều sẽ có định danh (idents) dang list, name và description
            {
            }
        }
    }
