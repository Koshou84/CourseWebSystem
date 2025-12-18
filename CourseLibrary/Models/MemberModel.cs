using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Models
{
    public class MemberModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Pwd { get; set; }
        public string Email { get; set; }
        public string? Mobile { get; set; }
    }

    public class UserPwdReqModel
    {
        public Guid UserId { get; set; }
        public string NewPwd { get; set; }
        public string OldPwd { get; set; }
    }

    public class UserInfoReqModel
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
    }
}
