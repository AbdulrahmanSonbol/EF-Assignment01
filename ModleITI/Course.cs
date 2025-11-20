using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Course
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

        #region Duration

        [Required]
        [AllowedValues(7, 8, 9)]
        [DeniedValues(1, 2, 3)]

        public int Duration { get; set; }
        #endregion

        #region Description

        [MaxLength(45, ErrorMessage = "Description cant be over 45")]
        [MinLength(21, ErrorMessage = "Name cant be less than 21")]

        public string Description { get; set; }


        #endregion

        #region Topic ID

        [ForeignKey("Topic")]

        public int top_id { get; set; }

        #endregion 
        #endregion
    }
}
