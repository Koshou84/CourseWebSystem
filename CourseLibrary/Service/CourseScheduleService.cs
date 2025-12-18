using CourseLibrary.Interface;
using CourseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Service
{
    public class CourseScheduleService : ICourseScheduleService
    {

        private readonly ICourseScheduleRepository _courseScheduleRepository;
        public CourseScheduleService(ICourseScheduleRepository courseScheduleRepository)
        {
            _courseScheduleRepository = courseScheduleRepository;
        }

        public async Task<IEnumerable<CourseScheduleModel>> QueryAsync()
        {
            return await _courseScheduleRepository.QueryAsync();
        }
    }
}
