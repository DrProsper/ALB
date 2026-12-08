using ALB.CommonLibrary;

namespace ALB.AppModel.Models.Base;

public interface IBaseListConditions
{
    bool IsNotifySuspended { get; set; }
    DateOnly? StartDate { get; set; }
    DateOnly? EndDate { get; set; }
    ListOptions ListOptions { get; set; }

    /// <summary>
    /// Настраивает интервал относительно текущей даты минус указанное количество месяцев.<br/>
    /// Параметр <see cref="StartDate" /> может быть пололжительным или отрицательным.<br/>
    /// Всё-равно будет минус <paramref name="months"/>  месяцев.<br/>
    /// </summary>
    /// <param name="months">-12</param>
    void ChoiseInterval(int months);

    /// <summary>
    /// Приводит все условия к значениям по-умолчанию.<br/>
    /// Не вызывает OnPropertyChanged, т.к. в хранилище запись все-равно удалится.
    /// </summary>
    void Clear();
}
