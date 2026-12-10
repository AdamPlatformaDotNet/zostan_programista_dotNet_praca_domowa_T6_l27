using Microsoft.EntityFrameworkCore;
using WpfApp2.Data;
using WpfApp2.Models;
using WpfApp2.Models.Domains;
using WpfApp2.Models.Converters;

namespace WpfApp2;

public class Repository
{
    public List<Group> GetGroups()
    {
        using (var context = new AppDbContext())
        {
            return context.Groups.ToList();
        }
    }

    public void AddStudent(StudentWrapper studentWrapper)
    {
        // var student = studentWrapper.ToDao();
        // var ratings = studentWrapper.ToRatingDao();
        // using (var context = new AppDbContext())
        // {
        //     ratings.ForEach(x =>
        //     {
        //         student.Ratings.Add(x);
        //     });
        //     context.Students.Add(student);
        //     context.SaveChanges();
        // }
        var student = studentWrapper.ToDao();
        var ratings = studentWrapper.ToRatingDao();

        foreach (var rating in ratings)
            student.Ratings.Add(rating);

        using var context = new AppDbContext();
        context.Students.Add(student);
        context.SaveChanges();
    }

    public void UpdateStudent(StudentWrapper studentWrapper)
    {
        var student = studentWrapper.ToDao();
        var ratings = studentWrapper.ToRatingDao();
        using (var context = new AppDbContext())
        {
            UpdateStudentProps(context, student);
            var studentRatings = GetStudentRatings(context, student);
            UpdateRate(student, ratings, context, studentRatings, Subject.Math);
            UpdateRate(student, ratings, context, studentRatings, Subject.Technology);
            UpdateRate(student, ratings, context, studentRatings, Subject.ForeignLang);
            UpdateRate(student, ratings, context, studentRatings, Subject.PolishLang);
            UpdateRate(student, ratings, context, studentRatings, Subject.Physics);
            
            context.SaveChanges();
        }
    }

    private static List<Rating> GetStudentRatings(AppDbContext ctx, Student student)
    {
        return ctx.Ratings.Where(x => x.StudentId == student.Id).ToList();
    }

    private void UpdateStudentProps(AppDbContext context, Student student)
    {
        
        var studentToUpdate = context.Students.Find(student.Id);
        studentToUpdate.Activities = student.Activities;
        studentToUpdate.Comments = student.Comments ?? string.Empty;
        studentToUpdate.FirstName = student.FirstName;
        studentToUpdate.LastName = student.LastName;
        studentToUpdate.GroupId = student.GroupId;
    }

    private static void UpdateRate(Student student, List<Rating> ratings, AppDbContext context, List<Rating> studentRatings, Subject subject)
    {
        var subRatings = studentRatings.Where(x => x.SubjectId == (int)subject).Select(x => x.Rate).ToList();
        var newSubRatings = ratings.Where(x => x.SubjectId == (int)subject).Select(x => x.Rate).ToList();
        var subRatingsToDelete = subRatings.Except(newSubRatings).ToList();
        var subRatingsToAdd = newSubRatings.Except(subRatings).ToList();
        subRatingsToDelete.ForEach(x =>
        {
            var ratingToDelete = context.Ratings.First(y => y.Rate == x && y.StudentId == student.Id && y.SubjectId == (int)subject);
            context.Ratings.Remove(ratingToDelete);
        });
        subRatingsToAdd.ForEach(x =>
        {
            var ratingToAdd = new Rating
            {
                Rate = x,
                StudentId = student.Id,
                SubjectId = (int)subject
            };
            context.Ratings.Add(ratingToAdd);
        });
    }

    public void DeleteStudent(int studentId)
    {
        using (var context = new AppDbContext())
        {
            var student = context.Students.Find(studentId);
            context.Students.Remove(student);
            context.SaveChanges();
        }
    }

    public List<StudentWrapper> GetStudents(int groupId)
    {
        using (var ctx = new AppDbContext())
        {
            var students = ctx
                .Students
                .Include(x => x.Group)
                .Include(x => x.Ratings)
                .AsQueryable();

            if (groupId != 0)
            {
                students = students.Where(x => x.GroupId == groupId);
            }

            return students.ToList().Select(x => x.ToWrapper()).ToList();
        }
    }
}