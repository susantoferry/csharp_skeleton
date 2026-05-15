namespace AirTaskerClone_API.DTOs;


public record CreateCategoryDto(
    string CategoryName,
    string Description
);

public record UpdateCategoryDto(
    string CategoryName,
    string Description
);

// public record CategoryResponseDto( // EF
//     int CategoryId,
//     string CategoryName,
//     string Description,
//     DateTime CreatedDate,
//     string CreatedBy,
//     DateTime? ModifiedDate,
//     string? ModifiedBy
// );

public class CategoryResponseDto // SP
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }
}