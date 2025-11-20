using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorBicycleStore.Models
{
    public class Bike
    {
        // Primary Key / Bike ID
        public int BikeId { get; set; }

        // Manufacturer
        [Required(ErrorMessage = "Please enter a manufacturer")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Manufacturer must be between 3 and 60 characters.")]
        public string? Manufacturer { get; set; }

        // Model
        [Required(ErrorMessage = "Please enter a model")]
        [StringLength (60, MinimumLength = 3, ErrorMessage = "Model must be between 3 and 60 characters.")]
        public string? Model { get; set; }

        // Year
        [Range(1900, 2100, ErrorMessage = "Please enter a valid year between 1900 and 2100")]
        [Required(ErrorMessage = "Please enter a year.")]
        public int? Year { get; set; }

        // Price
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        [Range(1, 300000, ErrorMessage = "Please enter a valid price between £1 and £30,000")]
        [Required(ErrorMessage = "Please enter a price.")]
        public decimal? Price { get; set; }

        // CreatedOn 
        [Required]
        public DateOnly CreatedOn { get; set; }

        // Rating
        [Required]
        [Range(1, 5)]
        public double Rating { get; set; }

    }
}
