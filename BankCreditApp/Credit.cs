namespace BankCreditApp
{
    public class Credit
    {
        // Уникальный номер записи
        public int Id { get; set; }

        // ФИО клиента
        public string Fio { get; set; } = "";

        // Сумма кредита
        public decimal Sum { get; set; }

        // Вид кредита
        public string Type { get; set; } = "";

        // Срок кредита в месяцах
        public int Months { get; set; }

        // Признак удаления записи
        public bool IsDeleted { get; set; }
    }
}