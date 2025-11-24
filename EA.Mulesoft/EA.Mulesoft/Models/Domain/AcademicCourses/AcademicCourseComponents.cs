using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.AcademicCourses
{
    [Table("CourseComponents", Schema = AcademicCourse.SCHEMA)]
    public class AcademicCourseComponents : BaseModel
    {

    }
}
