using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);

// // Q01
// Console.WriteLine("=== Q01 ===");
// Console.WriteLine("Course Code | Course Title | Credit Hours | Published Modules");
// var q01 = db.CourseList
//     .Where(course => course.Department.Code == "AI"
//                   && course.IsActive
//                   && course.CreditHours >= 3
//                   && course.Modules.Any(module => module.IsPublished))
//     .Select(course => new
//     {
//         course.Code,
//         course.Title,
//         course.CreditHours,
//         PublishedModules = course.Modules.Count(module => module.IsPublished)
//     })
//     .OrderByDescending(row => row.CreditHours)
//     .ThenBy(row => row.Title);

// foreach (var row in q01)
// {
//     Console.WriteLine($"{row.Code} | {row.Title} | {row.CreditHours} | {row.PublishedModules}");
// }

// // Q02
// Console.WriteLine("\n=== Q02 ===");
// Console.WriteLine("Instructor | Academic Title | Sections | Different Courses");
// var q02 = db.SectionList
//     .Where(section => section.Term.TermCode == "2026-SPRING"
//                    && section.Course.Department.Code == "CS")
//     .SelectMany(
//         section => section.Instructors,
//         (section, sectionInstructor) => new
//         {
//             Instructor = sectionInstructor.Instructor,
//             SectionId = section.Id,
//             CourseId = section.CourseId
//         })
//     .GroupBy(entry => entry.Instructor)
//     .Select(instructorGroup => new
//     {
//         InstructorName = $"{instructorGroup.Key.User.FirstName} {instructorGroup.Key.User.LastName}",
//         AcademicTitle = instructorGroup.Key.AcademicTitle,
//         SectionsCount = instructorGroup.Select(item => item.SectionId).Distinct().Count(),
//         DifferentCourses = instructorGroup.Select(item => item.CourseId).Distinct().Count()
//     })
//     .OrderByDescending(row => row.SectionsCount)
//     .ThenBy(row => row.InstructorName);

// foreach (var row in q02)
// {
//     Console.WriteLine($"{row.InstructorName} | {row.AcademicTitle} | {row.SectionsCount} | {row.DifferentCourses}");
// }


// // Q03
// Console.WriteLine("\n=== Q03 ===");
// Console.WriteLine("Term | Department | Graded | Average Score");
// var q03 = db.EnrollmentList
//     .Where(enrollment => enrollment.FinalScore.HasValue)
//     .GroupBy(enrollment => new
//     {
//         TermCode = enrollment.Section.Term.TermCode,
//         DepartmentCode = enrollment.Section.Course.Department.Code
//     })
//     .Where(termDepartmentGroup => termDepartmentGroup.Count() >= 50)
//     .Select(termDepartmentGroup => new
//     {
//         termDepartmentGroup.Key.TermCode,
//         termDepartmentGroup.Key.DepartmentCode,
//         Graded = termDepartmentGroup.Count(),
//         AverageScore = termDepartmentGroup.Average(enrollment => enrollment.FinalScore!.Value)
//     })
//     .OrderBy(row => row.TermCode)
//     .ThenByDescending(row => row.AverageScore);

// foreach (var row in q03)
// {
//     Console.WriteLine($"{row.TermCode} | {row.DepartmentCode} | {row.Graded} | {row.AverageScore:F2}");
// }

// // Q04
// Console.WriteLine("\n=== Q04 ===");
// Console.WriteLine("Student Number | Student Name | Invoices | Owed (EGP)");
// var q04 = db.InvoiceList
//     .AggregateBy(
//         keySelector: invoice => invoice.Student,
//         seed: (InvoiceCount: 0, Owed: 0m),
//         func: (acc, invoice) => (
//             InvoiceCount: acc.InvoiceCount + 1,
//             Owed: acc.Owed + (invoice.TotalAmount - invoice.PaidAmount)
//         ))
//     .Where(entry => entry.Value.Owed > 15000m)
//     .Select(entry => new
//     {
//         entry.Key.StudentNumber,
//         StudentName = $"{entry.Key.User.FirstName} {entry.Key.User.LastName}",
//         Invoices = entry.Value.InvoiceCount,
//         Owed = entry.Value.Owed
//     })
//     .OrderByDescending(row => row.Owed);

