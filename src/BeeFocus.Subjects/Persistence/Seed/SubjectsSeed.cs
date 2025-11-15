using BeeFocus.Subjects.Domain.Entities;
using BeeFocus.Subjects.Domain.Enums;

namespace BeeFocus.Subjects.Persistence.Seed;

public static class SubjectsSeed
{
    public static List<Subject> GetSubjects()
    {
        return new List<Subject>
        {
            // TYT Dersleri
            new Subject("Türkçe", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Matematik", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Tarih", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Coğrafya", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Felsefe", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Din Kültürü ve Ahlak Bilgisi", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Fizik", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Kimya", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),
            new Subject("Biyoloji", ExamCategory.TYT, StudyField.Sayisal, StudyField.EsitAgirlik, StudyField.Sozel, StudyField.Dil),

            new Subject("Matematik", ExamCategory.AYT, StudyField.Sayisal, StudyField.EsitAgirlik),
            new Subject("Fizik", ExamCategory.AYT, StudyField.Sayisal),
            new Subject("Kimya", ExamCategory.AYT, StudyField.Sayisal),
            new Subject("Biyoloji", ExamCategory.AYT, StudyField.Sayisal),
            new Subject("Türk Dili ve Edebiyatı", ExamCategory.AYT, StudyField.EsitAgirlik, StudyField.Sozel),
            new Subject("Tarih-1", ExamCategory.AYT, StudyField.EsitAgirlik, StudyField.Sozel),
            new Subject("Coğrafya-1", ExamCategory.AYT, StudyField.EsitAgirlik, StudyField.Sozel),
            new Subject("Tarih-2", ExamCategory.AYT, StudyField.Sozel),
            new Subject("Coğrafya-2", ExamCategory.AYT, StudyField.Sozel),
            new Subject("Felsefe Grubu", ExamCategory.AYT, StudyField.Sozel),
            new Subject("Din Kültürü ve Ahlak Bilgisi", ExamCategory.AYT, StudyField.Sozel),
            
            // YDT Dersleri
            new Subject("Almanca", ExamCategory.YDT, StudyField.Dil),
            new Subject("İngilizce", ExamCategory.YDT, StudyField.Dil),
            new Subject("Rusça", ExamCategory.YDT, StudyField.Dil),
            new Subject("Arapça", ExamCategory.YDT, StudyField.Dil),
            new Subject("Fransızca", ExamCategory.YDT, StudyField.Dil),

        };
    }
}