using BeeFocus.Shared.Kernel;
using BeeFocus.Subjects.Domain.Enums;

namespace BeeFocus.Subjects.Domain.Entities
{
    public class Subject : BaseEntity
    {
        public string Name { get; private set; }
        public ExamCategory Category { get; private set; }
        public string Fields { get; private set; }

        private Subject() { }

        public Subject(string name, ExamCategory category, params StudyField[] fields)
        {
            Name = name;
            Category = category;
            Fields = string.Join(",", fields);
        }

        public StudyField[] GetFields()
        {
            return Fields
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(f => Enum.Parse<StudyField>(f))
                .ToArray();
        }
    }
}