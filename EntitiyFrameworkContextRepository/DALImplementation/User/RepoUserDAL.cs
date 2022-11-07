using EntitiyFrameworkContextRepository.Context;
using EntitiyFrameworkContextRepository.DALImplementation.Common;
using RepoModel.RepoModels.Implementations.User;
using RepoModel.RepoResponseModels.Common;
using RepoServiceLayer.Interfaces.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntitiyFrameworkContextRepository.DALImplementation.User
{
    public class RepoUserDAL : RepoEntityObjectBaseDAL<RepoUser>, IRepositoryUserDAL
    {

        public RepoUserDAL(MainDbContext inDb) : base(inDb)
        {

        }

        #region FindByUsername function
        public RepositoryResponseBase<RepoUser> FindByUsername(string username)
        {
            RepositoryResponseBase<RepoUser> toRet = new RepositoryResponseBase<RepoUser>();

            if (username != null && username != " ")
            {
                var foundedObj = db.Users.FirstOrDefault(o => o.Username == username);
                if (foundedObj != null)
                {
                    toRet.Success = true;
                    toRet.Value = foundedObj;
                    toRet.Message = "Succesfully finded user.";
                }
                else
                {
                    toRet.Success = false;
                    toRet.Value = null;
                    toRet.Message = "Username not existed in database";
                }
            }
            else
            {
                toRet.Success = false;
                toRet.Value = null;
                toRet.Message = "Username cannot be empty or whitespace only string.";
            }

            return toRet;
        }
        #endregion
    }//[Class]
}//[Namespace]
