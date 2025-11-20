using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class Transaction
    {

        #region Attribute

        #region ID

        public int Id { get; set; }

        #endregion

        #region Description

        public string? Description { get; set; }

        #endregion

        #region Amout

        public decimal Amout { get; set; }

        #endregion

        #region Date

        public DateTime Date { get; set; }

        #endregion
        #region AirLine ID 

        public int AL_id { get; set; }

        #endregion

        #endregion
    }
}
