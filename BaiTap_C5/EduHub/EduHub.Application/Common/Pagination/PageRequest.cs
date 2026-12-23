namespace EduHub.Application.Common.Pagination;

public readonly record struct PageRequest(int Page, int PageSize)
{
    public const int MaxPageSize = 100;

    public static PageRequest Of(int page, int pageSize)
        => new(Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));

    public int Skip => (Page - 1) * PageSize;
}