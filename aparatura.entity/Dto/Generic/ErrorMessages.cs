using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.entity.Dto.Generic
{
    public static class ErrorMessages
    {
        public static string InvalidName(string value) => $"{value} adı düzgün deyil.";
        public const string InvalidEmail = "E-poçt ünvanı düzgün formatda deyil.";

        public static string MinLength(string field, int length)
            => $"{field} ən azı {length} simvoldan ibarət olmalıdır.";
        public const string InvalidEmailOrPassword = "Email və ya şifrə yanlışdır.";
        public const string UnauthorizedAccess = "Bu səhifəyə giriş icazəniz yoxdur.";
        public static string UserNotFound(string username) => $"{username} istifadəçi tapılmadı.";
        public static string SystemConfigurationInvalid(string message)
            => $"'{message}' üçün bağlantı məlumatları tapılmadı.";
        public static string NonNegative(string fieldName)
     => $"{fieldName} 0 və ya ondan böyük olmalıdır.";
        public static string InvalidFormat(string fieldName)
       => $"{fieldName} düzgün formatda deyil.";

        public static string InvalidValue(string fieldName)
            => $"{fieldName} etibarlı deyil.";
        public static string NotFound(string entityName)
            => $"{entityName} tapılmadı.";

        public static string InvalidIdFormat
            => "Id düzgün formatda deyil.";

        public static string Required(string fieldName)
            => $"{fieldName} boş ola bilməz.";

        public static string AlreadyExists(string entityName)
            => $"{entityName} artıq mövcuddur.";

        public static string MaxLength(string fieldName, int maxLength)
            => $"{fieldName} maksimum {maxLength} simvol ola bilər.";

        public static string InvalidFileType(string fileTypes)
            => $"Yalnız {fileTypes} formatları qəbul edilir.";

        public static string MaxFileSize(int sizeMb)
            => $"Faylın ölçüsü maksimum {sizeMb} MB ola bilər.";

        public static string FileRequired
            => "Fayl seçilməlidir.";

        public static string InvalidEnumValue(string value) => $"{value} üçün daxil edilən dəyər etibarlı deyil.";

        public static string UrlFormat = "Dəyər ya etibarlı URL, ya da 'i#' ilə başlayan icon adı olmalıdır.";
        public static string InvalidFileType(string[] fileTypes)
            => $"Yalnız {fileTypes} formatları qəbul edilir.";


        public const int I150Size=150;
        public const int I200Size=200;

        public const int titleSize = 100;
        public const int descSize = 500;
        public const int I1000 = 1000;
    }
}
