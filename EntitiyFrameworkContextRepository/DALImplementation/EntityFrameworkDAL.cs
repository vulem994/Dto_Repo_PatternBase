using EntitiyFrameworkContextRepository.Context;
using EntitiyFrameworkContextRepository.DALImplementation.User;
using Microsoft.EntityFrameworkCore;
using RepoModel.RepoModels.Abstractions.Common;
using RepoModel.RepoResponseModels.Common;
using RepoServiceDAL.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntitiyFrameworkContextRepository.DALImplementation
{
    public class EntityFrameworkDAL : ARepositoryDAL
    {
        public MainDbContext db { get; set; }
        static DbContextOptions<MainDbContext> options;

        public EntityFrameworkDAL(DbContextOptions<MainDbContext> options) : base()
        {
            db = new MainDbContext(options);

            //IMPLEMENT BELOW FOR ALL MODELS
            UserDALService = new RepoUserDAL(db);
        }

        public EntityFrameworkDAL(string inConnectionString) : base()
        {
            var myConnectionString = "";

            if (string.IsNullOrWhiteSpace(inConnectionString))
            {
                throw new Exception("no connection string!");
            }
            else
            {
                myConnectionString = inConnectionString;
            }

            DbContextOptions<MainDbContext> options = new DbContextOptions<MainDbContext>();
            var builder = new DbContextOptionsBuilder<MainDbContext>(options);
            builder.UseSqlServer(inConnectionString);
            db = new MainDbContext(builder.Options);



            //IMPLEMENT BELOW FOR ALL MODELS
            UserDALService = new RepoUserDAL(db);
          
        }
        public override RepositoryResponseBase<long> SaveChanges()
        {
            RepositoryResponseBase<long> toRet = new RepositoryResponseBase<long>();
            try
            {
                int updateCount = db.SaveChanges();
                toRet.Success = true;
                toRet.Value = updateCount;
            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = ex.Message;
                toRet.MessageDescription = "Detail error: " + ex;
                toRet.Value = -1;
            }

            return toRet;
        }

        public override void UpdateObjectPropertiesFromDb(ARepoBaseEntity inObject, string inPropertyName = null)
        {
            try
            {
                db.Entry(inObject).Reload();
            }
            catch (Exception ex)
            {

            }

        }
        public override object GetRepositoryContext()
        {
            return db;
        }
    }
}