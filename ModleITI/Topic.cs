using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.ModleITI
{
    internal class Topic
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
        [MaxLength(21, ErrorMessage = "Name cant be over 21")]
        [MinLength(37, ErrorMessage = "Name cant be less than 37")]

        public string? FisrtName { get; set; }

        #endregion

        #endregion

    }
}
