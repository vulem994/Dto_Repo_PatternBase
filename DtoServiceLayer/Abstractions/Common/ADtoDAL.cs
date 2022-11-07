using DtoServiceLayer.Interfaces.Common;
using DtoServiceLayer.Interfaces.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace DtoServiceLayer.Abstractions.Common
{
    public abstract class ADtoDAL : IDtoDAL, INotifyPropertyChanged
    {
        protected ADtoDAL()
        {

        }

        public IDtoUserDAL UserDALService { get; set; }
        public virtual IDtoUserDAL GetUserDAL()
        {
            return UserDALService;
        }

        #region INotifyPropertyChange implementation
        public event PropertyChangedEventHandler PropertyChanged;
        // This method is called by the Set accessor of each property.
        // The CallerMemberName attribute that is applied to the optional propertyName
        // parameter causes the property name of the caller to be substituted as an argument.
        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }//[Class]
}//Namespace
