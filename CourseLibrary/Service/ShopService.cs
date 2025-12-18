using CourseLibrary.Interface;
using CourseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Service
{
    public class ShopService : IShopService
    {
        private readonly IStuCourseScheduleRepository _stuCourseScheduleRepository;
        public ShopService(IStuCourseScheduleRepository stuCourseScheduleRepository)
        {
            _stuCourseScheduleRepository = stuCourseScheduleRepository;
        }
        public async Task<bool> AddShopOrderAsync(Guid memberId, Guid courseScheduleId)
        {
            //判斷是否已經購買過
            var result = await _stuCourseScheduleRepository.IsExistStuCourseScheduleAsync(memberId, courseScheduleId);
            if (result)
            {
                return false;
            }

            return await _stuCourseScheduleRepository.AddStuCourseScheduleAsync(memberId, courseScheduleId);
        }

        public async Task<bool> DelShopOrderAsync(Guid stuScheduleId)
        {
            return await _stuCourseScheduleRepository.DelStuCourseScheduleAsync(stuScheduleId);
        }

        public async Task<IEnumerable<ShopOrderModel>> GetShopOrderListAsync(Guid memberId)
        {
            return await _stuCourseScheduleRepository.QueryStuCourseScheduleAsync(memberId);
        }
    }
}
