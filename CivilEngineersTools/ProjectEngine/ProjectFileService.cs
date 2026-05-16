using System;
using System.IO;
using System.Text;
using System.Linq;
using Newtonsoft.Json;
using CivilEngineersTools.Model;
using CivilEngineersTools.Models;
using System.Xml;

namespace CivilEngineersTools.Services
{
    public static class ProjectFileService
    {
        // Сохранить данные в файл и привязать к проекту
        public static void SaveDataToProject<T>(int projectId, T data, string docType, int fileTypeId)
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented);
                byte[] fileData = Encoding.UTF8.GetBytes(json);

                // Удаляем старый файл этого типа
                var oldFileLink = context.СписокФайлов
                    .FirstOrDefault(f => f.Код_проекта == projectId && f.Файл.Код_типа == fileTypeId);

                if (oldFileLink != null)
                {
                    context.Файл.Remove(oldFileLink.Файл);
                    context.СписокФайлов.Remove(oldFileLink);
                }

                int maxFileId = context.Файл.Any() ? context.Файл.Max(f => f.Код) : 0;
                var file = new Файл
                {
                    Код = maxFileId + 1,
                    Название = $"{docType}_{DateTime.Now:yyyyMMdd_HHmmss}",
                    Код_типа = fileTypeId,
                    Номер_пользователя = currentUser.Номер,
                    Дата_создания = DateTime.Now,
                    Расширение = "json",
                    Данные = fileData
                };
                context.Файл.Add(file);

                int maxLinkId = context.СписокФайлов.Any() ? context.СписокФайлов.Max(l => l.Код) : 0;
                var link = new СписокФайлов
                {
                    Код = maxLinkId + 1,
                    Код_проекта = projectId,
                    Код_файла = file.Код,
                    Дата_добавления = DateTime.Now
                };
                context.СписокФайлов.Add(link);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения {docType}: {ex.Message}");
            }
        }

        // Загрузить данные из последнего файла проекта
        public static T LoadDataFromProject<T>(int projectId, int fileTypeId)
        {
            try
            {
                var context = DatabaseContext.GetContext();

                var fileLink = context.СписокФайлов
                    .Include("Файл")
                    .Where(f => f.Код_проекта == projectId && f.Файл.Код_типа == fileTypeId)
                    .OrderByDescending(f => f.Дата_добавления)
                    .FirstOrDefault();

                if (fileLink?.Файл?.Данные != null)
                {
                    string json = System.Text.Encoding.UTF8.GetString(fileLink.Файл.Данные);
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
                }
            }
            catch { }

            return Activator.CreateInstance<T>();
        }
    }
}