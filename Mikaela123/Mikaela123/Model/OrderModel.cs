using System;
using System.Collections.Generic;
using System.Text;

namespace Mikaela123.Model
{
    public class OrderModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Food { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}