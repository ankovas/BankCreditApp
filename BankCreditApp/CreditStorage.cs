using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BankCreditApp
{
    public class CreditStorage
    {
        // Список всех записей
        public List<Credit> Records { get; private set; }
            = new List<Credit>();

        // Имя открытого файла
        public string FileName { get; private set; } = "";

        // Создание нового файла
        public void Create(string fileName)
        {
            Records.Clear();
            FileName = fileName;
            Save();
        }

        // Открытие существующего файла
        public void Open(string fileName)
        {
            Records.Clear();

            using (BinaryReader reader = new BinaryReader(
                File.Open(fileName, FileMode.Open)))
            {
                int count = reader.ReadInt32();

                for (int i = 0; i < count; i++)
                {
                    Credit credit = new Credit();

                    credit.Id = reader.ReadInt32();
                    credit.Fio = reader.ReadString();
                    credit.Sum = reader.ReadDecimal();
                    credit.Type = reader.ReadString();
                    credit.Months = reader.ReadInt32();
                    credit.IsDeleted = reader.ReadBoolean();

                    Records.Add(credit);
                }
            }

            FileName = fileName;
        }

        // Сохранение файла
        public void Save()
        {
            if (string.IsNullOrWhiteSpace(FileName))
                throw new InvalidOperationException(
                    "Сначала создайте или откройте файл.");

            using (BinaryWriter writer = new BinaryWriter(
                File.Open(FileName, FileMode.Create)))
            {
                writer.Write(Records.Count);

                foreach (Credit credit in Records)
                {
                    writer.Write(credit.Id);
                    writer.Write(credit.Fio);
                    writer.Write(credit.Sum);
                    writer.Write(credit.Type);
                    writer.Write(credit.Months);
                    writer.Write(credit.IsDeleted);
                }
            }
        }

        // Добавление записи на заданную позицию
        public void Add(Credit credit, int position = -1)
        {
            if (Records.Any(x => x.Id == credit.Id))
                throw new InvalidOperationException("Запись с таким номером уже существует.");

            if (position == -1)
                Records.Add(credit);
            else if (position >= 0 && position <= Records.Count)
                Records.Insert(position, credit);
            else
                throw new ArgumentOutOfRangeException(nameof(position));

            Save();
        }

        // Поиск записи по номеру
        public Credit FindById(int id)
        {
            return Records.FirstOrDefault(
                x => x.Id == id && !x.IsDeleted);
        }

        // Изменение записи
        public bool Edit(int id, Credit newCredit)
        {
            Credit oldCredit = FindById(id);

            if (oldCredit == null)
                return false;

            oldCredit.Fio = newCredit.Fio;
            oldCredit.Sum = newCredit.Sum;
            oldCredit.Type = newCredit.Type;
            oldCredit.Months = newCredit.Months;

            Save();
            return true;
        }

        // Удаление записи по номеру
        public bool DeleteById(int id)
        {
            Credit credit = FindById(id);

            if (credit == null)
                return false;

            credit.IsDeleted = true;

            // Если удалено больше половины записей,
            // выполняем физическую очистку файла
            int deletedCount = Records.Count(x => x.IsDeleted);

            if (Records.Count > 0 &&
                deletedCount > Records.Count / 2.0)
            {
                Records = Records
                    .Where(x => !x.IsDeleted)
                    .ToList();
            }

            Save();
            return true;
        }

        // Удаление записи по её порядковому номеру
        public bool DeleteByNumber(int number)
        {
            if (number < 1 || number > Records.Count)
                return false;

            Credit credit = Records[number - 1];

            if (credit.IsDeleted)
                return false;

            return DeleteById(credit.Id);
        }

        // Получение всех неудалённых записей
        public List<Credit> GetActive()
        {
            return Records
                .Where(x => !x.IsDeleted)
                .ToList();
        }

        // Поиск клиентов по виду кредита
        public List<Credit> FindByType(string type)
        {
            return Records
                .Where(x => !x.IsDeleted &&
                    string.Equals(
                        x.Type,
                        type,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Определение клиента с наибольшей
        // общей суммой кредитов
        public List<string> GetMaxClients()
        {
            var groups = GetActive()
                .GroupBy(x => x.Fio);

            if (!groups.Any())
                return new List<string>();

            var totals = groups.Select(g => new
            {
                Fio = g.Key,
                Total = g.Sum(x => x.Sum)
            }).ToList();

            decimal maxSum = totals.Max(x => x.Total);

            return totals
                .Where(x => x.Total == maxSum)
                .Select(x => x.Fio)
                .ToList();
        }
    }
}