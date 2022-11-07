using RepoModel.RepoModels.Abstractions.Common;
using RepoModel.RepoResponseModels.Common;
using RepoServiceLayer.Interfaces.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepoServiceLayer.Interfaces.Common
{
    public interface IRepositoryDAL
    {
        IRepositoryUserDAL GetUserDAL();  
        RepositoryResponseBase<long> SaveChanges();
        void UpdateObjectPropertiesFromDb(ARepoBaseEntity inObject, string inPropertyName = null);
        object GetRepositoryContext();
    }
}
