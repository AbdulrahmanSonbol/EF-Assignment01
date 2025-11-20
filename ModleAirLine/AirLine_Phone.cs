using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class AirLine_Phone
    {
        #region Attribute

        #region AirLine ID 

        public int AL_id { get; set; }

        #endregion

        #region Phone

        [Phone]

        public string Phone { get; set; }

        #endregion

        #endregion
    }
}
