//In this Dto it returns the records along with pagination info 
using MyFirstApi.DTO_s;
using MyFirstApi.DTOs;

public class PageResponseDto<T>
{
    public List<T> Items { get; set; } = new();

    public int pageNumber { get; set; }  //pageNumber - which page u want
    public int PageSize { get; set; }  //PageSize - how many records u should each page contain 

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}
