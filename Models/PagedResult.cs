namespace GerenciadorDePontosTuristicos.Models
{
    public class PagedResult<T>
    {
        public PagedResult(IReadOnlyCollection<T> items, int totalItems, int currentPage, int pageSize)
        {
            Items = items;
            TotalItems = totalItems;
            CurrentPage = currentPage;
            PageSize = pageSize;
        }

        public IReadOnlyCollection<T> Items { get; }

        public int TotalItems { get; }

        public int CurrentPage { get; }

        public int PageSize { get; }

        public int TotalPages => TotalItems == 0 ? 1 : (int)Math.Ceiling(TotalItems / (double)PageSize);
    }
}
