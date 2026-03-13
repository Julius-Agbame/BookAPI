using AutoMapper;
using BookAPI.Dtos;
using BookAPI.Models;

namespace BookAPI.Mappers;

public class BookProfile : Profile
{
   public  BookProfile()
    {
        CreateMap<CreateBookDto, Book>();
        CreateMap<Book, BookReadDto>();
        CreateMap<BookUpdateDto, Book>();
    }
}