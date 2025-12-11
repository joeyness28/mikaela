using System.Collections.Generic;
using Mikaela123.Model;

namespace Mikaela123.Interface
{
    public interface IOrderRepository
    {
        void AddOrder(OrderModel order);
        void UpdateOrder(OrderModel order);
        void DeleteOrder(int id);
        List<OrderModel> GetAllOrders();
    }
}
