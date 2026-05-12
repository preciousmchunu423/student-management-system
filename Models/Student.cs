#nullable disable

// Programmer name : Mchunu P, Mdolo K, Jokazi N, Mochai L
// Student nr : 222078878, 223088602, 223060076, 222046558
// Purpose : Model class representing a Student entity with validation attributes for all properties

using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace ASPNETCore_DB.Models
{
    public class Student
    {
        [Key]
        [Display(Name = "Student Number")]
        [Required(ErrorMessage = "Student Number is required.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "The Student Number may " +
            "only be 10 digits")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Only digits are allowed")]
        //Name : property string? StudentNumber
        //Purpose : Automatic public property to store the unique 10-digit student number
        //Re-use : none
        //Input Parameter : string value - new value for the corresponding compiler generated field
        //Output Type : string - the student number value
        public string? StudentNumber { get; set; }

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The First Name may not be" +
            " shorter 2 characters or more than 50 characters")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only characters are allowed")]
        //Name : property string? FirstName
        //Purpose : Automatic public property to store the first name of the student (letters only)
        //Re-use : none
        //Input Parameter : string value - new value for the corresponding compiler generated field
        //Output Type : string - the first name value
        public string? FirstName { get; set; }

        [Display(Name = "Surname")]
        [Required(ErrorMessage = "Surname is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The Surname may not be" +
            " shorter 2 characters or more than 50 characters")]
        [RegularExpression("^[a-zA-Z]+$", ErrorMessage = "Only characters are allowed")]
        //Name : property string? Surname
        //Purpose : Automatic public property to store the surname of the student (letters only)
        //Re-use : none
        //Input Parameter : string value - new value for the corresponding compiler generated field
        //Output Type : string - the surname value
        public string? Surname { get; set; }

        [Display(Name = "Enrollment Date")]
        [Required(ErrorMessage = "Enrollment Date is required")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}")]
        [DataType(DataType.Date)]
        //Name : property DateTime EnrollmentDate
        //Purpose : Automatic public property to store the date the student enrolled (format: yyyy/MM/dd)
        //Re-use : none
        //Input Parameter : DateTime value - new value for the corresponding compiler generated field
        //Output Type : DateTime - the enrollment date value
        public DateTime EnrollmentDate { get; set; }

        [Display(Name = "Photo Identicate")]
        //Name : property string? Photo
        //Purpose : Automatic public property to store the filename of the student's photo
        //Re-use : none
        //Input Parameter : string value - new value for the corresponding compiler generated field
        //Output Type : string - the photo filename value
        public string? Photo { get; set; }

        [Display(Name = "Contact Mail")]
        [Required(ErrorMessage = "Contact Mail")]
        //Name : property string? Email
        //Purpose : Automatic public property to store the email address of the student
        //Re-use : none
        //Input Parameter : string value - new value for the corresponding compiler generated field
        //Output Type : string - the email address value
        public string? Email { get; set; }
    } // end class
} // end namespace