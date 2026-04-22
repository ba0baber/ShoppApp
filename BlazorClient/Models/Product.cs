using System.ComponentModel.DataAnnotations;

namespace BlazorClient.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название товара")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Название: от 2 до 200 символов")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Описание не более 1000 символов")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите цену")]
    [Range(0.01, 9_999_999, ErrorMessage = "Цена: от 0.01 до 9 999 999")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Укажите количество")]
    [Range(0, 100_000, ErrorMessage = "Количество: от 0 до 100 000")]
    public int Quantity { get; set; }

    [StringLength(100, ErrorMessage = "Категория не более 100 символов")]
    public string Category { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; } = true;
}