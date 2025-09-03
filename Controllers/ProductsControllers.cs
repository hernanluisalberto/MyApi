using Microsoft.AspNetCore.Mvc;
using MyApi.Models;
using MyApi.Services;
using MyApi.Models.DTO;
using AutoMapper;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _service;
        private readonly IMapper _mapper;

        public ProductsController(ProductService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _service.GetAsync();
            var dtoList = _mapper.Map<IEnumerable<ProductDto>>(products);
            return Ok(dtoList);
        }

        // GET api/products/64f1a2c5eacff27f9b3a1a2e
        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<ProductDto>> GetById(string id)
        {
            var product = await _service.GetByIdAsync(id);
            if (product == null) return NotFound();

            return Ok(_mapper.Map<ProductDto>(product));
        }

        // POST api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            await _service.CreateAsync(product);

            var responseDto = _mapper.Map<ProductDto>(product);
            return CreatedAtAction(nameof(GetById), new { id = responseDto.Id }, responseDto);
        }

        // PUT api/products/64f1a2c5eacff27f9b3a1a2e
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, UpdateProductDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing);
            await _service.UpdateAsync(id, existing);

            return NoContent();
        }

        // DELETE api/products/64f1a2c5eacff27f9b3a1a2e
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var product = await _service.GetByIdAsync(id);
            if (product == null) return NotFound();

            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