// foreach (var row in q04)
// {
//     Console.WriteLine($"{row.StudentNumber} | {row.StudentName} | {row.Invoices} | {row.Owed:N0}");
// }


// // Q05
// Console.WriteLine("\n=== Q05 ===");
// Console.WriteLine("Term | Invoices | Billed (EGP) | Collected (EGP)");
// var q05 = db.AcademicTermList
//     .LeftJoin(
//         db.InvoiceList,
//         term => term.Id,
//         invoice => invoice.TermId,
//         (term, invoice) => new { term, invoice })
//     .GroupBy(entry => new { entry.term.TermCode, entry.term.StartDate })
//     .Select(termGroup => new
//     {
//         termGroup.Key.TermCode,
//         termGroup.Key.StartDate,
//         Invoices = termGroup.Count(entry => entry.invoice is not null),
//         Billed = termGroup.Sum(entry => entry.invoice?.TotalAmount ?? 0m),
//         Collected = termGroup.Sum(entry => entry.invoice?.PaidAmount ?? 0m)
//     })
//     .OrderBy(row => row.StartDate);

// foreach (var row in q05)
// {
//     Console.WriteLine($"{row.TermCode} | {row.Invoices} | {row.Billed:N0} | {row.Collected:N0}");
// }

// // Q06
// Console.WriteLine("\n=== Q06 ===");
// Console.WriteLine("Student Number | Course Code | Failed In | Passed In | Passing Score");

// var gradedEnrollments = db.EnrollmentList
//     .Where(enrollment => enrollment.FinalScore.HasValue
//                       && enrollment.Section != null
//                       && enrollment.Section.Course != null
//                       && enrollment.Section.Term != null
//                       && enrollment.Student != null
//                       && enrollment.Student.User != null)
//     .ToList();

// var q06 = gradedEnrollments
//     .GroupBy(enrollment => new
//     {
//         enrollment.StudentId,
//         enrollment.Section.CourseId
//     })
//     .SelectMany(studentCourseGroup =>
//     {
//         var attempts = studentCourseGroup.ToList();
//         var course = attempts.First().Section.Course;
//         var student = attempts.First().Student;

//         var failedAttempts = attempts
//             .Where(attempt => attempt.FinalScore!.Value < course.PassingScore)
//             .ToList();

//         var passedAttempts = attempts
//             .Where(attempt => attempt.FinalScore!.Value >= course.PassingScore)
//             .ToList();

//         return failedAttempts
//             .SelectMany(failedAttempt => passedAttempts
//                 .Where(passedAttempt => passedAttempt.Section.Term.StartDate > failedAttempt.Section.Term.StartDate)
//                 .Select(passedAttempt => new
//                 {
//                     StudentNumber = student.StudentNumber,
//                     CourseCode = course.Code,
//                     FailedIn = failedAttempt.Section.Term.TermCode,
//                     PassedIn = passedAttempt.Section.Term.TermCode,
//                     FailedStartDate = failedAttempt.Section.Term.StartDate,
//                     PassedStartDate = passedAttempt.Section.Term.StartDate,
//                     PassingScore = course.PassingScore
//                 }));
//     })
//     .DistinctBy(row => new { row.StudentNumber, row.CourseCode, row.FailedIn, row.PassedIn })
//     .OrderBy(row => row.StudentNumber)
//     .ThenBy(row => row.CourseCode)
//     .ThenBy(row => row.FailedStartDate)
//     .ThenBy(row => row.PassedStartDate);

// foreach (var row in q06)
// {
//     Console.WriteLine($"{row.StudentNumber} | {row.CourseCode} | {row.FailedIn} | {row.PassedIn} | {row.PassingScore:0.00}");
// }

// // Q07
// Console.WriteLine("\n=== Q07 ===");
// Console.WriteLine("Recommended Term | Course Code | Course Title");

