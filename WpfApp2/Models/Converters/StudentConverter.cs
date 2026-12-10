using System.Windows.Documents;
using WpfApp2.Models.Domains;

namespace WpfApp2.Models.Converters;



public static class StudentConverter 
{
    public static StudentWrapper ToWrapper(this Student model)
    {
        return new StudentWrapper
        {
            Id = model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Comments = model.Comments,
            Activities =  model.Activities,
            GroupId = model.GroupId,
            Group = new GroupWrapper
            {
                Id = model.Group.Id,
                Name = model.Group.Name
            },
            Math = string.Join(", ", model.Ratings.Where(y => y.SubjectId == (int)Subject.Math).Select(y => y.Rate)),
            Physics = string.Join(", ", model.Ratings.Where(y => y.SubjectId == (int)Subject.Physics).Select(y => y.Rate)),
            PolishLang = string.Join(", ", model.Ratings.Where(y => y.SubjectId == (int)Subject.PolishLang).Select(y => y.Rate)),
            ForeignLang = string.Join(", ", model.Ratings.Where(y => y.SubjectId == (int)Subject.ForeignLang).Select(y => y.Rate)),
            Technology = string.Join(", ", model.Ratings.Where(y => y.SubjectId == (int)Subject.Technology).Select(y => y.Rate))
            
        };
    }

    public static Student ToDao(this StudentWrapper model)
    {
        return new Student
        {
            Id = model.Id,
            FirstName = model.FirstName,
            LastName = model.LastName,
            GroupId = model.GroupId,
            Comments = model.Comments,
            Activities = model.Activities,
        };
    }

    private static void AddRatingns(List<Rating> ratings, string? text, Subject subject)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;
        foreach (var rating in ratings)
        {
            
        }
    }

    public static List<Rating> ToRatingDao(this StudentWrapper model)
    {
        var ratings = new List<Rating>();
        if (!string.IsNullOrWhiteSpace(model.Math))
        {
            model.Math.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList().ForEach(x =>
            {
                if (int.TryParse(x, out var rate))
                {
                    ratings.Add(new Rating
                    {
                        Rate = rate,
                        StudentId = model.Id,
                        SubjectId = (int)Subject.Math
                    });
                }
            });
        }
        if (!string.IsNullOrWhiteSpace(model.Physics))
        {
            model.Physics.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList().ForEach(x =>
            {
                if (int.TryParse(x, out var rate))
                {
                    ratings.Add(new Rating
                    {
                        Rate = rate,
                        StudentId = model.Id,
                        SubjectId = (int)Subject.Physics
                    });
                }
            });
        }
        if (!string.IsNullOrWhiteSpace(model.PolishLang))
        {
            model.PolishLang.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList().ForEach(x =>
            {
                if (int.TryParse(x, out var rate))
                {
                    ratings.Add(new Rating
                    {
                        Rate = rate,
                        StudentId = model.Id,
                        SubjectId = (int)Subject.PolishLang
                    });
                }
            });
        }
        if (!string.IsNullOrWhiteSpace(model.ForeignLang))
        {
            model.ForeignLang.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList().ForEach(x =>
            {
                if (int.TryParse(x, out var rate))
                {
                    ratings.Add(new Rating
                    {
                        Rate = rate,
                        StudentId = model.Id,
                        SubjectId = (int)Subject.ForeignLang
                    });
                }
            });
        }
        if (!string.IsNullOrWhiteSpace(model.Technology))
        {
            model.Technology.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList().ForEach(x =>
            {
                if (int.TryParse(x, out var rate))
                {
                    ratings.Add(new Rating
                    {
                        Rate = rate,
                        StudentId = model.Id,
                        SubjectId = (int)Subject.Technology
                    });
                }
            });
        }
        return ratings;
    }
}