using PropertyChanged;
using System.Text.Json.Serialization;
using ALB.CommonLibrary;
using ALB.CommonLibrary.Converters;

namespace ALB.AppModel.Models.Base;

[AddINotifyPropertyChangedInterface]
public abstract partial class BaseListConditions : IBaseListConditions
{
    #region Constructors

    protected BaseListConditions()
    {
        ChoiseInterval(DefaultInterval);
    }

    protected BaseListConditions(int month)
    {
        DefaultInterval = month;
        ChoiseInterval(month);
    }

    #endregion

    #region Properties

    private int DefaultInterval { get; } = -12;

    /// <summary>
    /// Используется для обработки в события PropertyChanged.
    /// Временно устанавливается в <see cref="Clear"/>
    /// </summary>
    [DoNotNotify]
    public bool IsNotifySuspended { get; set; }

    [property: JsonConverter(typeof(JsonDateOnlyConverter))]
    public DateOnly? StartDate { get; set; }

    [property: JsonConverter(typeof(JsonDateOnlyConverter))]
    public DateOnly? EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public ListOptions ListOptions { get; set; } = new();

    #endregion Properties

    /// <summary>
    /// Настраивает интервал относительно текущей даты минус указанное количество месяцев.<br/>
    /// Параметр <see cref="StartDate" /> может быть пололжительным или отрицательным.<br/>
    /// Всё-равно будет минус <paramref name="months"/>  месяцев.<br/>
    /// </summary>
    /// <param name="months">-12</param>
    public void ChoiseInterval(int months)
    {
        if (months > 0) months = -months;
        StartDate = EndDate?.AddMonths(months);
    }

    /// <summary>
    /// Приводит все условия к значениям по-умолчанию.<br/>
    /// Не вызывает OnPropertyChanged, т.к. в хранилище запись все-равно удалится.
    /// </summary>
    public void Clear()
    {
        EndDate = DateOnly.FromDateTime(DateTime.Now);
        ChoiseInterval(DefaultInterval);
        ListOptions = new ListOptions();
    }
}
