using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class Aircraft
    {

        #region Attribute

        #region Id

        public int Id { get; set; }

        #endregion

        #region Capacity

        public string Capacity { get; set; }

        #endregion

        #region Modle

        public string Modle { get; set; }

        #endregion

        #region Maj pilot

        public string Maj_Pilot { get; set; }

        #endregion

        #region Assistant
        public string Assistant { get; set; }

        #endregion

        #region Host01

        public string Host1 { get; set; }

        #endregion

        #region Host02

        public string Host2 { get; set; }

        #endregion

        #region AirLine ID 

        [ForeignKey("AirLine")]

        public int AL_id { get; set; }

        #endregion

        #endregion

    }
}
