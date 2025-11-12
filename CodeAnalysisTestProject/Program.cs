using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CodeAnalysisTestProject
{
    /// <summary>
    /// Представляет модель пользователя в системе.
    /// Содержит базовую информацию о пользователе.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Сервис для управления пользователями.
    /// Предоставляет методы для получения, поиска и изменения данных пользователей.
    /// </summary>
    public class UserService
    {
        /// <summary>
        /// Находит пользователя по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Целочисленный идентификатор пользователя.</param>
        /// <returns>
        /// Объект пользователя (User) или null, если пользователь с таким ID не найден.
        /// </returns>
        public User GetUserById(int id)
        {
            // Имитация поиска в базе данных
            if (id > 0)
            {
                return new User { Id = id, Username = "TestUser", IsActive = true };
            }
            return null;
        }

        /// <summary>
        /// Асинхронно деактивирует пользователя, делая его неактивным в системе.
        /// </summary>
        /// <param name="userId">ID пользователя, которого нужно деактивировать.</param>
        /// <returns>
        /// Возвращает Task, который завершится со значением true в случае успеха
        /// и false в случае, если пользователь не найден.
        /// </returns>
        public async Task<bool> DeactivateUserAsync(int userId)
        {
            Console.WriteLine($"Поиск пользователя {userId}...");
            await Task.Delay(50); // Имитация асинхронной операции
            Console.WriteLine("Пользователь деактивирован.");
            return true;
        }

        /// <summary>
        /// Выполняет поиск пользователей по заданным критериям.
        /// </summary>
        /// <param name="query">Поисковый запрос (например, часть имени пользователя).</param>
        /// <param name="includeInactive">Флаг, указывающий, включать ли в результат неактивных пользователей.</param>
        /// <returns>
        /// Список (List) найденных пользователей, соответствуюших критериям.
        /// </returns>
        public List<User> SearchUsers(string query, bool includeInactive)
        {
            var results = new List<User>
            {
                new User { Id = 1, Username = "admin", IsActive = true },
                new User { Id = 2, Username = "manager", IsActive = includeInactive }
            };
            return results;
        }

        /// <summary>
        /// Записывает действие в системный журнал. Этот метод ничего не возвращает.
        /// </summary>
        /// <param name="message">Сообщение для записи в журнал.</param>
        public void LogActivity(string message)
        {
            Console.WriteLine($"[LOG]: {message}");
        }

        /// <summary>
        /// Статический метод, возвращающий имя пользователя по умолчанию для гостевого доступа.
        /// </summary>
        /// <returns>Строка "guest".</returns>
        public static string GetDefaultUsername()
        {
            return "guest";
        }

        // Этот публичный метод намеренно оставлен без XML-комментариев.
        public int GetTotalUserCount()
        {
            return 123;
        }

        /// <summary>
        /// Внутренний метод для проверки данных пользователя.
        /// Не должен отображаться в публичной документации.
        /// </summary>
        private bool ValidateUser(User user)
        {
            return user != null && !string.IsNullOrEmpty(user.Username);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Это тестовый проект для анализа.");
            Console.WriteLine("Запустите на нем ваше приложение для генерации документации.");
        }
    }
}   