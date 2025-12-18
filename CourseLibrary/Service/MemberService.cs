using CourseLibrary.Helper;
using CourseLibrary.Interface;
using CourseLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Service
{
    public class MemberService : IMemberService
    {
        private readonly IStudentRepository _IStudentRepository;
        public MemberService(IStudentRepository studentRepository)
        {
            _IStudentRepository = studentRepository;
        }

        public async Task<bool> MemberInfoUpdateAsync(UserInfoReqModel userInfoReqModel)
        {
            await _IStudentRepository.UpdateInfoAsync(userInfoReqModel);
            return true;
        }

        public async Task<bool> MemberPwdUpdateAsync(UserPwdReqModel userPwdReqModel)
        {
            //1.檢查帳號是否存在
            var memberInDb = await _IStudentRepository.QueryByIdAsync(userPwdReqModel.UserId);
            if (memberInDb == null) return false;

            //2.驗證舊密碼
            var oldHashPwd = PwdHelper.PwdSHA256Hash(userPwdReqModel.OldPwd, memberInDb.Id.ToString());
            if (oldHashPwd != memberInDb.Pwd) return false;

            //3.更新新密碼
            var newHashPwd = PwdHelper.PwdSHA256Hash(userPwdReqModel.NewPwd, memberInDb.Id.ToString());
            return await _IStudentRepository.UpdatePwdAsync(userPwdReqModel.UserId, newHashPwd);
        }

        public async Task<bool> MemberRegisterAsync(MemberModel member)
        {
            //1.驗證重覆註冊(email重覆)
            var memberInDb = await _IStudentRepository.QueryByEmailAsync(member.Email);
            if (memberInDb != null) return false;

            //2.密碼hash
            member.Id = Guid.NewGuid();
            member.Pwd = PwdHelper.PwdSHA256Hash(member.Pwd, member.Id.ToString());

            //3.寫入資料庫
            return await _IStudentRepository.CreateAsync(member);
        }

        public async Task<MemberModel> MemberSignAsync(string email, string pwd)
        {
            //1.檢查帳號是否存在
            var memberInDb = await _IStudentRepository.QueryByEmailAsync(email);
            if (memberInDb == null) return null;

            //2.檢查密碼是否正確
            var hashPwd = PwdHelper.PwdSHA256Hash(pwd, memberInDb.Id.ToString());
            if (hashPwd != memberInDb.Pwd) return null;

            return memberInDb;
        }

        public async Task<MemberModel> QueryMemberAsync(Guid memberId)
        {
            return await _IStudentRepository.QueryByIdAsync(memberId);
        }
    }
}
