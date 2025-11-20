using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Department
    {
        #region Attribute

        #region ID

        [Key]
        [Required]
        public int Id { get; set; }

        #endregion

        #region Name

        [Required]
        [Column(name: "Name", TypeName = "varchar")]
        [MaxLength(7, ErrorMessage = "Name cant be over 7")]
        [MinLength(21, ErrorMessage = "Name cant be less than 21")]

        public string? FisrtName { get; set; }

        #endregion

        #region Hiring date

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime Hiring { get; set; }

        #endregion

        #region Instructor ID

        [ForeignKey("Instructor")]

        public int ins_id { get; set; }

        #endregion 

        #endregion
    }
}
