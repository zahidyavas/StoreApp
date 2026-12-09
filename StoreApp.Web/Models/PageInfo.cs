using System;

namespace StoreApp.Web.Models;

public class PageInfo
{
    public int TotalItems { get; set; }
    public int ItemsPerPage { get; set; }
    public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / ItemsPerPage);
    public int CurrentPage { get; set; }
}
