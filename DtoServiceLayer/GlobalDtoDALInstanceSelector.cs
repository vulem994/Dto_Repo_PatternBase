using DtoServiceLayer.Abstractions.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DtoServiceLayer
{
    public class GlobalDtoDALInstanceSelector
    {
        public static Func<ADtoDAL> GetDtoDALImplementation;
    }//[Class]
}//[Namespace]

