using System;
using System.Collections.Generic;
using System.Text;

namespace RepoModel.RepoRequestModels.Filters
{
    public enum EFilterTypes
    {
        Equal = 0,
        StartWith,
        Contain,
        EndWith,
        NotEqual,
        LessThan,
        GreaterThan,
        LessThanOrEqual,
        GreaterThanOrEqual
    }
}
