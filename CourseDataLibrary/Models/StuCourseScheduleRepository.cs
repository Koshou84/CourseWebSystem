using CourseDataLibrary.EntityModels;
using CourseLibrary.Interface;
using CourseLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseDataLibrary.Models
{
    public class StuCourseScheduleRepository : IStuCourseScheduleRepository
    {
        private readonly KhNetCourseContext _dbContext;
        public StuCourseScheduleRepository(KhNetCourseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AddStuCourseScheduleAsync(Guid memberId, Guid courseScheduleId)
        {
            await _dbContext.Stucourseschedules.AddAsync(new Stucourseschedule
            {
                Id = Guid.NewGuid(),
                Studentid = memberId,
                Cscheduleid = courseScheduleId
            });

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DelStuCourseScheduleAsync(Guid stuScheduleId)
        {
            var entity = await _dbContext.Stucourseschedules.FirstOrDefaultAsync(x => x.Id == stuScheduleId);
            if (entity == null)
            {
                return false;
            }

            _dbContext.Stucourseschedules.Remove(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsExistStuCourseScheduleAsync(Guid memberId, Guid courseScheduleId)
        {
            return await _dbContext.Stucourseschedules.AnyAsync(x => x.Studentid == memberId && x.Cscheduleid == courseScheduleId);
        }

        public async Task<IEnumerable<ShopOrderModel>> QueryStuCourseScheduleAsync(Guid memberId)
        {
            var query = from stusc in _dbContext.Stucourseschedules
                        join cs in _dbContext.Courseschedules on stusc.Cscheduleid equals cs.Id
                        join c in _dbContext.Courses on cs.Courseid equals c.Id
                        join t in _dbContext.Teachers on cs.Teacherid equals t.Id
                        where stusc.Studentid == memberId
                        select new ShopOrderModel
                        {
                            Id = stusc.Id,
                            CourseName = c.Name,
                            TeacherName = t.Name,
                            CourseStartDate = cs.Sdate,
                            CourseEndDate = cs.Edate,
                            Times = c.Times
                        };
            return await query.ToListAsync();
        }
    }
}
