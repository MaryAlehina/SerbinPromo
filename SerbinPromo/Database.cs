using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SerbinPromo
{
    public static class Database
    {
        // Статичные данные
        public static List<User> Users = new List<User>();
        public static List<Promotion> Promotions = new List<Promotion>();
        public static List<Request> Requests = new List<Request>();
        public static List<Fine> Fines = new List<Fine>();
        private static int _nextPromotionId = 1;
        private static int _nextRequestId = 1;
        private static int _nextFineId = 1;

        static Database()
        {
            // Инициализация тестовыми данными
            InitializeTestData();
        }

        private static void InitializeTestData()
        {
            // Пользователи
            Users.Add(new User
            {
                Login = "super1",
                Password = "123",
                FullName = "Иван Петров",
                Role = "supervisor",
                Phone = "+7(999)123-45-67",
                Email = "ivan@promo.ru"
            });

            Users.Add(new User
            {
                Login = "admin1",
                Password = "123",
                FullName = "Анна Сидорова",
                Role = "admin",
                Phone = "+7(999)234-56-78",
                Email = "anna@promo.ru"
            });

            Users.Add(new User
            {
                Login = "promoter1",
                Password = "123",
                FullName = "Сергей Николаев",
                Role = "promoter",
                Phone = "+7(999)345-67-89",
                Email = "sergey@promo.ru"
            });

            Users.Add(new User
            {
                Login = "promoter2",
                Password = "123",
                FullName = "Мария Иванова",
                Role = "promoter",
                Phone = "+7(999)456-78-90",
                Email = "maria@promo.ru"
            });

            // Акции
            Promotions.Add(new Promotion
            {
                Id = _nextPromotionId++,
                Name = "Дегустация кофе",
                Description = "Дегустация новой линейки кофе в ТЦ",
                Location = "ТЦ Мега, Москва",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(7),
                CreatedBy = "super1",
                RequiredPromoters = 3,
                Budget = 50000
            });

            Promotions.Add(new Promotion
            {
                Id = _nextPromotionId++,
                Name = "Раздача соков",
                Description = "Раздача соков в парке",
                Location = "Парк Горького",
                StartDate = DateTime.Now.AddDays(3),
                EndDate = DateTime.Now.AddDays(10),
                CreatedBy = "super1",
                RequiredPromoters = 2,
                Budget = 30000
            });

            // Заявки
            Requests.Add(new Request
            {
                Id = _nextRequestId++,
                PromoterLogin = "promoter1",
                PromoterName = "Сергей Николаев",
                PromotionId = 1,
                PromotionName = "Дегустация кофе",
                Status = "Approved",
                ReviewedBy = "super1",
                ReviewDate = DateTime.Now.AddDays(-2)
            });

            Requests.Add(new Request
            {
                Id = _nextRequestId++,
                PromoterLogin = "promoter2",
                PromoterName = "Мария Иванова",
                PromotionId = 1,
                PromotionName = "Дегустация кофе",
                Status = "Pending"
            });

            // Штрафы
            Fines.Add(new Fine
            {
                Id = _nextFineId++,
                PromoterLogin = "promoter1",
                PromoterName = "Сергей Николаев",
                Amount = 1000,
                Reason = "Опоздание на смену",
                IssuedBy = "super1",
                IsPaid = false,
                PromotionName = "Дегустация кофе"
            });
        }

        // Методы для работы с данными
        public static int GetNextPromotionId() => _nextPromotionId++;
        public static int GetNextRequestId() => _nextRequestId++;
        public static int GetNextFineId() => _nextFineId++;

        public static void AddUser(User user)
        {
            Users.Add(user);
        }

        public static void AddPromotion(Promotion promotion)
        {
            Promotions.Add(promotion);
        }

        public static void AddRequest(Request request)
        {
            Requests.Add(request);
        }

        public static void AddFine(Fine fine)
        {
            Fines.Add(fine);
        }

        public static User GetUser(string login)
        {
            return Users.FirstOrDefault(u => u.Login == login);
        }

        public static List<Promotion> GetActivePromotions()
        {
            return Promotions.Where(p => p.Status == "Active").ToList();
        }

        public static List<Request> GetRequestsByPromoter(string login)
        {
            return Requests.Where(r => r.PromoterLogin == login).ToList();
        }

        public static List<Fine> GetFinesByPromoter(string login)
        {
            return Fines.Where(f => f.PromoterLogin == login).ToList();
        }

        public static List<Fine> GetAllFines()
        {
            return Fines.ToList();
        }

        public static List<Request> GetAllRequests()
        {
            return Requests.ToList();
        }
    }
}