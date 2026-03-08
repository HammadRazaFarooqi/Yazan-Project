using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Models;

public interface ILessonServiceResult
{
    IEnumerable<Lesson>? Result { get; set; }
}

public class LessonServiceResult : ServiceResult, ILessonServiceResult
{
    public IEnumerable<Lesson>? Result { get; set; }
}
