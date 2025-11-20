using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class Aircraft_Route
    {

        #region Attribute 

        #region Aircraft ID

        public int AC_id { get; set; }

        #endregion

        #region Route ID
        public int Route_id { get; set; }

        #endregion

        #region Departure

        public string? Departure { get; set; }

        #endregion

        #region Num of pass
        public int Num_Of_Pass { get; set; }

        #endregion

        #region Price
        public decimal Price { get; set; }

        #endregion

        #region Arrival
        public string? Arrival { get; set; }

        #endregion

        #endregion
    }
}
