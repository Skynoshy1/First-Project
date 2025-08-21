using System;
using System.Collections.Generic;
using System.Linq;

namespace Identifiable_Object
{
    public class Path : GameObject// Kế thừa từ IdentifyObject để nó có thể có thể được xác định thông qua các định danh như  kiểu South North West East 
    {
        private Location _destination;   // Tạo 1 điểm đến Destination đứng dưới lớp Location, qua đó ta có thể coi destination cũng như là địa đanh 
        // Location nơi đến của người 

        public Path(string[] idents, string name, string desc, Location destination) : base(idents, name, desc)  // Tạo 1 constructor Path với tham số nhập vào là định danh cần đến kèm theo destination
        {
            _destination = destination;   // Khởi tạo biến destination 
        }

        public Location Destination { get { return _destination; } }  // Tạo 1 giá trị placeholder  (ReadOnly) cho Destination để dễ dàng lấy giá trị hơn 

        public override string FullDescription
        {
            get
            {
                return $"You are looking at the path: {base.FullDescription}. It í currently leading to {Destination.Name}.";
            }
        }
    }
}