// var targetStudent = db.StudentList
//     .First(student => student.StudentNumber == "S202000001");

// var activeMembership = targetStudent.Memberships
//     .First(membership => membership.IsActive && !membership.IsDeleted);

// var requiredProgramCourses = db.ProgramCourseList
//     .Where(programCourse => programCourse.ProgramId == activeMembership.ProgramId
//                          && programCourse.IsRequired);

// var completedCourseIds = db.EnrollmentList
//     .Where(enrollment => enrollment.StudentId == targetStudent.Id
//                       && (enrollment.EnrollmentStatus.Code == "COMPLETED"
//                           || (enrollment.FinalScore.HasValue
//                               && enrollment.FinalScore.Value >= enrollment.Section.Course.PassingScore)))
//     .Select(enrollment => enrollment.Section.CourseId);

// var q07 = requiredProgramCourses
//     .ExceptBy(completedCourseIds, programCourse => programCourse.CourseId)
//     .OrderBy(programCourse => programCourse.RecommendedTerm ?? byte.MaxValue)
//     .ThenBy(programCourse => programCourse.Course.Code)
//     .Select(programCourse => new
//     {
//         RecommendedTerm = programCourse.RecommendedTerm,
//         CourseCode = programCourse.Course.Code,
//         CourseTitle = programCourse.Course.Title
//     });

// foreach (var row in q07)
// {
//     Console.WriteLine($"{row.RecommendedTerm} | {row.CourseCode} | {row.CourseTitle}");
// }

// // Q08
// Console.WriteLine("\n=== Q08 ===");
// Console.WriteLine("Section | Role | Email");

// var busiestSpring2026Section = db.SectionList
//     .Where(section => section.Term.TermCode == "2026-SPRING")
//     .OrderByDescending(section => db.EnrollmentList.Count(enrollment => enrollment.SectionId == section.Id))
//     .First();

// var sectionInstructors = db.SectionInstructorList
//     .Where(sectionInstructor => sectionInstructor.SectionId == busiestSpring2026Section.Id)
//     .Select(sectionInstructor => new
//     {
//         Section = busiestSpring2026Section.SectionCode,
//         Role = "Instructor",
//         Email = sectionInstructor.Instructor.User.Email
//     });

// var enrolledStudents = db.EnrollmentList
//     .Where(enrollment => enrollment.SectionId == busiestSpring2026Section.Id)
//     .Select(enrollment => new
//     {
//         Section = busiestSpring2026Section.SectionCode,
//         Role = "Student",
//         Email = enrollment.Student.User.Email
//     });

// var q08 = sectionInstructors
//     .UnionBy(enrolledStudents, recipient => recipient.Email, StringComparer.OrdinalIgnoreCase);

// foreach (var row in q08)
// {
//     Console.WriteLine($"{row.Section} | {row.Role} | {row.Email}");
// }

// // Q09
// Console.WriteLine("\n=== Q09 ===");
// Console.WriteLine("Student Number | Enrolled Course | Missing Prerequisite | Minimum Grade");

// var csStudentIds = db.ProgramMembershipList
//     .Where(membership => membership.IsActive
//                       && !membership.IsDeleted
//                       && membership.Program != null
//                       && (membership.Program.Code.StartsWith("CS", StringComparison.OrdinalIgnoreCase)
//                           || string.Equals(membership.Program.Department?.Code, "CS", StringComparison.OrdinalIgnoreCase)))
//     .Select(membership => membership.StudentId)
//     .ToHashSet();

// var bestScoreByStudentCourse = db.EnrollmentList
//     .Where(enrollment => enrollment.FinalScore.HasValue
//                       && enrollment.Section != null
//                       && enrollment.EnrollmentStatus?.Code is not ("DROPPED" or "WITHDRAWN" or "CANCELLED"))
//     .ToLookup(
//         enrollment => (StudentId: enrollment.StudentId, CourseId: enrollment.Section.CourseId),
//         enrollment => enrollment.FinalScore!.Value);

