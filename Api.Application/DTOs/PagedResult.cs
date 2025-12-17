namespace Api.Application.DTOs;


public class PagedResult<T>(IEnumerable<T> items, int total, int page, int limit)
{
    public int Total { get; set; } = total;
    public int Page { get; set; } = page;
    public int Limit { get; set; } = (limit > total) ? total : limit;
    public IEnumerable<T> Items { get; set; } = items;
}