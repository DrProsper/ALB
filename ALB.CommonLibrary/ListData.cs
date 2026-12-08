namespace ALB.CommonLibrary
{
    /// <summary>
    /// Представляет данные для отображения в различных списках, таблицах или гридах
    /// </summary>    
    public class ListData<T>
    {
        /// <summary>
        /// Список с данными для постраничного отображения либо для виртуализации.
        /// Возможно ограничен одной страницей, поэтому в 
        /// <see cref="TotalItems"/> должно быть полное количество строк на всех страницах.
        /// </summary>
        public IEnumerable<T> Items { get; set; } = [];

        /// <summary>
        /// Полное количество строк в скиске, а не на текущей странице
        /// </summary>
        public int TotalItems { get; set; }
    }
}
