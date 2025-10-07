using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Liberary.Infrastructure.Data;
using Liberary.Domain.Entites;
using Liberary.Domain.Interface;
using Liberary.Api.Liberary.DTOs;


namespace TESTLiberary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BooksController(IBookService bookService, IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookService.GetAllBooksAsync();
            var result = _mapper.Map<IEnumerable<BookDto>>(books);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetBookByIdAsync(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpGet("after/{year}")]
        public async Task<IActionResult> GetAfterYear(int year)
        {
            var result = await _bookService.GetBooksAfterYear(year);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateBookDto dto)
        {
            try
            {
                var book = _mapper.Map<Book>(dto);
                await _bookService.AddBookAsync(book);
                var result = _mapper.Map<BookDto>(book);
                return CreatedAtAction(nameof(GetById), new { id = book.Id }, result);
            }
            catch(ArgumentException ex)
            {   
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
           
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateBookDto dtoCreated)
        {
            if (id <= 0 ) return BadRequest();
            var book = _mapper.Map<Book>(dtoCreated);
            book.Id = id;

            await _bookService.UpdateBookAsync(book);
            return NoContent();
        }

    }
}
