using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Student
    {
        #region Attribute 

        #region ID

        [Key]
        [Required]
        public int Id { get; set; }

        #endregion

        #region FirstName

        [Required]
        [Column(name:"FName", TypeName ="varchar")]
        [MaxLength(21, ErrorMessage = "Name cant be over 21 ")]
        [MinLength(3, ErrorMessage = "Name cant be less than 3")]

        public string? FisrtName { get; set; }

        #endregion

        #region LastName

        [Column(name:"LNmae", TypeName ="varchar")]
        [StringLength(21, MinimumLength = 3, ErrorMessage ="Name cant be over 21 char")]

        public string LastName { get; set; }


        #endregion

        #region Age

        [Required]
        [Range(20,45, ErrorMessage = "Age must be between 20 and 45")]
        [DeniedValues(30, 35, ErrorMessage = "Age cant be 30 or 35")]

        public int Age { get; set; }

        #endregion

        #region Address

        [Required]
        public string? Address { get; set; }  

        #endregion

        #endregion

    }
}
