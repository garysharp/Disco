using System.ComponentModel.DataAnnotations;

namespace Disco.Models.Repository
{
    public enum DecommissionReasons
    {
        [Display(Name = "End of Life")]
        EndOfLife = 0,
        [Display(Name = "Sold")]
        Sold = 10,
        [Display(Name = "Stolen")]
        Stolen = 20,
        [Display(Name = "Lost")]
        Lost = 30,
        [Display(Name = "Damaged")]
        Damaged = 40,
        [Display(Name = "Donated")]
        Donated = 50,
        [Display(Name = "Returned")]
        Returned = 60,
        [Display(Name = "Exited")]
        Exited = 70,
        [Display(Name = "Replaced")]
        Replaced = 80,
    }
}
