using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _22461594_Geeked_Day2._1.Models
{
	public class Subscriber
	{
        [Key]
        [MinLength(13), MaxLength(13)]
        [Display(Name = "Enter your Subscriber ID")]
        public string SubscriberId { get; set; }
        [Required]
        [Display(Name = "Enter your Name")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Enter your Email")]
        public string Email { get; set; }
        [Display(Name = "Enter month subscribed")]
        public int MonthsSubscribed {get; set; }
        public double SubscriptionFee { get; set; }

        public virtual Package Package { get; set; }
        public int PackageID { get; set; }

        public string GetPackageName()
        {
            FlixContext db = new FlixContext();
            var PName = (from p in db.Packages
                         where p.PackageID == PackageID
                         select p.PackageName).Single();

            return PName;

        }

        public double CalcSubscriptionFee()
        {
            if (GetPackageName() == "Standard")
            {
                SubscriptionFee = MonthsSubscribed * 80;
            }
            else if (GetPackageName() == "Premium")
            {
                SubscriptionFee = MonthsSubscribed * 150;
            }
            return SubscriptionFee;
        }
    }
}
