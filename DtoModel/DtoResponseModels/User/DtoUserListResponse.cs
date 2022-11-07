using DtoModel.DtoModels.Implementations.User;
using DtoModel.DtoResponseModels.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DtoModel.DtoResponseModels.User
{
    public class DtoUserListResponse : DtoResponseBase<IEnumerable<DtoUser>>
    {
    }
}
