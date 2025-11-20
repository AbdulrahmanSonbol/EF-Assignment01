using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Student_course
    {
        #region Attribute

        #region Student ID

        [ForeignKey("Student")]
        [Required]
        public int Stud_Id { get; set; }

        #endregion

        #region Course ID

        [ForeignKey("Course")]
        [Required]
        public int Course_Id { get; set; }

        #endregion

        #region Grade

        [Required]
        [Column(name: "Name", TypeName = "varchar")]

        public string? FisrtName { get; set; }

        #endregion

        #endregion

    }
}
