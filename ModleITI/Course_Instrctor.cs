using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Course_Instrctor
    {
        #region Attribute

        #region Ins_ID

        [ForeignKey("Instrctor")]
        [Required]

        public int Ins_id { get; set; }

        #endregion

        #region course_ID

        [ForeignKey("Course")]
        [Required]

        public int Course_id { get; set; }

        #endregion

        #region Evaluation

        [Required]
        [AllowedValues(5,6,7,8,9,0)]
        [DeniedValues(1,2,3,4)]

        public string Evaluation { get; set; }

        #endregion

        #endregion

    }
}
