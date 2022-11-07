using DataMapper.Mappers;
using DtoLocalServiceDALImplementation.DALImplementation.Common;
using DtoModel.DtoModels.Implementations.User;
using DtoModel.DtoRequestModels.Pagging;
using DtoModel.DtoResponseModels.User;
using DtoServiceLayer.Interfaces.User;
using RepoModel.RepoRequestModels.Pagging;
using RepoServiceLayer.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DtoLocalServiceDALImplementation.DALImplementation.User
{
    public class DtoUserDAL : DtoObjectBaseDAL, IDtoUserDAL
    {
        public DtoUserDAL(IRepositoryDAL inDbService)
        {
            dbService = inDbService;
        }


        #region Create
        public DtoUserResponse Create(DtoUser inObject)
        {
            DtoUserResponse toRet = new DtoUserResponse();
            try
            {
                var dbObject = MyMapper.Convert(inObject); //mapper.Map<RepoEventDirectory>(inObject);
                byte[] passwordHash;
                byte[] passwordSalt;
                //dbService.GetUserDAL().CreatePasswordHash(inObject.Password, out passwordHash, out passwordSalt);
                //dbObject.PasswordHash = passwordHash;
                //dbObject.PasswordSalt = passwordSalt;
                var responseObj = dbService.GetUserDAL().Create(dbObject);
                toRet = MyMapper.Convert(responseObj); //mapper.Map<DtoEventDirectoryResponse>(responseObj);
                if (responseObj.Success)
                {
                    var saveResponse = dbService.SaveChanges();
                    if (!saveResponse.Success)
                    {
                        toRet.Success = false;
                        toRet.Message = saveResponse.Message;
                        toRet.MessageDescription = saveResponse.MessageDescription;
                    }
                    else
                    {
                        if (toRet != null && toRet.Value != null)
                        {
                            dbService.UpdateObjectPropertiesFromDb(dbObject);
                            toRet.Value.Id = dbObject.Id;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error create User.");
                toRet.MessageDescription = "Error details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR_EX.SOFT_DELETE_EX";
            }
            return toRet;
        }
        #endregion

        #region Delete(DtoUser inObject)
        public DtoUserResponse Delete(DtoUser inObject)
        {
            return Delete(inObject?.Id ?? 0);
        }
        #endregion

        #region Delete(long inObjectId)
        public DtoUserResponse Delete(long inObjectId)
        {
            DtoUserResponse toRet = new DtoUserResponse();

            try
            {
                var responseObj = dbService.GetUserDAL().Delete(inObjectId);
                toRet = MyMapper.Convert(responseObj); //mapper.Map<DtoEventDirectoryResponse>(responseObj);
                if (responseObj.Success)
                {
                    var saveResponse = dbService.SaveChanges();
                    if (!saveResponse.Success)
                    {
                        toRet.Success = false;
                        toRet.Message = saveResponse.Message;
                        toRet.MessageDescription = saveResponse.MessageDescription;
                    }
                }

            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error delete User.");
                toRet.MessageDescription = "Error details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR_EX.DELETE_EX";
            }
            return toRet;
        }
        #endregion

        #region  DeleteWholeTableContent
        public DtoUserResponse DeleteWholeTableContent()
        {
            var responseObj = dbService.GetUserDAL().DeleteWholeTableContent();
            var toRet = MyMapper.Convert(responseObj); //mapper.Map<DtoEventDirectoryResponse>(responseObj);
            if (responseObj.Success)
            {
                var saveResponse = dbService.SaveChanges();
                if (!saveResponse.Success)
                {
                    toRet.Success = false;
                    toRet.Message = saveResponse.Message;
                    toRet.MessageDescription = saveResponse.MessageDescription;
                }
            }
            return toRet;
        }
        #endregion

        #region Get
        public DtoUserResponse Get(long inId)
        {
            DtoUserResponse toRet = new DtoUserResponse();

            try
            {
                var dbObject = dbService.GetUserDAL().Get(inId);
                toRet = MyMapper.Convert(dbObject); //mapper.Map<DtoEventDirectoryResponse>(dbObject);

            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error get User details.");
                toRet.MessageDescription = "Error details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR_EX.GET_EX";
            }
            return toRet;
        }
        #endregion

        #region GetList
        public DtoUserListResponse GetList(DtoPaging inPaging = null)
        {
            DtoUserListResponse toRet = new DtoUserListResponse();

            try
            {
                RepositoryPaging repopaging = MyMapper.Convert(inPaging); //mapper.Map<Repositorypaging>(inPaging);
                var dbList = dbService.GetUserDAL().GetList(repopaging);//(RepositoryEventDirectoryListResponse)
                toRet = MyMapper.Convert(dbList); //mapper.Map<DtoEventDirectoryListResponse>(dbList);

            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error query User.");
                toRet.MessageDescription = "Error details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR_EX.GET_LIST_EX";
            }
            return toRet;
        }
        #endregion

        #region Update
        public DtoUserResponse Update(DtoUser inObject)
        {
            DtoUserResponse toRet = new DtoUserResponse();

            try
            {
                bool objExist = dbService.GetUserDAL().ObjectExist(inObject?.Id ?? 0);
                if (objExist)
                {
                    var dbObject = MyMapper.Convert(inObject); //mapper.Map<RepoEventDirectory>(inObject);
                    var responseObj = dbService.GetUserDAL().Update(dbObject);

                    toRet = MyMapper.Convert(responseObj); //mapper.Map<DtoEventDirectoryResponse>(responseObj);
                    if (responseObj.Success)
                    {
                        var saveResponse = dbService.SaveChanges();
                        if (!saveResponse.Success)
                        {
                            toRet.Success = false;
                            toRet.Message = saveResponse.Message;
                            toRet.MessageDescription = saveResponse.MessageDescription;
                            toRet.TranslateMessageId = "USER.ERROR.UPDATE";
                        }
                    }

                }
                else
                {
                    toRet.Success = false;
                    toRet.Message = string.Format("Error update User. User with id: {0}, not found in database.", (inObject?.Id ?? 0));
                }
            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error update User.");
                toRet.MessageDescription = "Error details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR_EX.UPDATE_EX";
            }

            return toRet;
        }
        #endregion

        #region FindByUsername
        public DtoUserResponse FindByUsername(string username)
        {
            DtoUserResponse toRet = new DtoUserResponse();

            try
            {
                var response = dbService.GetUserDAL().FindByUsername(username);
                if (response.Success)
                {
                    toRet = MyMapper.Convert(response); //mapper.Map<RepoEventDirectory>(inObject);                   
                }
            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error find User.");
                toRet.MessageDescription = "Error details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR.NO_FOUND";
            }

            return toRet;
        }


        #endregion

        #region Soft Delete
        public DtoUserResponse SoftDelete(DtoUser inObject)
        {
            return SoftDelete(inObject?.Id ?? 0);
        }

        public DtoUserResponse SoftDelete(long inObjectId)
        {
            DtoUserResponse toRet = new DtoUserResponse();

            try
            {
                var responseObj = dbService.GetUserDAL().SoftDelete(inObjectId);
                toRet = MyMapper.Convert(responseObj); //mapper.Map<DtoEventDirectoryResponse>(responseObj);
                if (responseObj.Success)
                {
                    var saveResponse = dbService.SaveChanges();
                    if (!saveResponse.Success)
                    {
                        toRet.Success = false;
                        toRet.Message = saveResponse.Message;
                        toRet.MessageDescription = saveResponse.MessageDescription;
                    }
                }

            }
            catch (Exception ex)
            {
                toRet.Success = false;
                toRet.Message = string.Format("Error soft delete DtoUser.");
                toRet.MessageDescription = "Error soft details: " + Environment.NewLine + ex;
                toRet.TranslateMessageId = "USER.ERROR_EX.SOFT_DELETE_EX";
            }
            return toRet;
        }

  
        #endregion

    }
}