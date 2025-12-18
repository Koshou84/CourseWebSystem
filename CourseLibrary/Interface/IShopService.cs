using CourseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Interface
{
    public interface IShopService
    {
        Task<bool> AddShopOrderAsync(Guid memberId, Guid courseScheduleId);
        Task<IEnumerable<ShopOrderModel>> GetShopOrderListAsync(Guid memberId);
        Task<bool> DelShopOrderAsync(Guid stuScheduleId);
    }
}
