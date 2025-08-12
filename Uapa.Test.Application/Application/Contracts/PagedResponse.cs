namespace Uapa.Test.Application.Application.Contracts
{
    public sealed class PagedResponse<T>
    {
        public int Total { get; init; }
        public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
        public int Page { get; init; }
        public int PageSize { get; init; }
    }
}