// var prerequisitesByCourse = db.CoursePrerequisiteList
//     .Where(prerequisite => prerequisite.PrerequisiteCourse != null)
//     .ToLookup(prerequisite => prerequisite.CourseId);

// var q09 = db.EnrollmentList
//     .Where(enrollment => enrollment.Section != null
//                       && enrollment.Section.Term != null
//                       && enrollment.Section.Course != null
//                       && enrollment.Student != null
//                       && enrollment.Section.Term.TermCode == "2026-SPRING"
//                       && csStudentIds.Contains(enrollment.StudentId)
//                       && enrollment.EnrollmentStatus?.Code is not ("DROPPED" or "WITHDRAWN" or "CANCELLED"))
//     .SelectMany(enrollment =>
//     {
//         var prerequisites = prerequisitesByCourse[enrollment.Section.CourseId];

//         return prerequisites
//             .Where(prerequisite =>
//             {
//                 var scores = bestScoreByStudentCourse[(enrollment.StudentId, prerequisite.PrerequisiteCourseId)];
//                 var maxScore = scores.Any() ? scores.Max() : (decimal?)null;
//                 return !maxScore.HasValue || maxScore.Value < prerequisite.MinimumGradePercent;
//             })
//             .Select(prerequisite => new
//             {
//                 StudentNumber = enrollment.Student.StudentNumber,
//                 EnrolledCourse = enrollment.Section.Course.Code,
//                 MissingPrerequisite = prerequisite.PrerequisiteCourse.Code,
//                 MinimumGrade = prerequisite.MinimumGradePercent
//             });
//     })
//     .DistinctBy(row => new { row.StudentNumber, row.EnrolledCourse, row.MissingPrerequisite, row.MinimumGrade })
//     .OrderBy(row => row.StudentNumber)
//     .ThenBy(row => row.EnrolledCourse)
//     .ThenBy(row => row.MissingPrerequisite);

// foreach (var row in q09)
// {
//     Console.WriteLine($"{row.StudentNumber} | {row.EnrolledCourse} | {row.MissingPrerequisite} | {row.MinimumGrade:0.##}");
// }

// // Q10
// Console.WriteLine("\n=== Q10 ===");
// Console.WriteLine("Section | Course Code | Capacity | Enrolled | Over By");

// var spring2026SectionsById = db.SectionList
//     .Where(section => section.Term.TermCode == "2026-SPRING")
//     .ToDictionary(section => section.Id);

// var capacityCountsBySectionId = db.EnrollmentList
//     .Where(enrollment => spring2026SectionsById.ContainsKey(enrollment.SectionId)
//                       && enrollment.EnrollmentStatus.CountsTowardCapacity)
//     .GroupBy(enrollment => enrollment.SectionId)
//     .ToDictionary(sectionGroup => sectionGroup.Key, sectionGroup => sectionGroup.Count());

// var q10 = spring2026SectionsById.Values
//     .Select(section => new
//     {
//         SectionCode = section.SectionCode,
//         CourseCode = section.Course.Code,
//         Capacity = (int)section.Capacity,
//         Enrolled = capacityCountsBySectionId.GetValueOrDefault(section.Id, 0)
//     })
//     .Where(row => row.Enrolled > row.Capacity)
//     .Select(row => new
//     {
//         row.SectionCode,
//         row.CourseCode,
//         row.Capacity,
//         row.Enrolled,
//         OverBy = row.Enrolled - row.Capacity
//     })
//     .OrderByDescending(row => row.OverBy)
//     .ThenBy(row => row.SectionCode);

// foreach (var row in q10)
// {
//     Console.WriteLine($"{row.SectionCode} | {row.CourseCode} | {row.Capacity} | {row.Enrolled} | {row.OverBy}");
// }

// // Q11
// Console.WriteLine("\n=== Q11 ===");
// Console.WriteLine("Grade | Students | Percent");

// var csSpring2025Grades = db.EnrollmentList
//     .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
//                       && enrollment.Section.Course.Department.Code == "CS"
//                       && !string.IsNullOrWhiteSpace(enrollment.FinalGrade))
//     .Select(enrollment => enrollment.FinalGrade!.Trim())
//     .ToList();

