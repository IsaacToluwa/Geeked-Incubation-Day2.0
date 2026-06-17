using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _22461594_Geeked_Day2._1.Models
{
	public class Package
	{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PackageID { get; set; }
        [Required]
        [Display(Name = "Enter the Package Name")]
        public string PackageName { get; set; }
    }
}