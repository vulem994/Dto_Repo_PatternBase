using DtoLocalServiceDALImplementation.DALImplementation.User;
using DtoServiceLayer.Abstractions.Common;
using EntitiyFrameworkContextRepository.DALImplementation;
using RepoServiceLayer.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DtoLocalServiceDALImplementation
{
    public class DtoLocalServiceDAL : ADtoDAL
    {
        protected IRepositoryDAL dbService;
        public string ActiveConnectionString { get; set; }
        public DtoLocalServiceDAL(string inConnectionStringForUnitTest = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(inConnectionStringForUnitTest))
                {
                    //ActiveConnectionString = @ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
                    throw new Exception("no connection string!");
                }
                else
                {
                    ActiveConnectionString = inConnectionStringForUnitTest;
                }

            }
            catch (Exception ex)
            {
                throw new Exception($"DtoLocalServiceDAL failed to initialize. Connection string could not be loaded. Additional info: {ex.Message}", ex);
            }

            dbService = new EntityFrameworkDAL(ActiveConnectionString);
            UserDALService = new DtoUserDAL(dbService);
        }
    }
}