// var totalStudents = csSpring2025Grades.Count;

// var q11 = csSpring2025Grades
//     .CountBy(grade => grade)
//     .Select(entry => new
//     {
//         Grade = entry.Key,
//         Students = entry.Value,
//         Percent = totalStudents == 0 ? 0.0 : (entry.Value * 100.0) / totalStudents
//     })
//     .OrderBy(row => row.Grade);

// foreach (var row in q11)
// {
//     Console.WriteLine($"{row.Grade} | {row.Students} | {row.Percent:0.0}%");
// }

// // Q12
// Console.WriteLine("\n=== Q12 ===");
// Console.WriteLine("Program Code | Study Path");

// var q12 = db.ProgramList
//     .Where(program => program.IsActive && !program.IsDeleted)
//     .OrderBy(program => program.Code)
//     .Select(program =>
//     {
//         var topFiveCourseCodes = program.ProgramCourses
//             .Where(programCourse => programCourse.IsRequired)
//             .OrderBy(programCourse => programCourse.RecommendedTerm ?? byte.MaxValue)
//             .ThenBy(programCourse => programCourse.Course.Code)
//             .Take(5)
//             .Select(programCourse => programCourse.Course.Code)
//             .ToList();

//         var studyPath = topFiveCourseCodes.Count == 0
//             ? string.Empty
//             : topFiveCourseCodes
//                 .Skip(1)
//                 .Aggregate(
//                     topFiveCourseCodes[0],
//                     (currentPath, courseCode) => $"{currentPath} → {courseCode}");

//         return new
//         {
//             ProgramCode = program.Code,
//             StudyPath = studyPath
//         };
//     });

// foreach (var row in q12)
// {
//     Console.WriteLine($"{row.ProgramCode} | {row.StudyPath}");
// }

// // Q13
// Console.WriteLine("\n=== Q13 ===");
// Console.WriteLine("Course Code | Busiest Section | Students | Quietest Section | Students");

// var enrollmentCountsBySectionId = db.EnrollmentList
//     .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
//                       && enrollment.Section.Course.Department.Code == "CS")
//     .GroupBy(enrollment => enrollment.SectionId)
//     .ToDictionary(sectionGroup => sectionGroup.Key, sectionGroup => sectionGroup.Count());

// var q13 = db.SectionList
//     .Where(section => section.Term.TermCode == "2026-SPRING"
//                    && section.Course.Department.Code == "CS")
//     .Select(section => new
//     {
//         CourseCode = section.Course.Code,
//         SectionCode = section.SectionCode,
//         StudentCount = enrollmentCountsBySectionId.GetValueOrDefault(section.Id, 0)
//     })
//     .GroupBy(sectionSummary => sectionSummary.CourseCode)
//     .Where(courseGroup => courseGroup.Count() > 1)
//     .Select(courseGroup =>
//     {
//         var busiestSection = courseGroup.MaxBy(sectionSummary => sectionSummary.StudentCount)!;
//         var quietestSection = courseGroup.MinBy(sectionSummary => sectionSummary.StudentCount)!;

//         return new
//         {
//             CourseCode = courseGroup.Key,
//             BusiestSection = busiestSection.SectionCode,
//             BusiestStudents = busiestSection.StudentCount,
//             QuietestSection = quietestSection.SectionCode,
//             QuietestStudents = quietestSection.StudentCount
//         };
//     })
//     .OrderBy(row => row.CourseCode);

// foreach (var row in q13)
// {
//     Console.WriteLine($"{row.CourseCode} | {row.BusiestSection} | {row.BusiestStudents} | {row.QuietestSection} | {row.QuietestStudents}");
// }

// // Q14
// Console.WriteLine("\n=== Q14 ===");
// Console.WriteLine("Hall | Seats Used | First Student | Last Student");

// var enrolledCs101Students = db.EnrollmentList
//     .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
//                       && enrollment.Section.Course.Code == "CS101"
//                       && enrollment.EnrollmentStatus.Code == "ENROLLED")
//     .Select(enrollment => enrollment.Student)
//     .DistinctBy(student => student.Id)
//     .OrderBy(student => student.User.LastName)
//     .ThenBy(student => student.User.FirstName)
//     .ThenBy(student => student.StudentNumber)
//     .ToList();

