using CourseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Interface
{
    public interface ICourseScheduleRepository
    {
        Task<IEnumerable<CourseScheduleModel>> QueryAsync();
    }
}
