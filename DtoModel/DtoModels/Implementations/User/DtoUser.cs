using DtoModel.DtoModels.Abstractions;
using DtoModel.DtoModels.Interfaces.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace DtoModel.DtoModels.Implementations.User
{
    public class DtoUser : ADtoBaseEntity, IDtoUser
    {
        #region -Username- property
        private String _Username;
        public String Username
        {
            get { return _Username; }
            set
            {
                if (_Username != value)
                {
                    _Username = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -Nickname- property
        private String _Nickname;
        public String Nickname
        {
            get { return _Nickname; }
            set
            {
                if (_Nickname != value)
                {
                    _Nickname = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -Name- property
        private String _Name;
        public String Name
        {
            get { return _Name; }
            set
            {
                if (_Name != value)
                {
                    _Name = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -Surname- property
        private String _Surname;
        public String Surname
        {
            get { return _Surname; }
            set
            {
                if (_Surname != value)
                {
                    _Surname = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -MiddleName- property
        private String _MiddleName;
        public String MiddleName
        {
            get { return _MiddleName; }
            set
            {
                if (_MiddleName != value)
                {
                    _MiddleName = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -Password- property
        private String _Password;
        public String Password
        {
            get { return _Password; }
            set
            {
                if (_Password != value)
                {
                    _Password = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -Email- property
        private String _Email;
        public String Email
        {
            get { return _Email; }
            set
            {
                if (_Email != value)
                {
                    _Email = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -PhoneNumber- property
        private String _PhoneNumber;
        public String PhoneNumber
        {
            get { return _PhoneNumber; }
            set
            {
                if (_PhoneNumber != value)
                {
                    _PhoneNumber = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -PhoneNumber1- property
        private String _PhoneNumber1;
        public String PhoneNumber1
        {
            get { return _PhoneNumber1; }
            set
            {
                if (_PhoneNumber1 != value)
                {
                    _PhoneNumber1 = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
        #region -UserToken- property
        private String _UserToken;
        public String UserToken
        {
            get { return _UserToken; }
            set
            {
                if (_UserToken != value)
                {
                    _UserToken = value;
                    NotifyPropertyChanged();
                }
            }
        }
        #endregion
    }
}
