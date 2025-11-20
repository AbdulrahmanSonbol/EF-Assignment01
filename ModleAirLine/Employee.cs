using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class Employee
    {

        #region Attribute

        #region ID

        public int Id { get; set; }

        #endregion

        #region Name

        public string? Name { get; set; }

        #endregion

        #region Addres

        public string? Addres { get; set; }

        #endregion

        #region Gender

        public string? Gendar { get; set; }

        #endregion

        #region Position

        public string? Position { get; set; }

        #endregion

        #region Year

        public DateTime BD_Year { get; set; }

        #endregion

        #region Month

        public DateTime BD_Month { get; set; }

        #endregion

        #region Day

        public DateTime BD_Day { get; set; }

        #endregion

        #endregion

    }
}
