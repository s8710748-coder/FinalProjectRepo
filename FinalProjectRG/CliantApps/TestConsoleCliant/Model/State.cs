using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class State : BaseEntity
    {
        private bool isExist;
        public bool IsExist
        {
            get { return isExist; }
            set { isExist = value; }
        }
        //----------------------\\
        private string stateName;

        public string StateName
        {
            get { return stateName; }
            set { stateName = value; }
        }
        //----------------------\\
        private string capitalCity; //מפתח זר של City
        public string CapitalCity
        {
            get { return capitalCity; }
            set { capitalCity = value; }
        }
    }
}
