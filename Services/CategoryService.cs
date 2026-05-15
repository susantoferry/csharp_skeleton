using Microsoft.EntityFrameworkCore;
using AirTaskerClone_API.Data;
using AirTaskerClone_API.DTOs;
using AirTaskerClone_API.Models;
using AirTaskerClone_API.Interfaces;
using AirTaskerClone_API.Const;

namespace AirTaskerClone_API.Services;

public class CategoryService
{
    private readonly AppDbContext _ctx;
    private readonly IDapperService _dapper;

    public CategoryService(AppDbContext ctx, IDapperService dapper)
    {
        _ctx = ctx;
        _dapper = dapper;
    }

    public Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
        => _dapper.StoredProcAsync<CategoryResponseDto>(StoredProcedures.Category.sp_GetAllCategories, new 
        { 

        });


    // public async Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
    // {
    //     return await _ctx.Categories
    //         .AsNoTracking()
    //         .Select(c => new CategoryResponseDto(
    //             c.CategoryId,
    //             c.CategoryName,
    //             c.Description,
    //             c.CreatedDate,
    //             c.CreatedBy,
    //             c.ModifiedDate,
    //             c.ModifiedBy
    //         ))
    //         .ToListAsync();
    // }

    public async Task<CategoryResponseDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _ctx.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category is null)
            return null;

        // return new CategoryResponseDto( // EF
        //     category.CategoryId,
        //     category.CategoryName,
        //     category.Description,
        //     category.CreatedDate,
        //     category.CreatedBy,
        //     category.ModifiedDate,
        //     category.ModifiedBy
        // );

        return new CategoryResponseDto // SP
        {
            CategoryId   = category.CategoryId,
            CategoryName = category.CategoryName,
            Description  = category.Description,
            CreatedDate  = category.CreatedDate,
            CreatedBy    = category.CreatedBy,
            ModifiedDate = category.ModifiedDate,
            ModifiedBy   = category.ModifiedBy
        };
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description,

            CreatedDate = DateTime.UtcNow,
            CreatedBy = "system"
        };

        _ctx.Categories.Add(category);

        await _ctx.SaveChangesAsync();

        // return new CategoryResponseDto( // EF
        //     category.CategoryId,
        //     category.CategoryName,
        //     category.Description,
        //     category.CreatedDate,
        //     category.CreatedBy,
        //     category.ModifiedDate,
        //     category.ModifiedBy
        // );

        return new CategoryResponseDto
        {
            CategoryId   = category.CategoryId,
            CategoryName = category.CategoryName,
            Description  = category.Description,
            CreatedDate  = category.CreatedDate,
            CreatedBy    = category.CreatedBy,
            ModifiedDate = category.ModifiedDate,
            ModifiedBy   = category.ModifiedBy
        };
    }

    public async Task<CategoryResponseDto?> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _ctx.Categories.FindAsync(id);

        if (category is null)
            return null;

        category.CategoryName = dto.CategoryName;
        category.Description = dto.Description;

        category.ModifiedDate = DateTime.UtcNow;
        category.ModifiedBy = "system";

        await _ctx.SaveChangesAsync();

        // return new CategoryResponseDto( // EF
        //     category.CategoryId,
        //     category.CategoryName,
        //     category.Description,
        //     category.CreatedDate,
        //     category.CreatedBy,
        //     category.ModifiedDate,
        //     category.ModifiedBy
        // );

        return new CategoryResponseDto // SP
        {
            CategoryId   = category.CategoryId,
            CategoryName = category.CategoryName,
            Description  = category.Description,
            CreatedDate  = category.CreatedDate,
            CreatedBy    = category.CreatedBy,
            ModifiedDate = category.ModifiedDate,
            ModifiedBy   = category.ModifiedBy
        };
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _ctx.Categories.FindAsync(id);

        if (category is null)
            return false;

        _ctx.Categories.Remove(category);

        return await _ctx.SaveChangesAsync() > 0;
    }
}