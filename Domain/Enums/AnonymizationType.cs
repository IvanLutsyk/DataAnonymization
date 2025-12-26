namespace DataAnonymization.Domain.Enums
{
    /// <summary>
    /// Типы стратегий обезличивания данных.
    /// Каждый тип соответствует определенному методу генерации случайных данных.
    /// </summary>
    public enum AnonymizationType
    {
        /// <summary>
        /// Банковский счет (IBAN) - формат KZ + 18 цифр
        /// </summary>
        BankAccount,

        /// <summary>
        /// Название компании/контрагента/организации - случайное название компании
        /// </summary>
        CompanyName,

        /// <summary>
        /// Номенклатура - название товара с кодом в скобках
        /// </summary>
        Nomenclature,

        /// <summary>
        /// Строительный объект - случайный тип здания или сооружения
        /// </summary>
        ConstructionProject,

        /// <summary>
        /// Основное средство - название оборудования с инвентарным номером
        /// </summary>
        FixedAsset,

        /// <summary>
        /// Подразделение компании - название отдела с номером
        /// </summary>
        Division,

        /// <summary>
        /// Фамилия и имя сотрудника на русском языке
        /// </summary>
        FullName,

        /// <summary>
        /// Склад - название типа склада
        /// </summary>
        Warehouse
    }
}
