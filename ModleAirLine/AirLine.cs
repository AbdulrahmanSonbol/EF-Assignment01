using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class AirLine
    {
        #region Attribute

        #region ID

        [Key]
        public int Id { get; set; }

        #endregion

        #region Name

        public string Name { get; set; }

        #endregion

        #region Address

        public string? Address { get; set; }

        #endregion 

        #endregion

    }
}
