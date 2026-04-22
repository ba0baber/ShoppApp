using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Название: от 2 до 200 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Описание не более 1000 символов")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.01, 9_999_999, ErrorMessage = "Цена должна быть от 0.01 до 9 999 999")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Количество обязательно")]
    [Range(0, 100_000, ErrorMessage = "Количество от 0 до 100 000")]
    public int Quantity { get; set; }

    [StringLength(100, ErrorMessage = "Категория не более 100 символов")]
    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