// var q14 = enrolledCs101Students
//     .Chunk(40)
//     .Select((hallStudents, hallIndex) => new
//     {
//         Hall = $"Hall {hallIndex + 1}",
//         SeatsUsed = hallStudents.Length,
//         FirstStudent = hallStudents.First().StudentNumber,
//         LastStudent = hallStudents.Last().StudentNumber
//     });

// foreach (var row in q14)
// {
//     Console.WriteLine($"{row.Hall} | {row.SeatsUsed} | {row.FirstStudent} | {row.LastStudent}");
// }

// // Q15
// Console.WriteLine("\n=== Q15 ===");
// Console.WriteLine("Rank | Student Number | Student Name | GPA");

// var rankedStudents = db.StudentList
//     .OrderByDescending(student => student.CurrentGpa)
//     .ThenBy(student => student.StudentNumber)
//     .Index()
//     .Select(entry => new
//     {
//         Rank = entry.Index + 1,
//         StudentNumber = entry.Item.StudentNumber,
//         StudentName = $"{entry.Item.User.FirstName} {entry.Item.User.LastName}",
//         Gpa = entry.Item.CurrentGpa
//     })
//     .ToList();

// const int pageSize = 10;
// const int targetPage = 3;

// var pageThreeRows = rankedStudents
//     .Skip((targetPage - 1) * pageSize)
//     .Take(pageSize);

// foreach (var row in pageThreeRows)
// {
//     Console.WriteLine($"{row.Rank} | {row.StudentNumber} | {row.StudentName} | {row.Gpa:0.00}");
// }

// var rankHundredStudent = rankedStudents.ElementAtOrDefault(99);
// if (rankHundredStudent is not null)
// {
//     Console.WriteLine($"{rankHundredStudent.Rank} | {rankHundredStudent.StudentNumber} | {rankHundredStudent.StudentName} | {rankHundredStudent.Gpa:0.00}");
// }

// // Q16
// Console.WriteLine("\n=== Q16 ===");
// Console.WriteLine("Course Code | Term | Average Score | Change");

// var gradedEnrollments = db.EnrollmentList
//     .Where(enrollment => enrollment.FinalScore.HasValue)
//     .ToList();

// var mostGradedCourseGroup = gradedEnrollments
//     .GroupBy(enrollment => enrollment.Section.CourseId)
//     .MaxBy(courseGroup => courseGroup.Count());

// if (mostGradedCourseGroup is not null)
// {
//     var courseCode = mostGradedCourseGroup.First().Section.Course.Code;

//     var termAverages = mostGradedCourseGroup
//         .GroupBy(enrollment => new
//         {
//             enrollment.Section.TermId,
//             enrollment.Section.Term.TermCode,
//             enrollment.Section.Term.StartDate
//         })
//         .OrderBy(termGroup => termGroup.Key.StartDate)
//         .ThenBy(termGroup => termGroup.Key.TermCode)
//         .Select(termGroup => new
//         {
//             TermCode = termGroup.Key.TermCode,
//             AverageScore = termGroup.Average(enrollment => enrollment.FinalScore!.Value)
//         })
//         .ToList();

//     var lastFourTerms = termAverages.TakeLast(4).ToList();

//     var previousScoresForLastFour = termAverages
//         .Take(Math.Max(0, termAverages.Count - 1))
//         .TakeLast(lastFourTerms.Count)
//         .Select(term => (decimal?)term.AverageScore)
//         .ToList();

//     while (previousScoresForLastFour.Count < lastFourTerms.Count)
//     {
//         previousScoresForLastFour.Insert(0, null);
//     }

