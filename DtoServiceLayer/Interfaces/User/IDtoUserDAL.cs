using DtoModel.DtoModels.Implementations.User;
using DtoModel.DtoResponseModels.User;
using DtoServiceLayer.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DtoServiceLayer.Interfaces.User
{
    public interface IDtoUserDAL : IDtoObjectBaseDAL<long, DtoUser, DtoUserResponse, DtoUserListResponse>
    {
        DtoUserResponse FindByUsername(string username);
    }
}
