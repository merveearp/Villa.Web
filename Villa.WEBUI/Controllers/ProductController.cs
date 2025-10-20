using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.DtoLayer.Dtos.DealDtos;
using Villa.DtoLayer.Dtos.ProductDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WEBUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _productService.TGetListAsync();
            var mapperValues = _mapper.Map<List<ResultProductDto>>(values);
            return View(mapperValues);
        }

        public async Task<IActionResult> DeleteProduct(ObjectId id)
        {
            await _productService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            var mapperValue = _mapper.Map<Product>(createProductDto);
            await _productService.TCreateAsync(mapperValue);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(ObjectId id)
        {
            var value = await _productService.TGetByIdAsync(id);
            var mapperValue = _mapper.Map<UpdateProductDto>(value);
            return View(mapperValue);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            var value = _mapper.Map<Product>(updateProductDto);
            await _productService.TUpdateAsync(value);
            return RedirectToAction("Index");
        }

     
        public async Task<IActionResult> ProductDetail(ObjectId id)
        {
            var value = await _productService.TGetByIdAsync(id);
            var mapperValue = _mapper.Map<UpdateProductDto>(value);
            return View(mapperValue);
        }
    }
}
