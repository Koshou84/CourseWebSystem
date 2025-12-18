using CourseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Interface
{
    public interface IStuCourseScheduleRepository
    {
        Task<bool> AddStuCourseScheduleAsync(Guid memberId, Guid courseScheduleId);
        Task<bool> IsExistStuCourseScheduleAsync(Guid memberId, Guid courseScheduleId);
        Task<IEnumerable<ShopOrderModel>> QueryStuCourseScheduleAsync(Guid memberId);

        Task<bool> DelStuCourseScheduleAsync(Guid stuScheduleId);
    }
}
