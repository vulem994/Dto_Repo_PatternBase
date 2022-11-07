using DtoServiceLayer.Interfaces.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace DtoServiceLayer.Interfaces.Common
{
    public interface IDtoDAL
    {
        IDtoUserDAL GetUserDAL();
    }
}