//     var q16 = lastFourTerms
//         .Zip(
//             previousScoresForLastFour,
//             (currentTerm, previousScore) => new
//             {
//                 CourseCode = courseCode,
//                 Term = currentTerm.TermCode,
//                 AverageScore = currentTerm.AverageScore,
//                 Change = previousScore.HasValue
//                     ? currentTerm.AverageScore - previousScore.Value
//                     : (decimal?)null
//             })
//         .Where(row => row.Change.HasValue);

//     foreach (var row in q16)
//     {
//         var changeText = $"{row.Change!.Value:+0.00;-0.00;0.00}";
//         Console.WriteLine($"{row.CourseCode} | {row.Term} | {row.AverageScore:0.00} | {changeText}");
//     }
// }

// // Q17
// Console.WriteLine("\n=== Q17 ===");
// Console.WriteLine("Student Number | Student Name | Open Invoices | Remaining (EGP)");

// var walletStudentIds = db.PaymentList
//     .Where(payment => payment.PaymentMethod != null
//                    && payment.PaymentMethod.Code == "WALLET"
//                    && payment.Status == 2)
//     .Select(payment => payment.Invoice.StudentId)
//     .ToHashSet();

// var q17 = db.InvoiceList
//     .Where(invoice => walletStudentIds.Contains(invoice.StudentId)
//                    && invoice.TotalAmount > invoice.PaidAmount)
//     .GroupBy(invoice => invoice.StudentId)
//     .Select(studentInvoices =>
//     {
//         var student = studentInvoices.First().Student;

//         return new
//         {
//             StudentNumber = student.StudentNumber,
//             StudentName = $"{student.User.FirstName} {student.User.LastName}",
//             OpenInvoices = studentInvoices.Count(),
//             RemainingEgp = studentInvoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
//         };
//     })
//     .OrderByDescending(row => row.RemainingEgp)
//     .ThenBy(row => row.StudentNumber);

// foreach (var row in q17)
// {
//     Console.WriteLine($"{row.StudentNumber} | {row.StudentName} | {row.OpenInvoices} | {row.RemainingEgp:N0}");
// }

// // Q18
// Console.WriteLine("\n=== Q18 ===");
// Console.WriteLine("Student Number | Course Code | Status | Enrolled On");

// var latestEnrollmentsPerStudent = db.EnrollmentList
//     .OrderByDescending(enrollment => enrollment.EnrolledAtUtc)
//     .ThenByDescending(enrollment => enrollment.Id)
//     .DistinctBy(enrollment => enrollment.StudentId)
//     .Where(enrollment => enrollment.EnrollmentStatus.Code is "DROPPED" or "WITHDRAWN"
//                       || enrollment.EnrollmentStatus.Name is "Dropped" or "Withdrawn")
//     .OrderBy(enrollment => enrollment.Student.StudentNumber)
//     .Select(enrollment => new
//     {
//         StudentNumber = enrollment.Student.StudentNumber,
//         CourseCode = enrollment.Section.Course.Code,
//         Status = enrollment.EnrollmentStatus.Name,
//         EnrolledOn = enrollment.EnrolledAtUtc.ToString("yyyy-MM-dd")
//     });

// foreach (var row in latestEnrollmentsPerStudent)
// {
//     Console.WriteLine($"{row.StudentNumber} | {row.CourseCode} | {row.Status} | {row.EnrolledOn}");
// }

// // Q19
// Console.WriteLine("\n=== Q19 ===");
// Console.WriteLine("Question Id | Prompt (first 30 chars) | Answers | Correct");

// var questionById = db.QuestionList
//     .ToDictionary(question => question.Id);

// var correctChoiceIds = db.QuestionChoiceList
//     .Where(choice => choice.IsCorrect)
//     .Select(choice => choice.Id)
//     .ToHashSet();

// var mcqQuestionIds = db.QuestionList
//     .Where(question =>
//     {
//         var typeProp = question.GetType().GetProperty("QuestionType")
//                        ?? question.GetType().GetProperty("Type");
//         var typeValue = typeProp?.GetValue(question)?.ToString();
//         return string.Equals(typeValue, "MCQ", StringComparison.OrdinalIgnoreCase)
//                || string.Equals(typeValue, "MultipleChoice", StringComparison.OrdinalIgnoreCase);
//     })
//     .Select(question => question.Id)
//     .ToHashSet();

