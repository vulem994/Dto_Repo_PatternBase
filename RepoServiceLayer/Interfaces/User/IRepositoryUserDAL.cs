using RepoModel.RepoModels.Implementations.User;
using RepoModel.RepoResponseModels.Common;
using RepoServiceLayer.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepoServiceLayer.Interfaces.User
{
    public interface IRepositoryUserDAL : IRepositoryObjectBaseDAL<long, RepoUser>
    {
        RepositoryResponseBase<RepoUser> FindByUsername(string username);
    }
}
