using Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Extensions;

public static class PaginationExtensions
{
    public static void AddPaginationHeader<T>(this ControllerBase controller, PagedResult<T> pagedResult)
    {
        var paginationHeader = new
        {
            currentPage = pagedResult.PageNumber,
            itemsPerPage = pagedResult.PageSize,
            totalItems = pagedResult.TotalCount,
            totalPages = pagedResult.TotalPages,
            hasPreviousPage = pagedResult.HasPreviousPage,
            hasNextPage = pagedResult.HasNextPage
        };

        controller.Response.Headers["X-Pagination"] = System.Text.Json.JsonSerializer.Serialize(paginationHeader);
        controller.Response.Headers["X-Total-Count"] = pagedResult.TotalCount.ToString();
        controller.Response.Headers["Access-Control-Expose-Headers"] = "X-Pagination, X-Total-Count";
    }
}