// var questionStats = db.AttemptAnswerList
//     .Where(attemptAnswer => mcqQuestionIds.Count == 0 || mcqQuestionIds.Contains(attemptAnswer.QuestionId))
//     .GroupBy(attemptAnswer => attemptAnswer.QuestionId)
//     .Where(answerGroup => answerGroup.Count() >= 50)
//     .Select(answerGroup =>
//     {
//         var totalAnswers = answerGroup.Count();
//         var correctAnswers = answerGroup.Count(attemptAnswer =>
//             attemptAnswer.SelectedChoiceId.HasValue &&
//             correctChoiceIds.Contains(attemptAnswer.SelectedChoiceId.Value));

//         var correctPercent = totalAnswers == 0 ? 0.0 : (correctAnswers * 100.0) / totalAnswers;

//         questionById.TryGetValue(answerGroup.Key, out var question);
//         var promptText = question?.Prompt ?? string.Empty;
//         var shortPrompt = promptText.Length <= 30 ? promptText : promptText[..30] + "...";

//         return new
//         {
//             QuestionId = answerGroup.Key,
//             Prompt = shortPrompt,
//             Answers = totalAnswers,
//             CorrectPercent = correctPercent
//         };
//     })
//     .OrderBy(row => row.CorrectPercent)
//     .ThenByDescending(row => row.Answers)
//     .ThenBy(row => row.QuestionId)
//     .Take(10);

// foreach (var row in questionStats)
// {
//     Console.WriteLine($"{row.QuestionId} | {row.Prompt} | {row.Answers} | {row.CorrectPercent:0.0}%");
// }

// // Q20
// Console.WriteLine("\n=== Q20 ===");
// Console.WriteLine("Program Code | Student Number | Student Name | First-Term Courses");

// var activeProgramMemberships = db.ProgramMembershipList
//     .Where(membership => membership.IsActive && !membership.IsDeleted)
//     .ToList();

// var firstTermRequiredCoursesByProgram = db.ProgramCourseList
//     .Where(programCourse => programCourse.IsRequired && programCourse.RecommendedTerm == 1)
//     .GroupBy(programCourse => programCourse.ProgramId)
//     .ToDictionary(programGroup => programGroup.Key, programGroup => programGroup.ToList());

// var enrollmentsByStudent = db.EnrollmentList
//     .Where(enrollment => enrollment.FinalScore.HasValue)
//     .GroupBy(enrollment => enrollment.StudentId)
//     .ToDictionary(studentGroup => studentGroup.Key, studentGroup => studentGroup.ToList());

// var q20 = activeProgramMemberships
//     .Where(membership =>
//     {
//         if (!firstTermRequiredCoursesByProgram.TryGetValue(membership.ProgramId, out var requiredCourses)
//             || requiredCourses.Count == 0)
//         {
//             return false;
//         }

//         if (!enrollmentsByStudent.TryGetValue(membership.StudentId, out var studentEnrollments))
//         {
//             return false;
//         }

//         return requiredCourses.All(requiredCourse =>
//             studentEnrollments.Any(enrollment =>
//                 enrollment.Section.CourseId == requiredCourse.CourseId &&
//                 enrollment.FinalScore!.Value >= requiredCourse.Course.PassingScore));
//     })
//     .Select(membership =>
//     {
//         var student = membership.Student;
//         var firstTermCount = firstTermRequiredCoursesByProgram[membership.ProgramId].Count;

//         return new
//         {
//             ProgramCode = membership.Program.Code,
//             StudentNumber = student.StudentNumber,
//             StudentName = $"{student.User.FirstName} {student.User.LastName}",
//             FirstTermCourses = firstTermCount
//         };
//     })
//     .OrderBy(row => row.ProgramCode)
//     .ThenBy(row => row.StudentNumber);

// foreach (var row in q20)
// {
//     Console.WriteLine($"{row.ProgramCode} | {row.StudentNumber} | {row.StudentName} | {row.FirstTermCourses}");
// }