

using RepoModel.RepoModels.Abstractions.Common;
using RepoModel.RepoResponseModels.Common;
using RepoServiceLayer.Interfaces.Common;
using RepoServiceLayer.Interfaces.User;

namespace RepoServiceDAL.Abstractions
{
    public abstract class ARepositoryDAL : IRepositoryDAL
    {
        protected ARepositoryDAL()
        {

        }
        //Models DALS
        public IRepositoryUserDAL UserDALService { get; set; }
        public virtual IRepositoryUserDAL GetUserDAL()
        {
            return UserDALService;
        }

        //Abstract functions
        public abstract RepositoryResponseBase<long> SaveChanges();
        public abstract void UpdateObjectPropertiesFromDb(ARepoBaseEntity inObject, string inPropertyName = null);
        public abstract object GetRepositoryContext();

    }//[Class]
}//[Namespace]
