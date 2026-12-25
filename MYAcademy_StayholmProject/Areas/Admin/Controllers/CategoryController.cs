using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_StayholmProject.Dtos.CategoryDtos;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoryController : global::Microsoft.AspNetCore.Mvc.Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> CategoryList()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return View(categories);
    }

    [HttpGet]
    public IActionResult CategoryCreate()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> CategoryCreate(CreateCategoryDto category)
    {
        await _categoryService.CreateCategoryAsync(category);
        return RedirectToAction("CategoryList");
    }

    [HttpGet]
    public async Task<IActionResult> CategoryUpdate(string id)
    {
        var values = await _categoryService.GetByIdCategoryAsync(id);
        if(values == null)
        {
            return NotFound();
        }
        var category = _mapper.Map<Category>(values);
        var updateDto = _mapper.Map<UpdateCategoryDto>(category);
        updateDto.CategoryID = id;
        return View(updateDto);
    }

    [HttpPost]
    public async Task<IActionResult> CategoryUpdate(UpdateCategoryDto category)
    {
        await _categoryService.UpdateCategoryAsync(category);
        return RedirectToAction("CategoryList");
    }

    [HttpPost]
    public async Task<IActionResult> CategoryDelete(string id)
    {
        await _categoryService.DeleteCategoryAsync(id);
        return RedirectToAction("CategoryList");
    }
}