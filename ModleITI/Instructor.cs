using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Instructor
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

        #region Addres

        [Required]
        [MaxLength(21, ErrorMessage = "Name cant be over 21")]
        [MinLength(30, ErrorMessage = "Name cant be less than 30")]

        public string Addres { get; set; }

        #endregion

        #region Bouns

        public decimal Bouns { get; set; }

        #endregion

        #region Salary

        [Range(21000, 77000, ErrorMessage = "Salary must be between 21000 and 77000")]
        public decimal Salary { get; set; }

        #endregion

        #region Hour rate

        [Required]
        [AllowedValues(6,7,8,9,10)]
        [DeniedValues(1,2,3,4,5)]

        public int Hour_Rate { get; set; }


        #endregion

        #region Department ID

        [ForeignKey("Department")]

        public int Dep_Id { get; set; }

        #endregion

        #endregion

    }
}
