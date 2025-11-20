using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleAirLine
{
    internal class Route
    {
        #region Attribute

        #region ID

        public int Id { get; set; }

        #endregion

        #region Distance

        public string Distance { get; set; }

        #endregion

        #region Destination

        public string? Destination { get; set; }

        #endregion

        #region Origin

        public string Origin {  get; set; }

        #endregion

        #region Classification

        public string? Classification { get; set; }

        #endregion

        #endregion
    }
}
