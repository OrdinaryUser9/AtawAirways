using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.PaginationHelper;

public class PagedList<T>
{
    private readonly HashSet<T> _items = []; // may be discarded

    public PagedList(IEnumerable<T> items, int count, int pageNumber, int pageSize)
    {
        TotalCount = count;
        PageSize = pageSize;
        CurrentPage = pageNumber;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        AddItems(items);
        Items = _items;
    }

    public int CurrentPage { get; }
    public int TotalPages { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public HashSet<T> Items { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
    private void AddItems(IEnumerable<T> items)
    {
        foreach(T item in items)
        {
            _items.Add(item);
        }
    }
}
